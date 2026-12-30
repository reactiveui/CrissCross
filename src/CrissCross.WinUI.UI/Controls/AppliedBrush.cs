// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A brush property of a control and the value that was last set on it.</summary>
/// <param name="Property">The property.</param>
/// <param name="Applied">The value that was set, or null before the first one.</param>
internal readonly record struct AppliedBrush(DependencyProperty Property, object? Applied);
