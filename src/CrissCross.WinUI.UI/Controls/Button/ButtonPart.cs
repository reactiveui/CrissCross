// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>A brush property of a button and the name of its part.</summary>
/// <param name="Property">The property.</param>
/// <param name="Name">The name of the part.</param>
internal readonly record struct ButtonPart(DependencyProperty Property, string Name);
