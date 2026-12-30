// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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

/// <summary>Limit field of <c>NavigationView</c>.</summary>
public sealed partial class NavigationViewPropertyTests
{
    /// <summary>The limits field holds the limits of the view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResourceLimitsProperty_HoldsTheLimits()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Int[1, 1000].Sample(
                static depth =>
                {
                    ControlResourceLimits limits = new() { MaximumNestingDepth = depth };
                    using NavigationView view = new();
                    view.SetValue(NavigationView.ResourceLimitsProperty, limits);
                    return ReferenceEquals(view.GetValue(NavigationView.ResourceLimitsProperty), limits);
                },
                threads: 1,
                iter: 10);
            return true;
        }
    }
}
