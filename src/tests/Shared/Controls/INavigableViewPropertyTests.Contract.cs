// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Animations;
using CrissCross.Reactive.WinUI.UI.Appearance;
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Converters;
using CrissCross.Reactive.WinUI.UI.Designer;
using CrissCross.Reactive.WinUI.UI.Hardware;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using ApplicationTheme = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationTheme;
using AutoSuggestBox = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBox;
using Border = CrissCross.Reactive.WinUI.UI.Controls.Border;
using Button = Microsoft.UI.Xaml.Controls.Button;
using ContentDialogButtonClickEventArgs = CrissCross.Reactive.WinUI.UI.Controls.ContentDialogButtonClickEventArgs;
using ContentDialogClosedEventArgs = CrissCross.Reactive.WinUI.UI.Controls.ContentDialogClosedEventArgs;
using ContentDialogClosingEventArgs = CrissCross.Reactive.WinUI.UI.Controls.ContentDialogClosingEventArgs;
using ContentDialogResult = CrissCross.Reactive.WinUI.UI.Controls.ContentDialogResult;
using INavigationViewItem = CrissCross.Reactive.WinUI.UI.Controls.INavigationViewItem;
using NavigationViewItem = CrissCross.Reactive.WinUI.UI.Controls.NavigationViewItem;
using StackPanel = CrissCross.Reactive.WinUI.UI.Controls.StackPanel;
using SymbolIcon = CrissCross.Reactive.WinUI.UI.Controls.SymbolIcon;
using TitleBar = CrissCross.Reactive.WinUI.UI.Controls.TitleBar;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Animations;
using CrissCross.WinUI.UI.Appearance;
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Converters;
using CrissCross.WinUI.UI.Designer;
using CrissCross.WinUI.UI.Hardware;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using ApplicationTheme = CrissCross.WinUI.UI.Appearance.ApplicationTheme;
using AutoSuggestBox = CrissCross.WinUI.UI.Controls.AutoSuggestBox;
using Border = CrissCross.WinUI.UI.Controls.Border;
using Button = Microsoft.UI.Xaml.Controls.Button;
using ContentDialogButtonClickEventArgs = CrissCross.WinUI.UI.Controls.ContentDialogButtonClickEventArgs;
using ContentDialogClosedEventArgs = CrissCross.WinUI.UI.Controls.ContentDialogClosedEventArgs;
using ContentDialogClosingEventArgs = CrissCross.WinUI.UI.Controls.ContentDialogClosingEventArgs;
using ContentDialogResult = CrissCross.WinUI.UI.Controls.ContentDialogResult;
using INavigationViewItem = CrissCross.WinUI.UI.Controls.INavigationViewItem;
using NavigationViewItem = CrissCross.WinUI.UI.Controls.NavigationViewItem;
using StackPanel = CrissCross.WinUI.UI.Controls.StackPanel;
using SymbolIcon = CrissCross.WinUI.UI.Controls.SymbolIcon;
using TitleBar = CrissCross.WinUI.UI.Controls.TitleBar;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Animations;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Converters;
using CrissCross.Reactive.WPF.UI.Designer;
using CrissCross.Reactive.WPF.UI.Hardware;
using Button = System.Windows.Controls.Button;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Animations;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Converters;
using CrissCross.WPF.UI.Designer;
using CrissCross.WPF.UI.Hardware;
using Button = System.Windows.Controls.Button;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>INavigableView</c>.</summary>
public sealed class INavigableViewPropertyTests
{
    /// <summary>The most values used in one sample.</summary>
    internal const int Most = 6;

    /// <summary>Verifies a view and an aware page report through their contracts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigationContracts_AreCallable()
    {
        Gen.Int.Array[0, Most].Sample(static visits =>
        {
            var page = new Aware();
            INavigationAware aware = page;
            INavigableView<Aware> view = page;
            foreach (var visit in visits)
            {
                if (int.IsEvenInteger(visit))
                {
                    aware.OnNavigatedTo();
                }
                else
                {
                    aware.OnNavigatedFrom();
                }
            }

            return page.Visits == visits.Length && ReferenceEquals(view.ViewModel, page);
        });
        await Task.CompletedTask;
    }

    /// <summary>A view that counts navigations.</summary>
    private sealed class Aware : INavigationAware, INavigableView<Aware>
    {
        /// <inheritdoc/>
        public Aware ViewModel => this;

        /// <summary>Gets the number of navigations.</summary>
        internal int Visits { get; private set; }

        /// <inheritdoc/>
        public void OnNavigatedTo() => Visits++;

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void OnNavigatedFrom() => OnNavigatedTo();
    }
}
