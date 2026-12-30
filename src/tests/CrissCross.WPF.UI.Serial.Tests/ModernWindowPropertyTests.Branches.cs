// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Takes both sides of the choices in <c>ModernWindow</c>.</summary>
public sealed partial class ModernWindowPropertyTests
{
    /// <summary>A blank host name falls back to the window name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HostName_WhenBlank_IsTheWindowName()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            using ModernWindow window = new() { Name = "plain" };
            try
            {
                window.HostName = "chosen";
                var chosen = window.HostName;
                window.HostName = " ";
                return chosen == "chosen" && window.HostName == "plain";
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Every request about the bars and the busy marker reaches the window.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Requests_AboutTheBars_ReachTheWindow()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            // Requests reach the first window still listening, so those other tests left open stop first.
            foreach (System.Windows.Window other in System.Windows.Application.Current.Windows)
            {
                (other as IHaveAppBar)?.StopAppBarListeners();
            }

            using ModernWindow window = new() { Name = "bars", AppBarEnabled = true };
            BarRequests requests = new();
            try
            {
                _ = window.ApplyTemplate();
                window.OnApplyTemplate();
                requests.AppBarIsSticky(true);
                var sticky = requests.AppBarIsSticky() == true;
                requests.HideAppBar();
                ((ICanShowMessages)window).IsBusy("work", true, "waiting");
                ((ICanShowMessages)window).IsBusy("work", false, string.Empty);
                return sticky
                    && ReferenceEquals(requests.AppBarLeft(), window.AppBarLeft)
                    && ReferenceEquals(requests.AppBarRight(), window.AppBarRight)
                    && ReferenceEquals(requests.NavBarLeft(), window.NavBarLeft)
                    && ReferenceEquals(requests.NavBar(), window.NavBar);
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>Something that asks the window on screen about its bars.</summary>
    [System.Diagnostics.DebuggerDisplay("BarRequests")]
    private sealed class BarRequests : IControlAppBar
    {
        /// <inheritdoc/>
        public bool AppBarIsSticky => false;
    }
}
