// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Property checks for <see cref="NavigationWindow"/>.</summary>
public sealed partial class NavigationWindowPropertyTests
{
    /// <summary>Checks all view model properties report the value last assigned through either setter.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task ViewModel_ReportsTheLastAssignment() =>
        await Assert.That(await UiProperty.Holds(
            Gen.Select(Gen.Int[0, 2], Gen.Bool, Drawn.Of).Array[1, 8],
            static assignments =>
                {
                    using var first = new TestViewModel();
                    using var second = new TestViewModel();
                    TestViewModel?[] models = [null, first, second];
                    using var window = new NavigationWindow<TestViewModel>();
                    foreach (var assignment in assignments)
                    {
                        var (index, typed) = assignment;
                        if (typed)
                        {
                            window.ViewModel = models[index];
                        }
                        else
                        {
                            ((IViewFor)window).ViewModel = models[index];
                        }

                        var isValid = ReferenceEquals(window.ViewModel, models[index])
                            && ReferenceEquals(window.BindingRoot, models[index])
                            && ReferenceEquals(((IViewFor)window).ViewModel, models[index])
                            && ReferenceEquals(window.NavigationFrame.DataContext, models[index]);
                        if (!isValid)
                        {
                            return false;
                        }
                    }

                    return true;
                },
            iterations: 20)).IsTrue();

    /// <summary>Checks activation keeps an assigned view model and supplies one when there is none.</summary>
    /// <returns>The asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Activation_KeepsOrSuppliesTheViewModel() =>
        await Assert.That(await UiProperty.Holds(
            Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Array[1, 6],
            static steps =>
                {
                    using var window = new NavigationWindow<TestViewModel>();
                    var isActive = false;
                    foreach (var (activate, clear) in steps)
                    {
                        if (clear)
                        {
                            window.ViewModel = null;
                        }

                        var before = window.ViewModel;
                        var isActivation = activate && !isActive;
                        NavigationWindow<TestViewModel>.ApplyActivation(window, activate);
                        isActive = activate;
                        var isValid = before is not null || !isActivation
                            ? ReferenceEquals(window.ViewModel, before)
                            : window.ViewModel is not null;
                        if (!isValid)
                        {
                            return false;
                        }
                    }

                    return true;
                },
            iterations: 20)).IsTrue();
}
