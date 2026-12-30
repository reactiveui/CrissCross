// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>An element whose content is text and not markup.</summary>
/// <param name="Name">The element name.</param>
/// <param name="ReadsReferences">Whether character references in it are decoded.</param>
internal readonly record struct LiteralElement(string Name, bool ReadsReferences);
