// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls.Decoding;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>GifDecoderException</c> and the exceptions derived from it.</summary>
public sealed class GifDecoderExceptionTests
{
    /// <summary>A message that an exception is given.</summary>
    private const string Message = "message";

    /// <summary>Each exception keeps its message and its cause.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Exceptions_KeepTheMessageAndTheCause()
    {
        var cause = new InvalidOperationException();
        Exception[] withMessage =
        [
            new GifDecoderException(Message),
            new InvalidBlockSizeException(Message),
            new InvalidSignatureException(Message),
            new UnknownBlockTypeException(Message),
            new UnknownExtensionTypeException(Message),
            new UnsupportedGifVersionException(Message),
        ];
        Exception[] withCause =
        [
            new GifDecoderException(Message, cause),
            new InvalidBlockSizeException(Message, cause),
            new InvalidSignatureException(Message, cause),
            new UnknownBlockTypeException(Message, cause),
            new UnknownExtensionTypeException(Message, cause),
            new UnsupportedGifVersionException(Message, cause),
        ];
        Exception[] empty =
        [
            new GifDecoderException(),
            new InvalidBlockSizeException(),
            new InvalidSignatureException(),
            new UnknownBlockTypeException(),
            new UnknownExtensionTypeException(),
            new UnsupportedGifVersionException(),
        ];

        await Assert.That(Array.TrueForAll(withMessage, static error => error.Message == Message)).IsTrue();
        await Assert.That(Array.TrueForAll(withCause, error => error.Message == Message && ReferenceEquals(error.InnerException, cause))).IsTrue();
        await Assert.That(Array.TrueForAll(empty, static error => error.InnerException is null)).IsTrue();
    }
}
