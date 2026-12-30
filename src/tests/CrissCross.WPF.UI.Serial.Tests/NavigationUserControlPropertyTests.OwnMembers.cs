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

/// <summary>Frame and view model members of <c>NavigationUserControl</c>.</summary>
public sealed partial class NavigationUserControlPropertyTests
{
    /// <summary>The frame and view model fields hold what the typed control reports.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FrameAndViewModel_AreHeldByTheirFields()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Bool.Sample(
                static set =>
                {
                    NavigationUserControl<GenericModel> control = new();
                    var model = set ? new GenericModel() : null;
                    control.ViewModel = model;
                    NavigationUserControl untyped = new();
                    return ReferenceEquals(control.GetValue(NavigationUserControl<GenericModel>.ViewModelProperty), model)
                        && ReferenceEquals(control.BindingRoot, model)
                        && ReferenceEquals(untyped.GetValue(NavigationUserControl.NavigationFrameProperty), untyped.NavigationFrame);
                },
                threads: 1,
                iter: 10);
            return true;
        }
    }
}
