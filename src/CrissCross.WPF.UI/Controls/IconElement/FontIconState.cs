// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The values that change while the instance is in use.</summary>
/// <param name="TextBlock">Child that draws the glyph, or null before the child is created.</param>
internal readonly record struct FontIconState(
    TextBlock? TextBlock);
