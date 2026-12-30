// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls.Decoding;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>InvalidBlockSizeException</c>.</summary>
public sealed class InvalidBlockSizeExceptionPropertyTests
{
    /// <summary>Each constructor keeps the message and the cause of a block size error.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_KeepsTheMessageAndCause() =>
        await Assert.That(PropertyCheck.Holds(
            Gen.String,
            static message =>
            {
                var cause = new InvalidOperationException();
                var wrapped = new InvalidBlockSizeException(message, cause);
                return new InvalidBlockSizeException() is { InnerException: null } plain && (object)plain is IGifDecoderException
                    && new InvalidBlockSizeException(message).Message == message
                    && wrapped.Message == message
                    && ReferenceEquals(wrapped.InnerException, cause);
            })).IsGreaterThan(0);
}
