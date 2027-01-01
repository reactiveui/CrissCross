// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The frozen outlines built for one raised border shape.</summary>
/// <param name="Shape">What the outlines were built from.</param>
/// <param name="OuterRing">The ring between the edge and the border.</param>
/// <param name="InnerRing">The ring between the border and the minor border.</param>
/// <param name="Clip">The outline that clips the content.</param>
/// <param name="ContentPadding">The boxed padding of the content, so it is boxed once per shape.</param>
internal sealed record RaisedBorderDrawing(
    RaisedBorderShape Shape,
    Geometry OuterRing,
    Geometry InnerRing,
    Geometry Clip,
    object ContentPadding);
