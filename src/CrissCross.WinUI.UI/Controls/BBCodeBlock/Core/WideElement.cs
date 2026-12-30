// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.BBCode;
#else
namespace CrissCross.WinUI.UI.Controls.BBCode;
#endif

/// <summary>An element that takes the width of the text block.</summary>
/// <param name="Element">The element.</param>
/// <param name="Inset">The width taken up beside the element.</param>
/// <param name="Minimum">The smallest width of the element.</param>
internal readonly record struct WideElement(FrameworkElement Element, double Inset, double Minimum);
