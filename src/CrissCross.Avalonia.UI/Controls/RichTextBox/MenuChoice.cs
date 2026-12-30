// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>One item of a submenu of choices.</summary>
/// <param name="Header">The text of the item.</param>
/// <param name="Parameter">What the command is given when the item is chosen.</param>
internal readonly record struct MenuChoice(string Header, object Parameter);
