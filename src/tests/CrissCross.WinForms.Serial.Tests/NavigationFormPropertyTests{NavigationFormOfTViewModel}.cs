// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;
using Splat;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>Property checks for <see cref="NavigationForm"/>.</summary>
public sealed partial class NavigationFormPropertyTests
{
    /// <summary>Verifies a form has no view model until it loads, then keeps the preset, registered or new one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task ViewModel_IsChosenOnLoad() => await Assert.That(static () =>
        Gen.Select(Gen.Bool, Gen.Bool, Gen.Int[1, 3], Drawn.Of).Sample(
            static (preset, registered, loads) =>
            {
                var own = new ServiceViewModel();
                var service = new ServiceViewModel();
                if (registered)
                {
                    AppLocator.CurrentMutable.RegisterConstant(service);
                }

                try
                {
                    using var form = new TestForm<ServiceViewModel>();
                    if (preset)
                    {
                        form.ViewModel = own;
                    }

                    var beforeLoad = form.ViewModel;
                    form.RaiseLoad();
                    var chosen = form.ViewModel;
                    for (var i = 1; i < loads; i++)
                    {
                        form.RaiseLoad();
                    }

                    var expected = preset ? own : service;
                    var created = !preset && !registered;

                    return ReferenceEquals(beforeLoad, preset ? own : null)
                        && ReferenceEquals(form.ViewModel, chosen)
                        && chosen is not null
                        && ReferenceEquals(chosen, expected) != created;
                }
                finally
                {
                    AppLocator.CurrentMutable.UnregisterAll<ServiceViewModel>();
                }
            },
            iter: TestGenerators.FormIterations,
            threads: 1)).ThrowsNothing();
}
