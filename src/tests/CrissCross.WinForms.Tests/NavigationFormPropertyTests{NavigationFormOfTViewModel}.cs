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
    /// <summary>Verifies the typed and untyped properties always read back the latest value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task ViewModel_RoundTripsThroughBothProperties() => await Assert.That(static () =>
        Gen.Select(Gen.Bool, Gen.Int[-1, 2], Drawn.Of).Array[1, 8].Sample(
            static changes =>
            {
                FirstViewModel[] models = [new(), new(), new()];
                using var form = new NavigationForm<FirstViewModel>();
                var untyped = (IViewFor)form;
                foreach (var (typed, choice) in changes)
                {
                    var model = choice < 0 ? null : models[choice];
                    if (typed)
                    {
                        form.ViewModel = model;
                    }
                    else
                    {
                        untyped.ViewModel = model;
                    }

                    if (!ReferenceEquals(form.ViewModel, model) || !ReferenceEquals(untyped.ViewModel, model))
                    {
                        return false;
                    }
                }

                return true;
            },
            iter: TestGenerators.FormIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies the untyped property rejects any other type and keeps the current view model.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task ViewModel_OfAnotherType_IsRejected() => await Assert.That(static () =>
        Gen.OneOf(
            Gen.Const(static () => (object)new SecondViewModel()),
            Gen.String.Select(static x => (object)x),
            Gen.Int.Select(static x => (object)x)).Sample(
            static other =>
            {
                var own = new FirstViewModel();
                using var form = new NavigationForm<FirstViewModel> { ViewModel = own };
                try
                {
                    ((IViewFor)form).ViewModel = other;
                    return false;
                }
                catch (InvalidCastException)
                {
                    return ReferenceEquals(form.ViewModel, own);
                }
            },
            iter: TestGenerators.FormIterations,
            threads: 1)).ThrowsNothing();
}
