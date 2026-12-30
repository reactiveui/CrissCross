// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls.Decoding;
#else
using CrissCross.WPF.UI.Controls.Decoding;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of <see cref="UnsupportedGifVersionException"/>.</summary>
public sealed class UnsupportedGifVersionExceptionPropertyTests
{
    /// <summary>Each constructor keeps the message and the cause it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructors_KeepWhatTheyAreGiven() =>
        await Assert.That(static () => Gen.String.Sample(static message =>
        {
            InvalidOperationException cause = new();
            UnsupportedGifVersionException plain = new();
            UnsupportedGifVersionException described = new(message);
            UnsupportedGifVersionException wrapped = new(message, cause);
            return plain.InnerException is null
                && described.Message == message
                && wrapped.Message == message
                && ReferenceEquals(wrapped.InnerException, cause);
        })).ThrowsNothing();
}
