// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Appearance;
#else
namespace CrissCross.Avalonia.UI.Appearance;
#endif

/// <summary>The theme and accent color that were last applied. Changed on the UI thread, which is the thread that may apply a theme.</summary>
/// <param name="Theme">The last theme that was applied or read, or Unknown before either happens.</param>
/// <param name="AccentColor">The current accent color.</param>
internal readonly record struct ApplicationThemeState(ApplicationTheme Theme, Color AccentColor);
