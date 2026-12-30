// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using BBCodeExternalLinkRequestedEventArgs = CrissCross.Reactive.WinUI.UI.Controls.BBCodeExternalLinkRequestedEventArgs;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using BBCodeExternalLinkRequestedEventArgs = CrissCross.WinUI.UI.Controls.BBCodeExternalLinkRequestedEventArgs;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>BBCodeExternalLinkRequestedEventArgs</c>.</summary>
public sealed partial class BBCodeExternalLinkRequestedEventArgsPropertyTests
{
    /// <summary>A link is unhandled until a handler takes it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Handled_IsSetOnlyByAHandler()
    {
        var address = new Uri(System.IO.Path.GetTempPath()).AbsoluteUri;
        await Assert.That(() => Gen.Bool.Sample(handled =>
        {
            var args = new BBCodeExternalLinkRequestedEventArgs(new Uri(address));
            var started = !args.Handled;
            args.Handled = handled;
            return started && args.Handled == handled;
        })).ThrowsNothing();
    }
}
