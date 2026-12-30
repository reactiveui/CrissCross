// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using RichTextBox = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
using TextBlock = CrissCross.Reactive.Avalonia.UI.Controls.TextBlock;
#else
using CrissCross.Avalonia.UI.Controls;
using RichTextBox = CrissCross.Avalonia.UI.Controls.RichTextBox;
using TextBlock = CrissCross.Avalonia.UI.Controls.TextBlock;
#endif
using static CrissCross.Avalonia.UI.Tests.EnumRulePropertyFixtures;
using Border = Avalonia.Controls.Border;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>NavigationViewItem</c>.</summary>
public sealed partial class NavigationViewItemPropertyTests
{
    /// <summary>Checks a page is made again on each visit only when its item does not cache it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task CacheMode_DecidesWhetherPagesAreRemade()
    {
        Gen.Select(Gen.Enum<NavigationCacheMode>(), Gen.Int[2, 4], Drawn.Of).Sample(
            static (mode, visits) =>
            {
                var made = 0;
                var view = new NavigationView();
                object Make()
                {
                    made++;
                    return new Border();
                }

                var page = new NavigationViewItem(typeof(Border)) { TargetPageTag = "page", NavigationCacheMode = mode, TargetPageFactory = Make };
                var other = new NavigationViewItem(typeof(TextBlock)) { TargetPageTag = "other", TargetPageFactory = static () => new TextBlock() };
                _ = view.MenuItems.Add(page);
                _ = view.MenuItems.Add(other);
                using ControlHost host = new(view);
                for (var visit = 0; visit < visits; visit++)
                {
                    if (!view.Navigate("page") || !view.Navigate("other"))
                    {
                        return false;
                    }
                }

                // The view marks each item it takes as part of the menu.
                return made == (mode == NavigationCacheMode.Disabled ? visits : 1) && page.IsMenuElement && !new NavigationViewItem().IsMenuElement;
            },
            iter: EnumRulePropertyFixtures.Samples,
            threads: 1);

        await Assert.That(new NavigationViewItem().NavigationCacheMode).IsEqualTo(NavigationCacheMode.Disabled);
    }
}
