// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Where the parser puts a node.</summary>
/// <param name="Parent">The node that will hold it.</param>
/// <param name="Reference">The child it goes in front of, or <see langword="null"/> for the end.</param>
internal readonly record struct HtmlInsertionPlace(HtmlNode Parent, HtmlNode? Reference);
