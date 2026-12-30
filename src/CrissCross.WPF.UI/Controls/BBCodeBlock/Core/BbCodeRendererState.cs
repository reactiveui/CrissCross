// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.BBCode;
#else
namespace CrissCross.WPF.UI.Controls.BBCode;
#endif

/// <summary>Where the content being added stands in the document.</summary>
/// <param name="IsInLink">Whether it is inside a link.</param>
/// <param name="SpanDepth">How many spans surround it.</param>
internal readonly record struct BbCodeRendererState(bool IsInLink, int SpanDepth);
