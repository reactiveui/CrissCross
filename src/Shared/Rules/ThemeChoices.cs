// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;

namespace CrissCross.ControlRules;

/// <summary>Converts between the theme a user chooses and the theme an application shows. Each framework has its own theme enum.</summary>
internal static class ThemeChoices
{
    /// <summary>Gets the application theme for a choice.</summary>
    /// <typeparam name="TTheme">The application theme enum.</typeparam>
    /// <param name="choice">The choice.</param>
    /// <param name="light">The light theme. It is also the theme of any other choice.</param>
    /// <param name="dark">The dark theme.</param>
    /// <param name="highContrast">The high contrast theme.</param>
    /// <returns>The theme.</returns>
    internal static TTheme ToTheme<TTheme>(ThemeChoice choice, TTheme light, TTheme dark, TTheme highContrast)
        where TTheme : struct, Enum =>
        choice switch
        {
            ThemeChoice.Dark => dark,
            ThemeChoice.HighContrast => highContrast,
            _ => light,
        };

    /// <summary>Gets the choice that matches an application theme.</summary>
    /// <typeparam name="TTheme">The application theme enum.</typeparam>
    /// <param name="theme">The theme.</param>
    /// <param name="dark">The dark theme.</param>
    /// <param name="highContrast">The high contrast theme.</param>
    /// <returns>The choice. Any theme other than these two is light.</returns>
    internal static ThemeChoice FromTheme<TTheme>(TTheme theme, TTheme dark, TTheme highContrast)
        where TTheme : struct, Enum
    {
        if (EqualityComparer<TTheme>.Default.Equals(theme, dark))
        {
            return ThemeChoice.Dark;
        }

        return EqualityComparer<TTheme>.Default.Equals(theme, highContrast) ? ThemeChoice.HighContrast : ThemeChoice.Light;
    }
}
