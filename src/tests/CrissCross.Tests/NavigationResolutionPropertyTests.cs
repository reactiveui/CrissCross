// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks both forms of a navigation result.</summary>
public sealed class NavigationResolutionPropertyTests
{
    /// <summary>Checks the results keep their values and drop a blank contract.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Results_NormalizeTheContract()
    {
        var inputs = Gen.Select(Generators.OptionalText, Gen.OneOf((object?)null, "parameter"), Gen.Enum<NavigationType>(), Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (contract, parameter, type) = input;
            var expected = string.IsNullOrWhiteSpace(contract) ? null : contract;
            using var model = new RecordingViewModel("model");
            var view = new TypedView();
            var result = new NavigationResolution(model, view, contract, parameter, type);
            var generic = new NavigationResolution<RecordingViewModel, TypedView>(model, view, contract, parameter, type);
            return ReferenceEquals(result.ViewModel, model)
                && ReferenceEquals(result.View, view)
                && result.Contract == expected
                && ReferenceEquals(result.Parameter, parameter)
                && result.NavigationType == type
                && ReferenceEquals(generic.ViewModel, model)
                && ReferenceEquals(generic.View, view)
                && generic.Contract == expected
                && ReferenceEquals(generic.Parameter, parameter)
                && generic.NavigationType == type;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks both result forms require a view model and a view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullParts_AreRejected()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Enum<NavigationType>(), static type =>
        {
            using var model = new RecordingViewModel("model");
            var view = new TypedView();
            return Nulls.Rejected(() => _ = new NavigationResolution(null!, view, null, null, type), Nulls.ViewModel)
                && Nulls.Rejected(() => _ = new NavigationResolution(model, null!, null, null, type), Nulls.View)
                && Nulls.Rejected(() => _ = new NavigationResolution<RecordingViewModel, TypedView>(null!, view, null, null, type), Nulls.ViewModel)
                && Nulls.Rejected(() => _ = new NavigationResolution<RecordingViewModel, TypedView>(model, null!, null, null, type), Nulls.View);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>A view typed to the recording view model.</summary>
    private sealed class TypedView : IViewFor<RecordingViewModel>
    {
        /// <inheritdoc/>
        public RecordingViewModel? ViewModel { get; set; }

        /// <inheritdoc/>
        object? IViewFor.ViewModel
        {
            get => ViewModel;
            set => ViewModel = (RecordingViewModel?)value;
        }
    }
}
