// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What a modal window looked like while it was open.</summary>
/// <param name="Title">The window title.</param>
/// <param name="Width">The window width.</param>
/// <param name="Height">The window height.</param>
internal sealed record ShownWindow(string Title, double Width, double Height);
