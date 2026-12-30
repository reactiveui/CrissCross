// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>The values that change after start up.</summary>
/// <param name="MainWindow">The main window set when there is no application to hold it.</param>
/// <param name="Resources">The fallback resources, or null until first asked.</param>
internal readonly record struct UiApplicationState(Window? MainWindow, ResourceDictionary? Resources);
