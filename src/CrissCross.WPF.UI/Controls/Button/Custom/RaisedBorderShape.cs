// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Everything the outlines of a raised border depend on.</summary>
/// <param name="Width">The full width.</param>
/// <param name="Height">The full height.</param>
/// <param name="OuterRadius">The radius of the outer outline.</param>
/// <param name="InnerRadius">The radius of the two inner outlines.</param>
/// <param name="Border">The border thickness.</param>
/// <param name="MinorBorder">The minor border thickness.</param>
/// <param name="Padding">The padding inside the outlines.</param>
internal readonly record struct RaisedBorderShape(
    double Width,
    double Height,
    CornerRadius OuterRadius,
    CornerRadius InnerRadius,
    Thickness Border,
    Thickness MinorBorder,
    Thickness Padding);
