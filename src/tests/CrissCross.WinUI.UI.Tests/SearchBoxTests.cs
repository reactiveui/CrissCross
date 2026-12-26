// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Automation.Provider;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the text, commands, and result state shown by the search box.</summary>
public sealed class SearchBoxTests
{
    /// <summary>The text supplied to the search box.</summary>
    private const string Query = "CrissCross";

    /// <summary>The template input that edits the query.</summary>
    private const string InputPart = "PART_TextBox";

    /// <summary>The template button that clears the query.</summary>
    private const string ClearButtonPart = "PART_ClearButton";

    /// <summary>Changing the query state updates the summary, and clearing the state removes it.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task QueryState_ProjectsTheResultSummary()
    {
        var result = await WinUiThread.Run(static () =>
        {
            var box = new SearchBox();
            var state = new SearchQueryState(Query, resultCount: 1);
            box.QueryState = state;
            var stateRetained = ReferenceEquals(box.QueryState, state);
            var summary = box.ResultSummary;

            box.QueryState = null;
            box.Text = null;
            box.PlaceholderText = null;
            return (StateRetained: stateRetained, Summary: summary, ClearedSummary: box.ResultSummary, box.Text, box.PlaceholderText);
        });

        await Assert.That(result.StateRetained).IsTrue();
        await Assert.That(result.Summary).IsEqualTo("1 result");
        await Assert.That(result.ClearedSummary).IsEmpty();
        await Assert.That(result.Text).IsEmpty();
        await Assert.That(result.PlaceholderText).IsEmpty();
    }

    /// <summary>Native input edits the query, and clearing it only calls a command that accepts the request.</summary>
    /// <param name="accepts">Whether the clear command accepts the request.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(false)]
    [Arguments(true)]
    public async Task ClearButton_ResetsTheQueryAndHonorsCanExecute(bool accepts)
    {
        var clear = new TestDataCommand { Accepts = accepts };
        var submit = new TestDataCommand();
        await WinUiThread.Run(async () =>
        {
            var box = new SearchBox { ClearCommand = clear, SearchCommand = submit, PlaceholderText = "Find templates" };
            await TestWindow.Show(box, async () =>
            {
                var input = await Assert.That(TestWindow.Find<Microsoft.UI.Xaml.Controls.TextBox>(box, InputPart)).IsNotNull();
                var button = await Assert.That(TestWindow.Find<Microsoft.UI.Xaml.Controls.Button>(box, ClearButtonPart)).IsNotNull();
                await Assert.That(input.PlaceholderText).IsEqualTo(box.PlaceholderText);
                await Assert.That(box.SearchCommand).IsSameReferenceAs(submit);

                input.Text = Query;
                await Assert.That(await TestWindow.WaitUntil(() => box.Text == Query)).IsTrue();

                var peer = new ButtonAutomationPeer(button);
                ((IInvokeProvider)peer.GetPattern(PatternInterface.Invoke)).Invoke();
                await Assert.That(await TestWindow.WaitUntil(() => box.Text is { Length: 0 } && input.Text.Length == 0)).IsTrue();
            });
        });

        await Assert.That(clear.Executions).IsEqualTo(accepts ? 1 : 0);
        await Assert.That(clear.Parameter).IsNull();
        await Assert.That(submit.Executions).IsZero();
    }
}
