// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Appearance;
#else
using CrissCross.WPF.UI.Appearance;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Takes both sides of the choices in <c>ApplicationThemeManager</c>.</summary>
public sealed partial class ApplicationThemeManagerPropertyTests
{
    /// <summary>Verifies each listener hears the theme and accent once, and that no listener is not a fault.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Raise_TellsEveryListenerWhatItWasGiven() =>
        await Assert.That(static () => Gen.Select(Gen.Enum<ApplicationTheme>(), Gen.Byte, Gen.Int[0, 3], Drawn.Of).Sample(static (theme, channel, count) =>
        {
            var accent = System.Windows.Media.Color.FromRgb(channel, channel, channel);
            var heard = 0;
            EventHandler<ThemeChangedEventArgs>? listeners = null;
            for (var i = 0; i < count; i++)
            {
                listeners += (_, args) => heard += args.CurrentApplicationTheme == theme && args.SystemAccent == accent ? 1 : 0;
            }

            ApplicationThemeManager.Raise(listeners, theme, accent);
            return heard == count;
        })).ThrowsNothing();

    /// <summary>The light and dark questions answer for the theme that is applied.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsMatched_AnswersOnlyForTheAppliedTheme()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var before = ApplicationThemeManager.GetAppTheme();
            var changes = 0;
            EventHandler<ThemeChangedEventArgs> listener = (_, _) => changes++;
            try
            {
                ApplicationThemeManager.Apply(ApplicationTheme.Dark);
                ApplicationThemeManager.Changed += listener;
                ApplicationThemeManager.Apply(ApplicationTheme.Light);
                var lightNotDark = !ApplicationThemeManager.IsMatchedDark();
                _ = ApplicationThemeManager.IsMatchedLight();
                ApplicationThemeManager.Apply(ApplicationTheme.Dark);
                var darkNotLight = !ApplicationThemeManager.IsMatchedLight();
                _ = ApplicationThemeManager.IsMatchedDark();
                return lightNotDark && darkNotLight && changes > 0;
            }
            finally
            {
                ApplicationThemeManager.Changed -= listener;
                ApplicationThemeManager.Apply(before);
            }
        }
    }
}
