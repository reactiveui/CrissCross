// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Property tests for <c>AutoSuggestBoxState</c>.</summary>
public sealed class AutoSuggestBoxStatePropertyTests
{
    /// <summary>The values of the record, with the choices each one takes.</summary>
    private static readonly StateMember<AutoSuggestBoxState>[] Members =
    [
        StateChanges.Member(
            static (AutoSuggestBoxState state, object? value) => state with { SelectedItem = value },
            static state => state.SelectedItem,
            StateValues.OrNull([new object(), new object()])),
        StateChanges.Member(
            static (AutoSuggestBoxState state, string? value) => state with { ChosenText = value },
            static state => state.ChosenText,
            StateValues.OrNull(["apple", "banana"])),
        StateChanges.Member(
            static (AutoSuggestBoxState state, bool? value) => state with { IsHwndHookSubscribed = value },
            static state => state.IsHwndHookSubscribed,
            StateValues.OrNone([false, true])),
        StateChanges.Member(
            static (AutoSuggestBoxState state, System.Windows.Controls.TextBox? value) => state with { TextBox = value },
            static state => state.TextBox,
            StateValues.OrNull(StateValues.Instances<System.Windows.Controls.TextBox>())),
        StateChanges.Member(
            static (AutoSuggestBoxState state, System.Windows.Controls.ListView? value) => state with { SuggestionsList = value },
            static state => state.SuggestionsList,
            StateValues.OrNull(StateValues.Instances<System.Windows.Controls.ListView>())),
        StateChanges.Member(
            static (AutoSuggestBoxState state, bool value) => state with { ChangingTextAfterSuggestionChosen = value },
            static state => state.ChangingTextAfterSuggestionChosen,
            [false, true]),
        StateChanges.Member(
            static (AutoSuggestBoxState state, bool value) => state with { IsChangedTextOutSideOfTextBox = value },
            static state => state.IsChangedTextOutSideOfTextBox,
            [false, true]),
    ];

    /// <summary>Checks each change sets one value, as separate variables would, and leaves earlier copies alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_MatchSeparateVariables() =>
        await Assert.That(static () => StateChanges.Check(default(AutoSuggestBoxState), Members)).ThrowsNothing();
}
