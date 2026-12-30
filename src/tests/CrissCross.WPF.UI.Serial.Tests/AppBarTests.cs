// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
#else
using CrissCross.WPF.UI;
#endif
using NativeWindow = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Examples of the application bar.</summary>
public sealed class AppBarTests
{
    /// <summary>The height of a shown bar.</summary>
    private const double ShownHeight = 88D;

    /// <summary>A button press that asks for the bar shows it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowAskedForAppBar_ShowsTheBar()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            var bar = new AppBar();
            var window = new NativeWindow { Content = bar };
            try
            {
                window.Show();
                if (!await UiWait.Until(bar, () => bar.IsLoaded, FrameworkElement.ActualWidthProperty))
                {
                    return false;
                }

                bar.ShowAskedForAppBar();
                return await UiWait.Until(
                    bar.BottomAppBar,
                    () => Math.Abs(bar.BottomAppBar.Height - ShownHeight) <= double.Epsilon,
                    FrameworkElement.HeightProperty);
            }
            finally
            {
                window.Close();
            }
        }
    }
}
