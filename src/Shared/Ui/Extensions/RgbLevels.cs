// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Extensions;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Extensions;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Extensions;
#else
namespace CrissCross.WPF.UI.Extensions;
#endif

/// <summary>Red, green and blue levels as fractions from zero to one.</summary>
/// <param name="Red">The red level.</param>
/// <param name="Green">The green level.</param>
/// <param name="Blue">The blue level.</param>
internal readonly record struct RgbLevels(float Red, float Green, float Blue);
