// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using System.Threading;
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;

namespace CrissCross.Reactive.WinUI.UI.Controls.Decompression;
#elif CRISSCROSS_WINUI
using System.Threading;
using CrissCross.WinUI.UI.Controls.Decoding;

namespace CrissCross.WinUI.UI.Controls.Decompression;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.Decompression;
#else
namespace CrissCross.WPF.UI.Controls.Decompression;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public sealed partial class LzwDecompressStream
{
    /// <inheritdoc />
    public override bool CanRead => true;

    /// <inheritdoc />
    public override bool CanSeek => false;

    /// <inheritdoc />
    public override bool CanWrite => false;

    /// <inheritdoc />
    public override long Length => throw new NotSupportedException();

    /// <inheritdoc />
    public override long Position
    {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
    }

    /// <inheritdoc />
    public override void Flush() { }

    /// <inheritdoc />
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();

    /// <inheritdoc />
    public override void SetLength(long value) => throw new NotSupportedException();

    /// <summary>Rejects writes to the decompression stream.</summary>
    /// <param name="buffer">The input array. This method does not read it.</param>
    /// <param name="offset">The start index. This method does not use it.</param>
    /// <param name="count">The number of bytes to write. This method does not use it.</param>
    /// <exception cref="NotSupportedException">The decompression stream does not accept writes.</exception>
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
}
