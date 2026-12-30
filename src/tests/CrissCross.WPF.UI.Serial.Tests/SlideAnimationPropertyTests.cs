// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media;
using CsCheck;
using SystemBorder = System.Windows.Controls.Border;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Animations;
using CrissCross.Reactive.WPF.UI.Interop;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Animations;
using CrissCross.WPF.UI.Interop;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>SlideAnimation</c> over any slide.</summary>
public sealed class SlideAnimationPropertyTests
{
    /// <summary>The farthest slide tried.</summary>
    private const int Farthest = 1000;

    /// <summary>The longest slide tried, in milliseconds.</summary>
    private const int Longest = 1000;

    /// <summary>The middle of an element, as a transform origin.</summary>
    private const double Middle = 0.5D;

    /// <summary>Verifies any slide on either axis leaves an animated translation around the center, kept across slides.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Begin_KeepsOneAnimatedTranslation()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[-Farthest, Farthest], Gen.Int[0, Longest], Gen.Bool, Drawn.Of).Array[1, 4].Sample(
                static slides =>
                {
                    var element = new SystemBorder();
                    Transform? first = null;
                    var kept = true;
                    foreach (var (offset, milliseconds, across) in slides)
                    {
                        var axis = across ? TranslateTransform.XProperty : TranslateTransform.YProperty;
                        SlideAnimation.Begin(element, TimeSpan.FromMilliseconds(milliseconds), axis, offset);
                        first ??= element.RenderTransform;
                        kept &= ReferenceEquals(first, element.RenderTransform)
                            && element.RenderTransform is TranslateTransform { HasAnimatedProperties: true }
                            && element.RenderTransformOrigin.Equals(new(Middle, Middle));
                    }

                    return kept;
                },
                threads: 1);
            return true;
        }
    }
}
