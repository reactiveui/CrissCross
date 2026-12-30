// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Appearance;
#else
namespace CrissCross.WinUI.UI.Appearance;
#endif

/// <summary>The values of <see cref="ApplicationAccentColorManager"/> that change.</summary>
internal readonly record struct ApplicationAccentColorManagerState
{
    /// <summary>Gets the brush of the system accent color.</summary>
    internal SolidColorBrush? SystemAccentBrush { get; init; }

    /// <summary>Gets the brush of the primary accent color.</summary>
    internal SolidColorBrush? PrimaryAccentBrush { get; init; }

    /// <summary>Gets the brush of the secondary accent color.</summary>
    internal SolidColorBrush? SecondaryAccentBrush { get; init; }

    /// <summary>Gets the brush of the tertiary accent color.</summary>
    internal SolidColorBrush? TertiaryAccentBrush { get; init; }
}
