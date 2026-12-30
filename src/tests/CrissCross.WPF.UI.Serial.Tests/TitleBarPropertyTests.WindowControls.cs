// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Interop;
using System.Windows.Media;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>TitleBar</c>.</summary>
public sealed partial class TitleBarPropertyTests
{
    /// <summary>Verifies a title bar follows the application theme, including after being reloaded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TitleBar_FollowsTheTheme()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            // WPF gives an implicit style to the exact type only, so the subclass is handed the theme's style.
            var bar = new ProbeTitleBar { Style = (Style)Application.Current.FindResource(typeof(TitleBar)) };
            Action<TitleBar, System.Windows.Window> maximize = static (_, _) => { };
            Action<TitleBar, System.Windows.Window> minimize = static (_, _) => { };
            bar.MaximizeActionOverride = maximize;
            bar.MinimizeActionOverride = minimize;
            var window = new System.Windows.Window { Content = bar };
            try
            {
                window.Show();
                bar.RaiseEvent(new(FrameworkElement.UnloadedEvent));
                ApplicationThemeManager.Apply(ApplicationTheme.Dark);
                bar.RaiseEvent(new(FrameworkElement.LoadedEvent));
                var reloaded = bar.ApplicationTheme == ApplicationTheme.Dark;
                ApplicationThemeManager.Apply(ApplicationTheme.Light);
                var followed = bar.ApplicationTheme == ApplicationTheme.Light;
                bar.Themed(ApplicationTheme.Dark);
                var themed = bar.ApplicationTheme == ApplicationTheme.Dark;
                bar.OnApplyTemplate();

                // Initializing again reads the theme that is in force, replacing the one only the bar was told about.
                bar.Initialize();
                return reloaded && followed && themed && bar.ApplicationTheme == ApplicationTheme.Light
                    && ReferenceEquals(bar.MaximizeActionOverride, maximize)
                    && ReferenceEquals(bar.MinimizeActionOverride, minimize)
                    && bar.Loads > 0;
            }
            finally
            {
                window.Close();
                ApplicationThemeManager.Apply(ApplicationTheme.Light);
            }
        }
    }

    /// <summary>A title bar that lets the tests reach its protected members.</summary>
    [DebuggerDisplay("ProbeTitleBar: {Title}")]
    private sealed class ProbeTitleBar : TitleBar
    {
        /// <summary>Gets the number of loads handled.</summary>
        internal int Loads { get; private set; }

        /// <summary>Reports a theme change.</summary>
        /// <param name="theme">The theme.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Themed(ApplicationTheme theme) => OnThemeChanged(this, new(theme, default));

        /// <summary>Reports initialization.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Initialize() => OnInitialized(EventArgs.Empty);

        /// <inheritdoc/>
        protected override void OnLoaded(RoutedEventArgs e)
        {
            base.OnLoaded(e);
            Loads++;
        }
    }
}
