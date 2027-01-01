// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
namespace CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

/// <summary>The boundaries of one kind of text unit in one version of a document's text.</summary>
/// <param name="Text">The text, which is another string after every change.</param>
/// <param name="Unit">The text unit.</param>
/// <param name="Offsets">The sorted insertion positions, which are only read.</param>
internal sealed record WindowsTextBoundaries(string Text, WindowsTextUnit Unit, List<int> Offsets);
