// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Checks a typed registration.</summary>
public sealed class NavigationRegistrationPropertyTests
{
    /// <summary>Checks a registration keeps its factories and contract and names its keys.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Registration_KeepsItsFactories()
    {
        var checkedInputs = PropertyCheck.Holds(Generators.OptionalText, static contract =>
        {
            Func<IServiceProvider, RecordingViewModel> createModel = static _ => new("made");
            Func<IServiceProvider, IViewFor<RecordingViewModel>> createView = static _ => null!;
            var registration = new NavigationRegistration<IRxObject, RecordingViewModel, IViewFor, IViewFor<RecordingViewModel>>(createModel, createView) { Contract = contract };
            return ReferenceEquals(registration.CreateViewModel, createModel)
                && ReferenceEquals(registration.CreateView, createView)
                && registration.Contract == contract
                && registration.ViewModelKey == typeof(IRxObject)
                && registration.ViewKey == typeof(IViewFor);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a registration without a factory is rejected.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Registration_RequiresBothFactories()
    {
        await Assert.That(static () => new NavigationRegistration<IRxObject, RecordingViewModel, IViewFor, IViewFor<RecordingViewModel>>(null!, static _ => null!))
            .Throws<ArgumentNullException>();
        await Assert.That(static () => new NavigationRegistration<IRxObject, RecordingViewModel, IViewFor, IViewFor<RecordingViewModel>>(static _ => new("made"), null!))
            .Throws<ArgumentNullException>();
    }
}
