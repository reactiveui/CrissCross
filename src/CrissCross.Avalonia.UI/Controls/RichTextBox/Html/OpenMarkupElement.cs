// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>An element that is open at a position in the source.</summary>
/// <param name="Name">The element name.</param>
/// <param name="Markup">Its start tag.</param>
internal readonly record struct OpenMarkupElement(string Name, string Markup);
