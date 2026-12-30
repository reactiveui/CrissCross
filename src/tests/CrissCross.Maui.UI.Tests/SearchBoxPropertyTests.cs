// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the search box submits trimmed text.</summary>
public sealed class SearchBoxPropertyTests
{
    /// <summary>Checks each bindable property and its CLR property see the same value and default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindableProperties_MatchTheirProperties()
    {
        var states = OrNull(Word.Select(static word => new SearchQueryState(word)));
        var checks = BindablePropertyCheck.Holds(states, SearchBox.SearchStateProperty, static (SearchBox c) => c.SearchState, static (c, v) => c.SearchState = v)
            + BindablePropertyCheck.Holds(Commands, SearchBox.SubmitCommandProperty, static (SearchBox c) => c.SubmitCommand, static (c, v) => c.SubmitCommand = v);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the state text is shown and submitted without surrounding spaces.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SubmitSearch_SendsTrimmedText()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Text, Gen.Bool, Gen.Bool, Drawn.Of), static input =>
        {
            var (text, hasCommand, allowed) = input;
            var command = hasCommand ? new RecordingCommand { Allowed = allowed } : null;
            var state = new SearchQueryState(text);
            var box = new SearchBox { SearchState = state, SubmitCommand = command };
            var shown = box.Text == state.Text || (box.Text ?? string.Empty) == (state.Text ?? string.Empty);
            var submitted = box.SubmitSearch();
            return shown
                && ReferenceEquals(box.SearchState, state)
                && ReferenceEquals(box.SubmitCommand, command)
                && submitted == (hasCommand && allowed)
                && (!submitted || Equals(command!.Executed[0], (box.Text ?? string.Empty).Trim()));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the search button submits, a missing state keeps the text and no text submits empty.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SearchButton_Submits()
    {
        var command = new RecordingCommand();
        var box = new SearchBox { SubmitCommand = command };
        ((ISearchBarController)box).OnSearchButtonPressed();
        box.Text = null;
        box.SearchState = new(" kept ");
        box.SearchState = null;
        ((ISearchBarController)box).OnSearchButtonPressed();
        box.Text = null;
        _ = box.SubmitSearch();

        await Assert.That(command.Executed).IsEquivalentTo(new object?[] { string.Empty, "kept", string.Empty });
    }
}
