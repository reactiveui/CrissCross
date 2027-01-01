// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Buffers;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.Decompression;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls.Decompression;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.Decompression;
#else
namespace CrissCross.WPF.UI.Controls.Decompression;
#endif

/// <summary>Reads GIF palette indices from data compressed with Lempel-Ziv-Welch (LZW) coding.</summary>
/// <remarks>The stream does not seek or accept writes.</remarks>
[System.Diagnostics.DebuggerDisplay("LzwDecompressStream: {CanRead}")]
public sealed partial class LzwDecompressStream : Stream
{
    /// <summary>The frame's compressed bytes.</summary>
    private readonly byte[] _compressed;

    /// <summary>The number of compressed bytes that belong to the frame, when the array is longer.</summary>
    private readonly int _length;

    /// <summary>The frame's starting code size.</summary>
    private readonly int _minimumCodeLength;

    /// <summary>Where decoding has got to.</summary>
    private LzwDecompressState _state;

    /// <summary>Initializes a new instance of the <see cref="LzwDecompressStream"/> class.</summary>
    /// <param name="compressedBuffer">The frame's compressed bytes with the GIF sub-block lengths removed.</param>
    /// <param name="minimumCodeLength">The initial code size from the GIF frame, in bits. The first codes use one additional bit.</param>
    public LzwDecompressStream(byte[] compressedBuffer, int minimumCodeLength)
        : this(compressedBuffer, int.MaxValue, minimumCodeLength) { }

    /// <summary>Initializes a new instance of the <see cref="LzwDecompressStream"/> class over the start of an array.</summary>
    /// <param name="compressedBuffer">The array that starts with the frame's compressed bytes. It may be longer than them.</param>
    /// <param name="length">The number of compressed bytes.</param>
    /// <param name="minimumCodeLength">The initial code size from the GIF frame, in bits.</param>
    internal LzwDecompressStream(byte[] compressedBuffer, int length, int minimumCodeLength)
    {
        _compressed = compressedBuffer;
        _length = length;
        _minimumCodeLength = minimumCodeLength;
        LzwRules.RequireCodeSize(minimumCodeLength);

        var entries = ArrayPool<LzwEntry>.Shared.Rent(CodeTable.Size);
        CodeTable.Fill(entries, minimumCodeLength);
        _state = new(entries, 0, BitReader.Start, CodeTable.Reset(minimumCodeLength), -1, false);
    }

    /// <summary>Decodes GIF palette indices into a buffer.</summary>
    /// <param name="buffer">The array that receives the decoded indices.</param>
    /// <param name="offset">The zero-based index at which to start writing.</param>
    /// <param name="count">The maximum number of bytes to write.</param>
    /// <returns>The number of bytes written. The result is zero after the decoder reaches the stop code or the end of the data.</returns>
    public override int Read(byte[] buffer, int offset, int count)
    {
        ValidateReadArgs(buffer, offset, count);
        return Decode(buffer.AsSpan(offset, count));
    }

    /// <inheritdoc/>
    protected override void Dispose(bool disposing)
    {
        if (disposing && _state.Entries is { } entries)
        {
            _state = _state with { Entries = null };
            ArrayPool<LzwEntry>.Shared.Return(entries);
        }

        base.Dispose(disposing);
    }

    /// <summary>Checks that the requested output range fits in the buffer.</summary>
    /// <param name="buffer">The destination array.</param>
    /// <param name="offset">The zero-based start of the output range.</param>
    /// <param name="count">The maximum number of bytes to write.</param>
    /// <exception cref="ArgumentNullException">The destination array is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The offset or count is negative.</exception>
    /// <exception cref="ArgumentException">The requested range extends past the end of the array.</exception>
    private static void ValidateReadArgs(byte[] buffer, int offset, int count)
    {
        ArgumentExceptionHelper.ThrowIfNull(buffer);

        ArgumentOutOfRangeExceptionHelper.ThrowIfNegative(offset);

        ArgumentOutOfRangeExceptionHelper.ThrowIfNegative(count);

        if (count <= buffer.Length - offset)
        {
            return;
        }

        throw new ArgumentException("Buffer is too small to receive the requested data", nameof(count));
    }

    /// <summary>Decodes GIF palette indices.</summary>
    /// <param name="output">Receives them.</param>
    /// <returns>The number of bytes written.</returns>
    /// <exception cref="ObjectDisposedException">The stream is disposed.</exception>
    private int Decode(Span<byte> output)
    {
        var entries = _state.Entries ?? throw new ObjectDisposedException(nameof(LzwDecompressStream));
        if (_state.EndOfStream)
        {
            return 0;
        }

        // The end of the last code's bytes may not have fitted in the output before this one.
        var read = _state.Given > 0 ? Give(entries, _state.PreviousCode, _state.Given, output) : 0;
        var compressed = _compressed.AsSpan(0, Math.Min(_length, _compressed.Length));
        while (read < output.Length)
        {
            var code = BitReader.ReadBits(_state.Reader, compressed, _state.Table.CodeLength, out var reader);
            _state = _state with { Reader = reader };

            if (code >= 0 && ProcessCode(entries, code, output, ref read))
            {
                continue;
            }

            _state = _state with { EndOfStream = true };
            break;
        }

        return read;
    }

    /// <summary>Handles a control code or decodes a data code and updates the table.</summary>
    /// <param name="entries">The bytes each code stands for.</param>
    /// <param name="code">The next packed code read from the frame.</param>
    /// <param name="output">Receives the decoded bytes.</param>
    /// <param name="read">The count written so far. The method adds the copied byte count to it.</param>
    /// <returns>True for a data or clear code; false for the stop code, or for damaged data a library stops at.</returns>
    /// <exception cref="InvalidDataException">The code is not defined yet, in a library that refuses damaged data.</exception>
    private bool ProcessCode(LzwEntry[] entries, int code, Span<byte> output, ref int read)
    {
        var clearCode = 1 << _minimumCodeLength;
        if (code == clearCode)
        {
            // A clear marker drops the learned entries and forgets the previous code.
            _state = _state with { Table = CodeTable.Reset(_minimumCodeLength), PreviousCode = -1 };
            return true;
        }

        if (code == clearCode + 1)
        {
            return false;
        }

        // Only the next unused code may be named before it exists, and only after another data code.
        var table = _state.Table;
        var previous = _state.PreviousCode;
        if (code > table.Count || (code == table.Count && previous < 0))
        {
            return LzwRules.ContinueAfterUndefinedCode(code);
        }

        // The first code after a clear adds no entry. With a starting size of one the next free code already
        // needs another bit at that point.
        table = previous >= 0
            ? CodeTable.Add(entries, table, previous, entries[code == table.Count ? previous : code].First)
            : CodeTable.Widen(table);
        _state = _state with { Table = table, PreviousCode = code };
        read += Give(entries, code, 0, output[read..]);
        return true;
    }

    /// <summary>Writes the bytes of a code that the caller does not have yet, and keeps how many it has when some do not fit.</summary>
    /// <param name="entries">The bytes each code stands for.</param>
    /// <param name="code">The code.</param>
    /// <param name="given">The number of its bytes the caller has.</param>
    /// <param name="output">Receives the bytes.</param>
    /// <returns>The number of bytes written.</returns>
    private int Give(LzwEntry[] entries, int code, int given, Span<byte> output)
    {
        var written = CodeTable.Copy(entries, code, given, output);
        given += written;
        _state = _state with { Given = given < entries[code].Length ? given : 0 };
        return written;
    }

    /// <summary>Fills the table of decoded bytes and tracks how many bits the next code takes.</summary>
    internal static class CodeTable
    {
        /// <summary>The number of codes a table has room for.</summary>
        internal const int Size = 1 << MaxCodeLength;

        /// <summary>The largest GIF code width in bits.</summary>
        private const int MaxCodeLength = 12;

        /// <summary>The number of reserved clear and stop codes in the GIF LZW table.</summary>
        private const int ReservedCodeCount = 2;

        /// <summary>Writes the entries of the codes that stand for one byte. No entry after them is read before it is added.</summary>
        /// <param name="entries">The table to write to.</param>
        /// <param name="minimumCodeLength">The code size from the GIF frame, in bits.</param>
        internal static void Fill(LzwEntry[] entries, int minimumCodeLength)
        {
            for (var code = 0; code < 1 << minimumCodeLength; code++)
            {
                entries[code] = new(0, 1, (byte)code, (byte)code);
            }
        }

        /// <summary>Copies the bytes a code stands for.</summary>
        /// <param name="entries">The table.</param>
        /// <param name="code">The code.</param>
        /// <param name="skipped">The number of its bytes to leave out at the start.</param>
        /// <param name="output">Receives the bytes, as many as fit.</param>
        /// <returns>The number of bytes copied.</returns>
        internal static int Copy(LzwEntry[] entries, int code, int skipped, Span<byte> output)
        {
            var entry = entries[code];
            var copied = Math.Min(entry.Length - skipped, output.Length);
            if (copied <= 0)
            {
                return 0;
            }

            // An entry leads only to the bytes before its last one, so they are found from the end.
            while (entry.Length > skipped + copied)
            {
                entry = entries[entry.Previous];
            }

            for (var place = copied - 1; place >= 0; place--)
            {
                output[place] = entry.Last;
                entry = entries[entry.Previous];
            }

            return copied;
        }

        /// <summary>Gets how full the table is with only its single-byte entries and control codes.</summary>
        /// <param name="minimumCodeLength">The code size from the GIF frame, in bits.</param>
        /// <returns>The starting state.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static CodeTableState Reset(int minimumCodeLength) =>
            new((1 << minimumCodeLength) + ReservedCodeCount, minimumCodeLength + 1);

        /// <summary>Adds an entry if there is room and increases the code width when needed.</summary>
        /// <param name="entries">The table to add to.</param>
        /// <param name="state">How full the table is.</param>
        /// <param name="previous">The code whose bytes the next free code starts with.</param>
        /// <param name="last">The byte that follows them.</param>
        /// <returns>How full the table is afterwards.</returns>
        internal static CodeTableState Add(LzwEntry[] entries, CodeTableState state, int previous, byte last)
        {
            // Code table is full, stop adding new codes
            if (state.Count >= Size)
            {
                return state;
            }

            var start = entries[previous];
            entries[state.Count] = new((ushort)previous, (ushort)(start.Length + 1), start.First, last);
            return Widen(state with { Count = state.Count + 1 });
        }

        /// <summary>Makes the next code one bit wider once the next free code no longer fits.</summary>
        /// <param name="state">How full the table is.</param>
        /// <returns>The state with the width the next code is read at.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static CodeTableState Widen(CodeTableState state) =>
            state.CodeLength < MaxCodeLength && state.Count >= 1 << state.CodeLength
                ? state with { CodeLength = state.CodeLength + 1 }
                : state;
    }
}
