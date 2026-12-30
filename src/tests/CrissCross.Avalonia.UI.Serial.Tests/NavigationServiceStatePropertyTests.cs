// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Controls;
using CsCheck;
using Border = Avalonia.Controls.Border;
using Label = Avalonia.Controls.Label;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks a navigation service keeps its control and page service through any order of setting them.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
[System.Diagnostics.DebuggerDisplay("NavigationServiceStatePropertyTests")]
public sealed class NavigationServiceStatePropertyTests
{
    /// <summary>The longest sequence of calls.</summary>
    private const int LongestSequence = 8;

    /// <summary>The number of random sequences.</summary>
    private const int Sequences = 100;

    /// <summary>The source of pages before any page service is set.</summary>
    private const string Provider = "provider";

    /// <summary>Checks pages come from the latest page service, or the service provider when none was ever set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Pages_ComeFromTheLatestSource() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Array[1, LongestSequence]
            .Sample(Follows, iter: Sequences, threads: 1)).ThrowsNothing();

    /// <summary>Sets controls and page services, checking where the pages of the current control come from.</summary>
    /// <param name="calls">For each call, whether it sets a control, and which of two page services otherwise.</param>
    /// <returns><see langword="true"/> when the pages always came from the expected source.</returns>
    private static bool Follows(Drawn<bool, bool>[] calls)
    {
        var service = new NavigationService(new Pages(Provider));
        NavigationView? view = null;
        string? pageService = null;
        foreach (var (control, second) in calls)
        {
            if (control)
            {
                view = new();
                _ = view.MenuItems.Add(new NavigationViewItem("Text", typeof(Label)));
                _ = view.MenuItems.Add(new NavigationViewItem(nameof(Border), typeof(Border)));
                service.SetNavigationControl(view);
            }
            else
            {
                pageService = second ? "second pages" : "first pages";
                service.SetPageService(new Pages(pageService));
            }

            if (view is null)
            {
                continue;
            }

            // The other page first, so that the checked one is made again.
            _ = service.Navigate(typeof(Border));
            _ = service.Navigate(typeof(Label));
            if (!ReferenceEquals(service.GetNavigationControl(), view) || (view.Content as Control)?.Tag as string != (pageService ?? Provider))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Makes pages marked with its name.</summary>
    /// <param name="name">The name.</param>
    private sealed class Pages(string name) : IServiceProvider, IPageService
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public object? GetService(Type serviceType) => GetPage(serviceType);

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public T? GetPage<T>(PageNavigationRequest<T> request)
            where T : class => GetPage(typeof(T)) as T;

        /// <inheritdoc/>
        public Control? GetPage(Type pageType) => pageType == typeof(Label) ? new Label { Tag = name } : new Border { Tag = name };
    }
}
