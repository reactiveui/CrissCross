// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The CSS properties that set one part of a border.</summary>
/// <param name="Name">The property for all sides.</param>
/// <param name="SideNames">The property for each side, in CSS shorthand order.</param>
/// <param name="HasSides">Whether the property for all sides can have a value for each of them.</param>
internal readonly record struct DocxBorderComponent(string Name, string[] SideNames, bool HasSides);
