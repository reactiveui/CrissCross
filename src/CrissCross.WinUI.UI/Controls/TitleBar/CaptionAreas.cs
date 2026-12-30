// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Windows.Graphics;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The areas of a title bar that Windows handles.</summary>
/// <param name="Maximize">The maximize button.</param>
/// <param name="Icon">The icon.</param>
/// <param name="Caption">The area that moves the window.</param>
internal readonly record struct CaptionAreas(RectInt32 Maximize, RectInt32 Icon, RectInt32 Caption);
