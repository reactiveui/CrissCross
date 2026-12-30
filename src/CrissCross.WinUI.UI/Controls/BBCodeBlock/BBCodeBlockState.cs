// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Markup;
using Windows.System;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Controls.BBCode;
#else
using CrissCross.WinUI.UI.Controls.BBCode;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="BBCodeBlock"/> that change.</summary>
internal readonly record struct BBCodeBlockState
{
    /// <summary>Gets the parsed BBCode, or null when the control shows plain text.</summary>
    internal BbCodeNode? Document { get; init; }

    /// <summary>Gets the renderer of the content on the screen.</summary>
    internal BbCodeRenderer? Renderer { get; init; }

    /// <summary>Gets the value of <c>RemoteImageLoad</c>.</summary>
    internal Task RemoteImageLoad { get; init; }
}
