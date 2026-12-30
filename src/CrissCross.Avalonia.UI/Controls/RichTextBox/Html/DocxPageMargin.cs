// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>One page margin of a section.</summary>
/// <param name="Side">The side.</param>
/// <param name="Pixels">The width in CSS pixels.</param>
internal readonly record struct DocxPageMargin(string Side, string Pixels);
