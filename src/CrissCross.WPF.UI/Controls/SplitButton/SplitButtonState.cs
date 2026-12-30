// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The values that change while the instance is in use.</summary>
/// <param name="ContextMenu">The context menu opened by the drop-down part.</param>
/// <param name="SplitButtonToggleButton">The template button that toggles the drop-down, or null before the template.</param>
internal readonly record struct SplitButtonState(ContextMenu? ContextMenu, System.Windows.Controls.Primitives.ToggleButton? SplitButtonToggleButton);
