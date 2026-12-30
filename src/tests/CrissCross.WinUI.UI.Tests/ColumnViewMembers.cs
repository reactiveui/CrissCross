// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using NativeTemplate = Microsoft.UI.Xaml.Controls.ControlTemplate;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>The column view members of one list control.</summary>
/// <typeparam name="T">The control type.</typeparam>
/// <param name="Create">Creates a control.</param>
/// <param name="SetTemplate">Sets the grid view template.</param>
/// <param name="SetView">Sets the view.</param>
/// <param name="GetView">Gets the view.</param>
/// <param name="GetState">Gets the view state.</param>
internal sealed record ColumnViewMembers<T>(
    Func<T> Create,
    Action<T, NativeTemplate> SetTemplate,
    Action<T, GridView?> SetView,
    Func<T, GridView?> GetView,
    Func<T, ListViewViewState> GetState);
