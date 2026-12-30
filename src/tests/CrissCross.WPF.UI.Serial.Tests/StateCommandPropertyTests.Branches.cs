// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Takes both sides of the choices in <c>StateCommand</c>.</summary>
public sealed class StateCommandPropertyTests
{
    /// <summary>A change is announced whether or not anything listens.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RaiseCanExecuteChanged_ReachesAListenerIfThereIsOne()
    {
        StateCommand command = new(static () => { }, static () => true);
        command.RaiseCanExecuteChanged();
        var raised = 0;
        command.CanExecuteChanged += (_, _) => raised++;
        command.RaiseCanExecuteChanged();
        await Assert.That(raised).IsEqualTo(1);
    }
}
