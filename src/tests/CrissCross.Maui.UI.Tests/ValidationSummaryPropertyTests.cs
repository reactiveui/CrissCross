// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the validation summary lists every message with its severity.</summary>
public sealed class ValidationSummaryPropertyTests
{
    /// <summary>Checks the bindable property and its CLR property see the same value and default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindableProperties_MatchTheirProperties()
    {
        var states = OrNull(Word.Select(static word => new ValidationSummaryState([new(word, word, word)])));
        var checks = BindablePropertyCheck.Holds(states, ValidationSummary.SummaryStateProperty, static (ValidationSummary c) => c.SummaryState, static (c, v) => c.SummaryState = v);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the heading and rows match the state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SummaryState_ListsEveryMessage()
    {
        var messages = Gen.Select(Gen.Enum<ValidationSeverity>(), Word, static (severity, text) => new ValidationLine(severity, text)).Array[0, 4];
        var checks = PropertyCheck.Holds(Gen.Select(messages, Gen.Bool, Drawn.Of), static input =>
        {
            var (items, missing) = input;
            var state = missing
                ? null
                : new ValidationSummaryState(Array.ConvertAll(items, static m => new ValidationMessage("f", "Field", m.Text, m.Severity)));
            var control = new ValidationSummary { SummaryState = state };
            var labels = Find<Label>(control);
            var heading = state?.SummaryText ?? "No validation messages";
            var rows = OfKind<ValidationMessage>(state?.Messages ?? [])
                .ConvertAll(static m => (string?)$"{ValidationSummary.GetSeverityPrefix(m.Severity)} {m.DisplayText}");
            var shown = LabelTexts(control);
            return ReferenceEquals(control.SummaryState, state)
                && labels[0].Text == heading
                && SameItems(shown.GetRange(1, shown.Count - 1), rows)
                && SemanticProperties.GetDescription(control) == heading;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a summary that changes state shows what a new summary shows, and keeps its rows.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SummaryState_Replaced_KeepsRowsAndMatchesANewSummary()
    {
        var messages = Gen.Select(Gen.Enum<ValidationSeverity>(), Word, static (severity, text) => new ValidationLine(severity, text)).Array[0, 4];
        var checks = PropertyCheck.Holds(Gen.Select(messages, messages, Drawn.Of), static input =>
        {
            var (first, second) = input;
            var control = new ValidationSummary { SummaryState = State(first) };
            var before = Find<Label>(control);
            var state = State(second);
            control.SummaryState = state;
            var after = Find<Label>(control);
            var kept = after.GetRange(0, Math.Min(first.Length, second.Length) + 1);
            return SameItems(Describe(control), Describe(new ValidationSummary { SummaryState = state }))
                && after.Count == second.Length + 1
                && SameItems(kept, before.GetRange(0, kept.Count));
        });

        await Assert.That(checks).IsGreaterThan(0);

        static ValidationSummaryState State(ValidationLine[] items) =>
            new(Array.ConvertAll(items, static item => new ValidationMessage("f", "Field", item.Text, item.Severity)));
    }

    /// <summary>Checks each severity has its prefix and color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Severity_HasPrefixAndColor()
    {
        var checks = PropertyCheck.Holds(Gen.Enum<ValidationSeverity>(), static severity =>
        {
            var (prefix, resource) = severity switch
            {
                ValidationSeverity.Error => new("Error:", "CrissCrossDangerColor"),
                ValidationSeverity.Warning => new("Warning:", "CrissCrossCautionColor"),
                ValidationSeverity.Pending => new("Pending:", "CrissCrossMutedTextColor"),
                ValidationSeverity.Success => new("Success:", "CrissCrossSuccessColor"),
                _ => Drawn.Of("Info:", "CrissCrossTextColor"),
            };
            return ValidationSummary.GetSeverityPrefix(severity) == prefix && ValidationSummary.GetSeverityTextResource(severity) == resource;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
