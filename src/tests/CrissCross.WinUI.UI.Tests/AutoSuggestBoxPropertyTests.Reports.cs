// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Subject = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBox;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Subject = CrissCross.WinUI.UI.Controls.AutoSuggestBox;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the reports of <c>AutoSuggestBox</c>.</summary>
public sealed partial class AutoSuggestBoxPropertyTests
{
    /// <summary>A query and a choice reach their handlers with what was given, also after the parts are taken again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task QuerySubmittedAndSuggestionChosenAndAcquireTemplateResources_ReportWhatWasGiven() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ReportProbe(),
            Gen.Select(UiValues.Text, Gen.Int[0, 3], Drawn.Of),
            static (box, input) =>
            {
                var (text, acquisitions) = input;
                for (var index = 0; index < acquisitions; index++)
                {
                    box.Acquire();
                }

                List<string> queries = [];
                List<object> choices = [];
                EventHandler<AutoSuggestBoxQuerySubmittedEventArgs> query = (_, args) => queries.Add(args.QueryText);
                EventHandler<AutoSuggestBoxSuggestionChosenEventArgs> choice = (_, args) => choices.Add(args.SelectedItem);
                box.QuerySubmitted += query;
                box.SuggestionChosen += choice;
                box.Submit(text);
                box.Choose(text);
                box.QuerySubmitted -= query;
                box.SuggestionChosen -= choice;
                return queries.Count == 1 && queries[0] == text && choices.Count == 1 && Equals(choices[0], text);
            })).IsTrue();

    /// <summary>Reaches the protected members.</summary>
    private sealed class ReportProbe : Subject
    {
        /// <summary>Takes the template parts.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Acquire() => AcquireTemplateResources();

        /// <summary>Submits a query.</summary>
        /// <param name="text">The query.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Submit(string text) => OnQuerySubmitted(text);

        /// <summary>Chooses a suggestion.</summary>
        /// <param name="item">The suggestion.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Choose(object item) => OnSuggestionChosen(item);
    }
}
