// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Buffer = System.Buffer;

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

    /// <summary>The decoded byte sequences and control markers in code order.</summary>
    private readonly Sequence[] _table;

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
        _table = CodeTable.CreateEntries(minimumCodeLength);
        _state = new(null, BitReader.Start, CodeTable.Reset(minimumCodeLength), -1, false);
    }

    /// <summary>Decodes GIF palette indices into a buffer.</summary>
    /// <param name="buffer">The array that receives the decoded indices.</param>
    /// <param name="offset">The zero-based index at which to start writing.</param>
    /// <param name="count">The maximum number of bytes to write.</param>
    /// <returns>The number of bytes written. The result is zero after the decoder reaches the stop code or the end of the data.</returns>
    public override int Read(byte[] buffer, int offset, int count)
    {
        ValidateReadArgs(buffer, offset, count);

        if (_state.EndOfStream)
        {
            return 0;
        }

        var read = 0;

        FlushRemainingBytes(buffer, offset, count, ref read);

        while (read < count)
        {
            var code = BitReader.ReadBits(_state.Reader, _compressed.AsSpan(0, Math.Min(_length, _compressed.Length)), _state.Table.CodeLength, out var reader);
            _state = _state with { Reader = reader };

            if (code >= 0 && ProcessCode(code, buffer, offset, count, ref read))
            {
                continue;
            }

            _state = _state with { EndOfStream = true };
            break;
        }

        return read;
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

    /// <summary>Copies pending decoded bytes before reading another code.</summary>
    /// <param name="buffer">The array that receives the decoded bytes.</param>
    /// <param name="offset">The zero-based start of the requested range in the array.</param>
    /// <param name="count">The maximum number of bytes the range can receive.</param>
    /// <param name="read">The count written so far. The method adds the copied byte count to it.</param>
    private void FlushRemainingBytes(byte[] buffer, int offset, int count, ref int read)
    {
        // If we read too many bytes last time, copy them first.
        if (_state.RemainingBytes is null)
        {
            return;
        }

        _state = _state with { RemainingBytes = CopySequenceToBuffer(_state.RemainingBytes, buffer, offset, count, ref read) };
    }

    /// <summary>Handles a control code or decodes a data code and updates the table.</summary>
    /// <param name="code">The next packed code read from the frame.</param>
    /// <param name="buffer">The array that receives decoded bytes.</param>
    /// <param name="offset">The zero-based start of the requested range in the array.</param>
    /// <param name="count">The maximum number of bytes the range can receive.</param>
    /// <param name="read">The count written so far. The method adds the copied byte count to it.</param>
    /// <returns>True for a data or clear code; false for the stop code, or for damaged data a library stops at.</returns>
    /// <exception cref="InvalidDataException">The code is not defined yet, in a library that refuses damaged data.</exception>
    private bool ProcessCode(int code, byte[] buffer, int offset, int count, ref int read)
    {
        var table = _state.Table;
        var previous = _state.PreviousCode;
        byte[]? remaining;
        if (code < table.Count)
        {
            var sequence = _table[code];
            if (sequence.IsStopCode)
            {
                return false;
            }

            if (sequence.IsClearCode)
            {
                // A clear marker drops the learned entries and forgets the previous code.
                _state = _state with { Table = CodeTable.Reset(_minimumCodeLength), PreviousCode = -1 };
                return true;
            }

            remaining = CopySequenceToBuffer(sequence.Bytes, buffer, offset, count, ref read);

            // The first code after a clear adds no entry. With a starting size of one the next free code already
            // needs another bit at that point.
            table = previous >= 0
                ? CodeTable.Add(_table, table, _table[previous].Append(sequence.Bytes![0]))
                : CodeTable.Widen(table);
        }
        else
        {
            // Only the next unused code may be named before it exists, and only after another data code.
            if (code > table.Count || previous < 0)
            {
                return LzwRules.ContinueAfterUndefinedCode(code);
            }

            var prev = _table[previous];
            var newSequence = prev.Append(prev.Bytes![0]);
            table = CodeTable.Add(_table, table, newSequence);
            remaining = CopySequenceToBuffer(newSequence.Bytes, buffer, offset, count, ref read);
        }

        _state = _state with { RemainingBytes = remaining, Table = table, PreviousCode = code };
        return true;
    }

    /// <summary>Fills the table of decoded sequences and tracks how many bits the next code takes.</summary>
    internal static class CodeTable
    {
        /// <summary>The largest GIF code width in bits.</summary>
        private const int MaxCodeLength = 12;

        /// <summary>The number of reserved clear and stop codes in the GIF LZW table.</summary>
        private const int ReservedCodeCount = 2;

        /// <summary>Makes a table holding the single-byte entries and the control codes.</summary>
        /// <param name="minimumCodeLength">The code size from the GIF frame, in bits.</param>
        /// <returns>The table, with room for every code.</returns>
        internal static Sequence[] CreateEntries(int minimumCodeLength)
        {
            LzwRules.RequireCodeSize(minimumCodeLength);

            var initialEntries = 1 << minimumCodeLength;
            var table = new Sequence[1 << MaxCodeLength];
            for (var i = 0; i < initialEntries; i++)
            {
                table[i] = new([(byte)i], false, false);
            }

            table[initialEntries] = Sequence.ClearCode;
            table[initialEntries + 1] = Sequence.StopCode;
            return table;
        }

        /// <summary>Gets how full the table is with only its single-byte entries and control codes.</summary>
        /// <param name="minimumCodeLength">The code size from the GIF frame, in bits.</param>
        /// <returns>The starting state.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static CodeTableState Reset(int minimumCodeLength) =>
            new((1 << minimumCodeLength) + ReservedCodeCount, minimumCodeLength + 1);

        /// <summary>Adds an entry if there is room and increases the code width when needed.</summary>
        /// <param name="table">The table to add to.</param>
        /// <param name="state">How full the table is.</param>
        /// <param name="sequence">The decoded byte sequence or control marker for the next free code.</param>
        /// <returns>How full the table is afterwards.</returns>
        internal static CodeTableState Add(Sequence[] table, CodeTableState state, Sequence sequence)
        {
            // Code table is full, stop adding new codes
            if (state.Count >= table.Length)
            {
                return state;
            }

            table[state.Count] = sequence;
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
