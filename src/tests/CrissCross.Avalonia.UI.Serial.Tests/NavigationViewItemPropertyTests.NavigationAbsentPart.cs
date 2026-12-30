// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using System.Runtime.CompilerServices;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using CsCheck;
using ReactiveUI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using PageControl = CrissCross.Reactive.Avalonia.UI.Controls.NavigationUserControl;
using TypedPageControl = CrissCross.Reactive.Avalonia.UI.Controls.NavigationUserControl<CrissCross.Avalonia.UI.Tests.NavigationAbsentPartPropertyFixtures.PageModel>;
#else
using CrissCross.Avalonia.UI.Controls;
using PageControl = CrissCross.Avalonia.UI.Controls.NavigationUserControl;
using TypedPageControl = CrissCross.Avalonia.UI.Controls.NavigationUserControl<CrissCross.Avalonia.UI.Tests.NavigationAbsentPartPropertyFixtures.PageModel>;
#endif
using static CrissCross.Avalonia.UI.Tests.NavigationAbsentPartPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>NavigationViewItem</c>.</summary>
public sealed partial class NavigationViewItemPropertyTests
{
    /// <summary>Checks an item written outside the library makes its pages from their types unless it says how.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task NavigationViewItem_HasNoPageFactoryByDefault()
    {
        Gen.String.Sample(
            static page =>
            {
                var item = new OwnItem { TargetPageTag = page };
                return ((INavigationViewItem)item).TargetPageFactory is null && item.TargetPageTag.Length == page.Length;
            },
            iter: NavigationAbsentPartPropertyFixtures.Samples,
            threads: 1);

        await Assert.That(new OwnItem().HasMenuItems).IsFalse();
    }
}
