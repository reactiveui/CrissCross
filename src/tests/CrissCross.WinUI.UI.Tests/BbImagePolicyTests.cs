// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Controls.BBCode;
using CrissCross.Reactive.WinUI.UI.Markup;
using Border = Microsoft.UI.Xaml.Controls.Border;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Controls.BBCode;
using CrissCross.WinUI.UI.Markup;
using Border = Microsoft.UI.Xaml.Controls.Border;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>BbImagePolicy</c>.</summary>
public sealed class BbImagePolicyTests
{
    /// <summary>A remote address is used only when the caller allows it, and no address is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Classify_TakesRemoteImagesOnlyWhenAllowed()
    {
        var address = new Uri("https://example.invalid/a.png");

        await Assert.That(BbImagePolicy.Classify(address, false)).IsEqualTo(BbImageOrigin.Refused);
        await Assert.That(BbImagePolicy.Classify(address, true)).IsEqualTo(BbImageOrigin.Remote);
        await Assert.That(BbImagePolicy.Classify(null, true)).IsEqualTo(BbImageOrigin.Refused);
    }
}
