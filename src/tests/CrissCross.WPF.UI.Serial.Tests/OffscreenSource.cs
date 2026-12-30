// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Windows;
using System.Windows.Media;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>A source for key events raised without a keyboard or a window.</summary>
[DebuggerDisplay("OffscreenSource")]
internal sealed class OffscreenSource : PresentationSource
{
    /// <inheritdoc/>
    public override Visual RootVisual { get; set; } = new DrawingVisual();

    /// <inheritdoc/>
    public override bool IsDisposed => false;

    /// <inheritdoc/>
    protected override CompositionTarget GetCompositionTargetCore() => null!;
}
