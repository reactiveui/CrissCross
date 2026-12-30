// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Path = Microsoft.UI.Xaml.Shapes.Path;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="RaisedBorder"/> that change.</summary>
internal readonly record struct RaisedBorderState
{
    /// <summary>Gets the path of the outer border layer.</summary>
    internal Path? OuterRing { get; init; }

    /// <summary>Gets the path of the inner border layer.</summary>
    internal Path? InnerRing { get; init; }

    /// <summary>Gets the border around the content.</summary>
    internal Microsoft.UI.Xaml.Controls.Border? MainBorder { get; init; }

    /// <summary>Gets the border that shows the glare.</summary>
    internal Microsoft.UI.Xaml.Controls.Border? GlareBorder { get; init; }
}
