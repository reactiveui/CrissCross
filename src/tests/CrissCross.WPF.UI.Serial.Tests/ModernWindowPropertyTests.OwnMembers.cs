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
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Property fields of <c>ModernWindow</c>.</summary>
public sealed partial class ModernWindowPropertyTests
{
    /// <summary>The sticky flag and typed view model fields hold what the windows report.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StickyAndViewModelProperties_HoldTheValues()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Bool.Sample(
                static flag =>
                {
                    using ModernWindow window = new();
                    window.SetValue(ModernWindow.AppBarIsStickyProperty, flag);
                    using ModernWindow<GenericModel> typed = new();
                    var model = flag ? new GenericModel() : null;
                    typed.ViewModel = model;
                    return window.AppBarIsSticky == flag
                        && ReferenceEquals(typed.GetValue(ModernWindow<GenericModel>.ViewModelProperty), model);
                },
                threads: 1,
                iter: 6);
            return true;
        }
    }
}
