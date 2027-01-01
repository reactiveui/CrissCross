// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A run of nodes that a <see langword="foreach"/> walks without allocating.</summary>
internal interface IHtmlNodeRun
{
    /// <summary>Starts a walk of the nodes.</summary>
    /// <returns>The walker, which is a struct.</returns>
    HtmlNodeSiblings.Enumerator GetEnumerator();
}
