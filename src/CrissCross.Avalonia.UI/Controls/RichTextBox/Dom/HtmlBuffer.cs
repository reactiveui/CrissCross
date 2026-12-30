// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Buffers;
using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A run of characters that grows as it is appended to.</summary>
/// <param name="isPooled">Whether the characters are held in shared arrays, which <see cref="Release"/> gives back.</param>
internal sealed class HtmlBuffer(bool isPooled)
{
    /// <summary>The smallest array that is made.</summary>
    private const int Smallest = 16;

    /// <summary>How many times larger a full array is made.</summary>
    private const long Growth = 2;

    /// <summary>The characters, of which the first <see cref="Length"/> are used.</summary>
    private char[] _characters = [];

    /// <summary>Initializes a new instance of the <see cref="HtmlBuffer"/> class that holds its characters in its own arrays.</summary>
    internal HtmlBuffer()
        : this(false)
    {
    }

    /// <summary>Gets the number of characters.</summary>
    internal int Length { get; private set; }

    /// <summary>Gets the characters.</summary>
    internal ReadOnlySpan<char> Span => _characters.AsSpan(0, Length);

    /// <summary>Removes every character and keeps the array.</summary>
    internal void Clear() => Length = 0;

    /// <summary>Changes the ASCII capitals to small letters.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void ToLowerAscii() => HtmlAscii.ToLower(_characters.AsSpan(0, Length));

    /// <summary>Removes every character and gives a shared array back. The buffer can be used again.</summary>
    internal void Release()
    {
        Length = 0;
        if (!isPooled || _characters.Length == 0)
        {
            return;
        }

        ArrayPool<char>.Shared.Return(_characters);
        _characters = [];
    }

    /// <summary>Appends one character.</summary>
    /// <param name="value">The character.</param>
    internal void Append(char value)
    {
        if (Length == _characters.Length)
        {
            Grow(1);
        }

        _characters[Length] = value;
        Length++;
    }

    /// <summary>Appends some characters.</summary>
    /// <param name="value">The characters.</param>
    internal void Append(ReadOnlySpan<char> value)
    {
        if (value.Length > _characters.Length - Length)
        {
            Grow(value.Length);
        }

        value.CopyTo(_characters.AsSpan(Length));
        Length += value.Length;
    }

    /// <summary>Makes room for more characters.</summary>
    /// <param name="count">The number of characters.</param>
    private void Grow(int count)
    {
        var needed = checked(Length + count);
        var size = (int)Math.Min(Array.MaxLength, Math.Max(Smallest, Math.Max(needed, Growth * _characters.Length)));
        if (!isPooled)
        {
            Array.Resize(ref _characters, size);
            return;
        }

        var rented = ArrayPool<char>.Shared.Rent(size);
        Span.CopyTo(rented);
        if (_characters.Length > 0)
        {
            ArrayPool<char>.Shared.Return(_characters);
        }

        _characters = rented;
    }
}
