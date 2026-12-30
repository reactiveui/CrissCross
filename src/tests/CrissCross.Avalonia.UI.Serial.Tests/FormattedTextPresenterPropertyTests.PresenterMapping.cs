// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.PresenterMappingPropertyFixtures;
using Point = Avalonia.Point;
using Size = Avalonia.Size;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>FormattedTextPresenter</c>.</summary>
public sealed partial class FormattedTextPresenterPropertyTests
{
    /// <summary>Checks offsets, carets and rectangles of the continuous view agree with each other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Continuous_MapsEveryPositionBothWays()
    {
        Text.Sample(Maps, iter: PresenterMappingPropertyFixtures.Samples, threads: 1);

        await Assert.That(new ExposedPresenter().GetDocumentOffset(0)).IsEqualTo(0);
    }

    /// <summary>Checks a link is followed on release and a remote picture is asked for only when allowed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Continuous_FollowsLinksAndAsksForPictures()
    {
        Gen.Select(Gen.String[Gen.Char['a', 'z'], 1, 6], Gen.Bool, Drawn.Of).Sample(Follows, iter: PresenterMappingPropertyFixtures.Samples, threads: 1);

        await Assert.That(new ExposedPresenter().RemoteImageLoader).IsNull();
    }
}
