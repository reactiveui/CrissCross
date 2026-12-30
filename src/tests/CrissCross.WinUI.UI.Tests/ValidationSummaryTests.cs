// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the commands that <see cref="ValidationSummary"/> offers to its item templates.</summary>
public sealed class ValidationSummaryTests
{
    /// <summary>Only the navigation command is offered.</summary>
    /// <param name="name">The name of the command.</param>
    /// <param name="expected">Whether the control offers it.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(nameof(ValidationSummary.NavigateToFieldCommand), true)]
    [Arguments("SummaryState", false)]
    public async Task HasItemCommand_OffersOnlyNavigation(string name, bool expected) =>
        await Assert.That(((IItemCommandSource)new ValidationSummary()).HasItemCommand(name)).IsEqualTo(expected);
}
