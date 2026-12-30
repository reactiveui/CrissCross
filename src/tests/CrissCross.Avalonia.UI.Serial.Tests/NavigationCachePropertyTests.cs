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

/// <summary>Tests for <c>NavigationCache</c>.</summary>
public sealed class NavigationCachePropertyTests
{
    /// <summary>Checks no page is made for a missing page type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task NavigationCache_MakesNothingWithoutAType()
    {
        var cache = new NavigationCache();
        var made = 0;

        Gen.Enum<NavigationCacheMode>().Sample(
            mode => cache.Remember(null, mode, () => made++) is null && made == 0,
            iter: Samples,
            threads: 1);

        await Assert.That(made).IsEqualTo(0);
    }
}
