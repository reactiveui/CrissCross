// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using PropertyGridLite = CrissCross.Reactive.WinUI.UI.Controls.PropertyGridLite;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using PropertyGridLite = CrissCross.WinUI.UI.Controls.PropertyGridLite;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>PropertyGridLite</c>.</summary>
public sealed partial class PropertyGridLitePropertyTests
{
    /// <summary>The commands stay the same objects, and an empty grid shows an empty state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CommitCommandAndResetCommandAndCreateVisibleState_AreReadyOnANewGrid() =>
        await Assert.That(await UiProperty.Sample(
            static () => new PropertyGridLite(),
            Gen.String[Gen.Char.AlphaNumeric, 0, 6],
            static (grid, search) =>
            {
                grid.SearchText = search;
                var commit = grid.CommitCommand;
                var reset = grid.ResetCommand;
                return ReferenceEquals(commit, grid.CommitCommand) && ReferenceEquals(reset, grid.ResetCommand)
                    && !ReferenceEquals(commit, reset) && grid.CreateVisibleState() is not null;
            })).IsTrue();
}
