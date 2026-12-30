// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Windows;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
#else
using CrissCross.WPF.UI;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks busy tracking, templating and releasing of <c>ModernWindow</c>.</summary>
public sealed partial class ModernWindowPropertyTests
{
    /// <summary>Verifies the busy indicator follows the outstanding calls.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BusyCalls_DriveTheIndicator()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[0, 2], Gen.Bool, Gen.String[Gen.Char.AlphaNumeric, 0, 3], Drawn.Of).Array[1, 8].Sample(
                static steps =>
                {
                    using var window = new ProbeWindow();
                    Dictionary<string, string> model = [];
                    var visible = Visibility.Collapsed;
                    var status = string.Empty;
                    using var first = window.Visible.Subscribe(new ActionObserver<Visibility>(x => visible = x));
                    using var second = window.Status.Subscribe(new ActionObserver<string>(x => status = x));
                    foreach (var (number, busy, message) in steps)
                    {
                        var call = number.ToString(System.Globalization.CultureInfo.InvariantCulture);
                        window.IsBusy(call, busy, message);
                        if (busy)
                        {
                            model[call] = message;
                        }
                        else
                        {
                            _ = model.Remove(call);
                        }

                        if (model.Count != window.BusyCalls.Count
                            || visible != (model.Count == 0 ? Visibility.Collapsed : Visibility.Visible)
                            || (model.Count == 0 ? status.Length != 0 : !window.BusyCalls.ContainsValue(status)))
                        {
                            return false;
                        }
                    }

                    return true;
                },
                iter: 15,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies the template can be applied, the app bar switched off and the window released.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_PreparesBackNavigation()
    {
        var window = new ProbeWindow { Name = "probe" };

        // The window's parts come from the default style the library supplies.
        _ = window.ApplyTemplate();
        window.OnApplyTemplate();
        window.ThemeChanged("Dark");
        var ready = window.BrowseBack is not null && !window.IsDisposed;
        window.AppBarEnabled = true;
        window.AppBarEnabled = false;
        window.Release(false);
        window.Dispose();
        window.Dispose();
        await Assert.That(ready && !window.AppBarEnabled).IsTrue();
    }

    /// <summary>A template whose frame is a plain WPF border starts its background animation.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_AnimatesAPlainWindowBorder()
    {
        // Beginning a storyboard puts a clock on its target at once, so nothing has to be waited for.
        var target = new System.Windows.Controls.Border();
        var fade = new System.Windows.Media.Animation.DoubleAnimation(0D, TimeSpan.FromSeconds(1));
        System.Windows.Media.Animation.Storyboard.SetTarget(fade, target);
        System.Windows.Media.Animation.Storyboard.SetTargetProperty(fade, new(UIElement.OpacityProperty));
        var animation = new System.Windows.Media.Animation.Storyboard();
        animation.Children.Add(fade);
        var border = new FrameworkElementFactory(typeof(System.Windows.Controls.Border), "WindowBorder");
        using var window = new ModernWindow { Template = new(typeof(ModernWindow)) { VisualTree = border } };
        _ = window.ApplyTemplate();
        ((System.Windows.Controls.Border)window.Template.FindName("WindowBorder", window)).Resources["BackgroundAnimation"] = animation;
        window.OnApplyTemplate();
        window.Close();
        await Assert.That(target.HasAnimatedProperties).IsTrue();
    }

    /// <summary>A window that exposes its busy status.</summary>
    [DebuggerDisplay("ProbeWindow: {Title}")]
    private sealed class ProbeWindow : ModernWindow
    {
        /// <summary>Gets the busy visibility.</summary>
        internal IObservable<Visibility> Visible => BusyVisibility;

        /// <summary>Gets the busy status text.</summary>
        internal IObservable<string> Status => BusyStatusText;

        /// <summary>Releases the window.</summary>
        /// <param name="disposing">True to release managed resources.</param>
        internal void Release(bool disposing)
        {
            if (disposing)
            {
                Dispose(true);
                return;
            }

            using var other = new ModernWindow();
            Dispose(false);
        }
    }
}
