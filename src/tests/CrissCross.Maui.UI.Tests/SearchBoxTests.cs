// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Maui.UI.Tests.MauiUiControlBehaviorFixtures;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>SearchBox</c>.</summary>
public sealed class SearchBoxTests
{
    /// <summary>Verifies that submitting a search trims outer whitespace before passing the query to the command.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task SearchBox_SubmitSearch_InvokesSubmitCommandWithNormalizedText()
    {
        var command = new CaptureCommand();
        var target = new SearchBox { Text = "  pump  ", SubmitCommand = command };

        _ = target.SubmitSearch();

        await Assert.That(command.LastParameter).IsEqualTo("pump");
    }

    /// <summary>Verifies a search box projects its state text and does not submit without an executable command.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task SearchBox_StateProjectionAndUnavailableCommand_AreSafe()
    {
        var state = new SearchQueryState(" state text ");
        var target = new SearchBox { SearchState = state, };

        var submitted = target.SubmitSearch();

        await Assert.That(target.Text).IsEqualTo(" state text ");
        await Assert.That(submitted).IsFalse();
    }
}
