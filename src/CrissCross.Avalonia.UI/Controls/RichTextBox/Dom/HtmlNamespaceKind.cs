// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The language an element belongs to.</summary>
internal enum HtmlNamespaceKind
{
    /// <summary>The HTML namespace.</summary>
    Html = 0,

    /// <summary>A drawing.</summary>
    Svg = 1,

    /// <summary>A formula.</summary>
    MathMl = 2,
}
