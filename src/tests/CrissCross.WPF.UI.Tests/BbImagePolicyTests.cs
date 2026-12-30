// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Controls.BBCode;
using CrissCross.Reactive.WPF.UI.Extensions;
using CrissCross.Reactive.WPF.UI.Storage;
using Size = System.Windows.Size;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Controls.BBCode;
using CrissCross.WPF.UI.Extensions;
using CrissCross.WPF.UI.Storage;
using Size = System.Windows.Size;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>BbImagePolicy</c>.</summary>
public sealed class BbImagePolicyTests
{
    /// <summary>A remote address is used only when the caller allows it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Classify_TakesRemoteImagesOnlyWhenAllowed()
    {
        const string Address = "https://example.invalid/a.png";

        await Assert.That(BbImagePolicy.Classify(Address, false, out var refused)).IsEqualTo(BbImageOrigin.Refused);
        await Assert.That(refused).IsNull();
        await Assert.That(BbImagePolicy.Classify(Address, true, out _)).IsEqualTo(BbImageOrigin.Remote);
        await Assert.That(BbImagePolicy.Classify("a.png", false, out _)).IsEqualTo(BbImageOrigin.Resource);
    }
}
