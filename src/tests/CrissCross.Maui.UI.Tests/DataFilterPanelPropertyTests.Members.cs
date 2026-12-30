// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the data filter panel builds editors and query states that agree with its descriptors.</summary>
public sealed partial class DataFilterPanelPropertyTests
{
    /// <summary>The key of the text filter.</summary>
    private const string TextKey = "text";

    /// <summary>The key of the choice filter.</summary>
    private const string ChoiceKey = "choice";

    /// <summary>The key of the flag filter.</summary>
    private const string FlagKey = "flag";

    /// <summary>The key of the date filter.</summary>
    private const string DateKey = "date";

    /// <summary>The key of the number filter.</summary>
    private const string NumberKey = "number";

    /// <summary>A date inside the range of a date picker.</summary>
    private static readonly DateTime _day = new(2_026, 3, 4, 0, 0, 0, DateTimeKind.Unspecified);

    /// <summary>The choices of the choice filter.</summary>
    private static readonly object?[] _choices = ["Open", "Closed", null];

    /// <summary>Makes a state with one descriptor for each editor kind.</summary>
    /// <returns>The state.</returns>
    private static DataFilterPanelState State() => new(
        [
            new(TextKey, "Body", FilterEditorKind.Text, null, null, "default"),
            new(ChoiceKey, ChoiceKey, FilterEditorKind.Enum, null, _choices, "Open"),
            new(FlagKey, "Flag", FilterEditorKind.Boolean),
            new(DateKey, "Date", FilterEditorKind.Date, null, null, _day),
            new(NumberKey, "Number", FilterEditorKind.Number),
        ],
        [new(TextKey, FilterOperator.StartsWith, "seed")]);
}
