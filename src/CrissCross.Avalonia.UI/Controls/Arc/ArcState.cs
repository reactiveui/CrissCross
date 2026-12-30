// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>What the last drawing of an arc worked out.</summary>
/// <param name="IsLargeArc">Whether the arc covers more than 180 degrees.</param>
internal readonly record struct ArcState(bool IsLargeArc);
