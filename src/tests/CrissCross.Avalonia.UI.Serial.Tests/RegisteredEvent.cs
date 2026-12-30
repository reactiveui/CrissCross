// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Interactivity;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>What a routed event of a control ought to be.</summary>
/// <param name="Routed">The event.</param>
/// <param name="Name">Its registered name.</param>
/// <param name="Owner">The type it is registered to.</param>
/// <param name="Create">Makes the control.</param>
/// <param name="Subscribe">Listens for the event through the CLR event of a control.</param>
[System.Diagnostics.DebuggerDisplay("RegisteredEvent: {Name}")]
internal readonly record struct RegisteredEvent(RoutedEvent Routed, string Name, Type Owner, Func<Control> Create, Action<Control, Action> Subscribe);
