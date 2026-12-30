// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A footnote or endnote to be written.</summary>
/// <param name="Kind">Whether it is a footnote or an endnote.</param>
/// <param name="Id">The Word identifier.</param>
/// <param name="Element">The element that holds its content.</param>
internal readonly record struct DocxNoteDefinition(string Kind, string Id, HtmlNode Element);
