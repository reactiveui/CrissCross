// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Windows.Input;
using CrissCross.Avalonia.UI.Gallery.ViewModels;

namespace CrissCross.Avalonia.UI.Gallery.Views;

/// <summary>A navigation button of the gallery.</summary>
/// <param name="Content">The label.</param>
/// <param name="SelectCommand">Gets the command of the button from the view model.</param>
[System.Diagnostics.DebuggerDisplay("NavigationEntry: {Content}")]
internal readonly record struct NavigationEntry(string Content, Func<MainViewModel, ICommand> SelectCommand);
