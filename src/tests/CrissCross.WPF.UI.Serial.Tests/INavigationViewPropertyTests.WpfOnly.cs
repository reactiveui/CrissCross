// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Controls;
using CrissCross.Tests;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Animations;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Animations;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>The checks of <c>INavigationView</c> that need WPF.</summary>
public sealed partial class INavigationViewPropertyTests
{
    /// <summary>Verifies an item with a blank tag takes it from its first content.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ItemContent_GivesABlankTagItsName()
    {
        Drawn<string, string, string, string> seen = default;
        _ = Holds();

        using (Assert.Multiple())
        {
            await Assert.That(seen.First).IsEqualTo("Page");
            await Assert.That(seen.Second).IsEqualTo("other");
            await Assert.That(seen.Third).IsEqualTo("kept");
            await Assert.That(seen.Fourth).IsEqualTo(string.Empty);
        }

        bool Holds()
        {
            using var text = new NavigationViewItem { Content = "Page" };
            using var other = new NavigationViewItem { TargetPageTag = " " };
            other.Content = new System.Text.StringBuilder(" Other ");
            using var kept = new NavigationViewItem { TargetPageTag = "kept" };
            kept.Content = "Page";
            using var later = new NavigationViewItem { Content = "Page" };
            later.TargetPageTag = string.Empty;
            later.Content = "Next";
            seen = Drawn.Of(text.TargetPageTag, other.TargetPageTag, kept.TargetPageTag, later.TargetPageTag);
            return true;
        }
    }
}
