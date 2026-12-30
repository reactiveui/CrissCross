// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>PropertyGridLite</c>.</summary>
public sealed partial class PropertyGridLitePropertyTests
{
    /// <summary>Verifies committing sends the searched state and resetting sends the inspected one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PropertyGridLite_SendsItsState() =>
        await Assert.That(await UiProperty.Sample(
            static () => new PropertyGridLite(),
            Gen.Select(Gen.String[Gen.Char.AlphaNumeric, 0, 4], Gen.Bool, Gen.Bool, Drawn.Of),
            static (grid, input) =>
            {
                var (text, hasState, allowed) = input;
                var commit = new RecordingCommand(allowed);
                var reset = new RecordingCommand(allowed);
                var state = hasState ? new PropertyGridState([new PropertyDescriptorModel("key", "name")]) : null;
                grid.InspectorState = state;
                grid.SearchText = text;
                grid.CommitChangesCommand = commit;
                grid.ResetChangesCommand = reset;
                var visible = grid.CreateVisibleState();
                grid.CommitChanges();
                grid.ResetChanges();
                return visible.SearchText == text && visible.DescriptorCount == (hasState ? 1 : 0)
                    && commit.Sent.Count == (allowed ? 1 : 0)
                    && reset.Sent.Count == (allowed ? 1 : 0)
                    && (!allowed || ((PropertyGridState)commit.Sent[0]!).SearchText == text)
                    && (!allowed || ReferenceEquals(reset.Sent[0], state))
                    && grid.CommitCommand.CanExecute(null) == (state is { CanCommit: true })
                    && grid.ResetCommand.CanExecute(null) == (state is { CanReset: true });
            })).IsTrue();
}
