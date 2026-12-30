// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;
#else
namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Limit and corner members of <c>GifImage</c>.</summary>
public sealed partial class GifImagePropertyTests
{
    /// <summary>The limits and the read-only inner corner are held by their fields.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LimitsAndInnerCorner_AreHeldByTheirFields()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Int[1, 1000].Sample(
                static size =>
                {
                    ControlResourceLimits limits = new() { MaximumNestingDepth = size };
                    GifImage image = new() { ResourceLimits = limits };
                    CornerRadius corner = new(size);
                    image.SetValue(GifImage.InnerCornerRadiusPropertyKey, corner);
                    return ReferenceEquals(image.GetValue(GifImage.ResourceLimitsProperty), limits)
                        && ReferenceEquals(image.ResourceLimits, limits)
                        && (CornerRadius)image.GetValue(GifImage.InnerCornerRadiusProperty) == corner;
                },
                threads: 1,
                iter: 20);
            return true;
        }
    }
}
