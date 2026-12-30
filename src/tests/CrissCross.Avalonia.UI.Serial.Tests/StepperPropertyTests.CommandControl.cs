// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using static CrissCross.Avalonia.UI.Tests.CommandControlPropertyFixtures;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>Stepper</c>.</summary>
public sealed partial class StepperPropertyTests
{
    /// <summary>Checks only an available step is entered, by key, command or the neighbour commands.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Stepper_EntersOnlyAvailableSteps()
    {
        var steps = Gen.Int[0, 2].Array[1, Most];

        Gen.Select(steps, Gen.Int[0, Most - 1], Gen.Int[0, Most], Drawn.Of).Sample(
            static (kinds, current, asked) => Enters(kinds, current % kinds.Length, asked),
            threads: 1);

        await Assert.That(new Stepper().PreviousStepCommand.CanExecute(null)).IsFalse();
    }
}
