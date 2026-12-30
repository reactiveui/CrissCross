// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO.Compression;
using System.Text;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.BBCode;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.BBCode;
#endif
using static CrissCross.Avalonia.UI.Tests.HostileDocumentFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>FormattedTextPresenter</c>.</summary>
public sealed partial class FormattedTextPresenterTests
{
    /// <summary>Verifies a small file that declares a huge picture is not decoded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task HugePicture_IsNotDecoded()
    {
        // The signature and first chunk of a PNG image of 16,000 by 16,000 pixels.
        const string Header = "iVBORw0KGgoAAAANSUhEUgAAPoAAAD6ACAYAAAA=";

        await Assert.That(new FormattedTextPresenter().LoadUncachedImage($"data:image/png;base64,{Header}")).IsNull();
    }
}
