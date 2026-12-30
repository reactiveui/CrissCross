// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media;
using SystemBorder = System.Windows.Controls.Border;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Animations;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Animations;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks what <c>SlideAnimation</c> gives an element.</summary>
public sealed class SlideAnimationTests
{
    /// <summary>The distance the element slides.</summary>
    private const double Offset = 30D;

    /// <summary>The middle of an element, as a transform origin.</summary>
    private const double Middle = 0.5D;

    /// <summary>An element without a translation gets one around its center, with one axis animated.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Begin_WithoutATranslation_AddsOneAroundTheCenter()
    {
        var element = new SystemBorder();
        SlideAnimation.Begin(element, TimeSpan.FromSeconds(1), TranslateTransform.YProperty, Offset);
        await Assert.That(element.RenderTransform is TranslateTransform { HasAnimatedProperties: true }
            && element.RenderTransformOrigin.Equals(new(Middle, Middle))).IsTrue();
    }

    /// <summary>A translation the element already has is the one that moves.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Begin_WithATranslation_AnimatesIt()
    {
        var own = new TranslateTransform();
        var element = new SystemBorder { RenderTransform = own, RenderTransformOrigin = new(Middle, Middle) };
        SlideAnimation.Begin(element, TimeSpan.FromSeconds(1), TranslateTransform.XProperty, -Offset);
        await Assert.That(ReferenceEquals(element.RenderTransform, own) && own.HasAnimatedProperties).IsTrue();
    }
}
