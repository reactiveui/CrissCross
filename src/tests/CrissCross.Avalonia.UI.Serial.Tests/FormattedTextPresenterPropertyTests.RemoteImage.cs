// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.RemoteImagePropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>FormattedTextPresenter</c>.</summary>
public sealed partial class FormattedTextPresenterPropertyTests
{
    /// <summary>Checks any run of edits and rebuilds asks once for each address, and again only after it left the document.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Loader_IsAskedOnceForEachAddressShown()
    {
        var shown = Gen.Int[0, Addresses - 1].Array[0, Addresses];

        Gen.Select(shown.Array[1, Addresses], Gen.Bool, Drawn.Of).Sample(AsksOnce, iter: RemoteImagePropertyFixtures.Samples, threads: 1);

        await Assert.That(new FormattedTextPresenter().RemoteImageLoader).IsNull();
    }

    /// <summary>Checks an image over the pixel limit is not drawn, and one within it is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Image_IsDrawnOnlyWithinThePixelLimit()
    {
        const int largest = 12;

        Gen.Select(Gen.Int[1, largest], Gen.Int[1, largest], Gen.Int[1, largest * largest], Drawn.Of).Sample(
            static (width, height, limit) =>
            {
                using var bitmap = Bitmap(width, height);
                var document = new FlowDocument();
                document.SetText("<img src=\"https://example.com/sized.png\">");
                var presenter = new FormattedTextPresenter
                {
                    ResourceLimits = ControlResourceLimits.Default with { MaximumImagePixels = limit },
                    IsRemoteImageLoadingEnabled = true,
                    RemoteImageLoader = _ => bitmap,
                    Document = document,
                };
                presenter.UpdateInlines();
                return Draws(presenter) == (width * height <= limit);
            },
            iter: RemoteImagePropertyFixtures.Samples,
            threads: 1);

        await Assert.That(ControlResourceLimits.Default.MaximumImagePixels).IsGreaterThan(largest * largest);
    }
}
