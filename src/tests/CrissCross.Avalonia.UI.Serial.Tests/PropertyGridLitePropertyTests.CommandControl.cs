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

/// <summary>Tests for <c>PropertyGridLite</c>.</summary>
public sealed partial class PropertyGridLitePropertyTests
{
    /// <summary>Checks committing sends what is shown, and both commands follow the state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task PropertyGrid_CommitsWhatItShows()
    {
        Gen.Select(Gen.Char['a', 'z'].Array[0, Most], Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (letters, hasState, isCommitting) =>
            {
                List<object?> committed = [];
                List<object?> reset = [];
                var changes = 0;
                var text = new string(letters);
                var grid = new ExposedGrid { SearchText = text, CommitChangesCommand = new Recording(committed), ResetChangesCommand = new Recording(reset) };
                grid.CommitCommand.CanExecuteChanged += (_, _) => changes++;
                var state = hasState ? new PropertyGridState(null, null, isCommitting) : null;
                grid.InspectorState = state;
                var shown = grid.CreateVisibleState();
                grid.CommitChanges();
                grid.ResetChanges();
                return Every.One(
                    !grid.CommitCommand.CanExecute(null) && !grid.ResetCommand.CanExecute(null),
                    changes == (hasState ? 1 : 0),
                    grid.Changes == (hasState ? 1 : 0),
                    shown.SearchText == text && shown.IsCommitting == (hasState && isCommitting),
                    committed.Count == 1 && committed[0] is PropertyGridState sent && sent.SearchText == text,
                    reset.Count == 1 && ReferenceEquals(reset[0], state));
            },
            threads: 1);

        await Assert.That(new PropertyGridLite().ResetCommand.CanExecute(null)).IsFalse();
    }
}
