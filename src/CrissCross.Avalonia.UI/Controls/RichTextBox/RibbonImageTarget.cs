// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Where a ribbon puts a picture that takes time to arrive.</summary>
/// <param name="Editor">The editor that asked for the picture.</param>
/// <param name="Ribbon">The ribbon that asked. Nothing is inserted when it has moved to another editor.</param>
/// <param name="Status">Shows why a picture could not be read.</param>
internal readonly record struct RibbonImageTarget(RichTextBox Editor, RichTextEditorRibbon Ribbon, global::Avalonia.Controls.TextBlock Status);
