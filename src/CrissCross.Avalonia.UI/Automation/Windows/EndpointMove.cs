// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
namespace CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

/// <summary>Where a moved insertion point ends up.</summary>
/// <param name="Offset">The position in the document.</param>
/// <param name="Moved">The number of units moved, negative when it moved back.</param>
internal readonly record struct EndpointMove(int Offset, int Moved);
