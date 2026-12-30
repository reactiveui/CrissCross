// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using Border = System.Windows.Controls.Border;
using Button = System.Windows.Controls.Button;
using Canvas = System.Windows.Controls.Canvas;
using TextBlock = System.Windows.Controls.TextBlock;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using Border = System.Windows.Controls.Border;
using Button = System.Windows.Controls.Button;
using Canvas = System.Windows.Controls.Canvas;
using TextBlock = System.Windows.Controls.TextBlock;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks where <c>NavigationView</c> gets its pages from and what it takes from them.</summary>
public sealed partial class NavigationViewPropertyTests
{
    /// <summary>Going back to the end of a walked path puts the whole path back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GoBack_PutsTheSavedPathBack()
    {
        var scene = new NavigationScene();
        var bar = new BreadcrumbBar();
        scene.View.BreadcrumbBar = bar;
        var walked = scene.View.NavigateWithHierarchy(typeof(Border))
            && scene.View.NavigateWithHierarchy(typeof(TextBlock))
            && scene.View.NavigateWithHierarchy(typeof(Button))
            && scene.View.NavigateWithHierarchy(typeof(Border));
        await Assert.That(walked && scene.View.GoBack() && Shows(bar, scene, [0, 1, 1 + 1])).IsTrue();
    }

    /// <summary>A header the page declares replaces the content of its item.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HeaderOfThePage_BecomesTheItemContent()
    {
        var scene = new NavigationScene();
        var page = new Border();
        var header = new TextBlock();
        NavigationView.SetHeaderContent(page, header);
        scene.View.SetPageService(new OnePage(page));
        await Assert.That(scene.View.Navigate(typeof(Border)) && ReferenceEquals(scene.Items[0].Content, header)).IsTrue();
    }

    /// <summary>A source that gives no page is reported.</summary>
    /// <param name="services">Whether the source is a service provider rather than a page service.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task Navigate_WithoutAPageFromTheSource_Throws(bool services)
    {
        await Assert.That(Holds()).IsTrue();

        bool Holds()
        {
            var scene = new NavigationScene();
            var source = new OnePage(null);
            if (services)
            {
                scene.View.SetServiceProvider(source);
            }
            else
            {
                scene.View.SetPageService(source);
            }

            try
            {
                _ = scene.View.Navigate(typeof(Border));
                return false;
            }
            catch (InvalidOperationException)
            {
                return true;
            }
        }
    }

    /// <summary>A cancelled visit to a page without an item leaves nothing behind.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigate_ToAPageWithoutAnItem_CanBeCancelled()
    {
        var scene = new NavigationScene();
        scene.View.Navigating += static (_, args) => args.Cancel = true;
        await Assert.That(!scene.View.Navigate(typeof(Canvas)) && scene.Selected == -1).IsTrue();
    }

    /// <summary>Only a frame has a back entry to remove.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FrameHandler_IgnoresOtherSenders() =>
        await Assert.That(static () => NavigationView.NavigationFrameEventHandler.OnNavigated(new(), null!)).ThrowsNothing();

    /// <summary>A source of pages that always gives the same one.</summary>
    /// <param name="page">The page, or null for none.</param>
    private sealed class OnePage(FrameworkElement? page) : IServiceProvider, IPageService
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public object? GetService(Type serviceType) => page;

        /// <inheritdoc/>
        public T? GetPage<T>(PageNavigationRequest<T> request)
            where T : class => page as T;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public FrameworkElement? GetPage(Type pageType) => page;
    }
}
