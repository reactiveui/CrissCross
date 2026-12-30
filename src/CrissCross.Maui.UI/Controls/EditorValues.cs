// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#else
namespace CrissCross.Maui.UI.Controls;
#endif

/// <summary>Converts between descriptor values and the values that the generated editors show.</summary>
internal static class EditorValues
{
    /// <summary>Finds the position of a value in a list.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="items">The list to search, or <see langword="null"/>.</param>
    /// <param name="value">The value to find.</param>
    /// <returns>The zero-based position of the first match, or -1 when there is none.</returns>
    internal static int IndexOf<T>(IReadOnlyList<T>? items, T value)
    {
        for (var index = 0; index < (items?.Count ?? 0); index++)
        {
            if (EqualityComparer<T>.Default.Equals(items![index], value))
            {
                return index;
            }
        }

        return -1;
    }

    /// <summary>Gets the item that a picker has selected.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="items">The items behind the picker, or <see langword="null"/>.</param>
    /// <param name="index">The selected position.</param>
    /// <param name="selected">The selected item when the position is valid.</param>
    /// <returns><c>true</c> when the position is inside the list; otherwise, <c>false</c>.</returns>
    internal static bool TryGetSelected<T>(IReadOnlyList<T>? items, int index, out T? selected)
    {
        if (items is null || index < 0 || index >= items.Count)
        {
            selected = default;
            return false;
        }

        selected = items[index];
        return true;
    }

    /// <summary>Gets the text a picker shows for a choice.</summary>
    /// <param name="choice">The choice, which may be null.</param>
    /// <returns>The invariant text of the choice.</returns>
    internal static string ChoiceText(object? choice) => Convert.ToString(choice, CultureInfo.InvariantCulture) ?? string.Empty;

    /// <summary>Gets the date a date picker shows for a value.</summary>
    /// <param name="value">The descriptor value.</param>
    /// <param name="today">The date to show when the value is not a date.</param>
    /// <returns>The date part that the value holds, or <paramref name="today"/>.</returns>
    internal static DateTime PickerDate(object? value, DateTime today) => value switch
    {
        DateTime date => date,
        DateTimeOffset date => date.DateTime,
        DateOnly date => date.ToDateTime(TimeOnly.MinValue),
        _ => today,
    };
}
