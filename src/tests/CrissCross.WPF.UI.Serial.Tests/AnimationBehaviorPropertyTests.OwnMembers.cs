// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using Image = System.Windows.Controls.Image;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;
#else
namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Resource limits of <c>AnimationBehavior</c>.</summary>
public sealed partial class AnimationBehaviorPropertyTests
{
    /// <summary>Limits set on an image are read back through the accessor and the attached property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResourceLimits_AreHeldByTheAttachedProperty()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Int[1, 1000].Sample(
                static depth =>
                {
                    Image image = new();
                    ControlResourceLimits limits = new() { MaximumNestingDepth = depth };
                    var empty = AnimationBehavior.GetResourceLimits(image) is null;
                    AnimationBehavior.SetResourceLimits(image, limits);
                    return empty && ReferenceEquals(AnimationBehavior.GetResourceLimits(image), limits)
                        && ReferenceEquals(image.GetValue(AnimationBehavior.ResourceLimitsProperty), limits);
                },
                threads: 1,
                iter: 20);
            return true;
        }
    }
}
