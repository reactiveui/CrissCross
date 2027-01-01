// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Represents platform-neutral state for a descriptor-driven property inspector.</summary>
[System.Diagnostics.DebuggerDisplay("PropertyGridState: {Descriptors}")]
public sealed class PropertyGridState
{
    /// <inheritdoc />
    public PropertyGridState()
        : this(null, null, false) { }

    /// <inheritdoc />
    public PropertyGridState(IReadOnlyList<PropertyDescriptorModel>? descriptors)
        : this(descriptors, null, false) { }

    /// <inheritdoc />
    public PropertyGridState(IReadOnlyList<PropertyDescriptorModel>? descriptors, string? searchText)
        : this(descriptors, searchText, false) { }

    /// <summary>Initializes a new instance of the <see cref="PropertyGridState"/> class.</summary>
    /// <param name="descriptors">The property descriptors.</param>
    /// <param name="searchText">The optional search text.</param>
    /// <param name="isCommitting">A value indicating whether a commit operation is active.</param>
    public PropertyGridState(IReadOnlyList<PropertyDescriptorModel>? descriptors, string? searchText, bool isCommitting)
    {
        Descriptors = descriptors ?? [];
        SearchText = searchText;
        IsCommitting = isCommitting;
        var visibleDescriptors = FindVisible(Descriptors, searchText);
        VisibleDescriptors = visibleDescriptors;
        Categories = GroupByCategory(visibleDescriptors);
    }

    /// <summary>Gets the property descriptors.</summary>
    public IReadOnlyList<PropertyDescriptorModel> Descriptors { get; }

    /// <summary>Gets the optional search text.</summary>
    public string? SearchText { get; }

    /// <summary>Gets a value indicating whether a commit operation is active.</summary>
    public bool IsCommitting { get; }

    /// <summary>Gets the descriptors visible after search filtering.</summary>
    public IReadOnlyList<PropertyDescriptorModel> VisibleDescriptors { get; }

    /// <summary>Gets the visible descriptors grouped by category.</summary>
    public IReadOnlyList<PropertyDescriptorGroup> Categories { get; }

    /// <summary>Gets the total descriptor count.</summary>
    public int DescriptorCount => Descriptors.Count;

    /// <summary>Gets the visible descriptor count after search filtering.</summary>
    public int VisibleDescriptorCount => VisibleDescriptors.Count;

    /// <summary>Gets the editable descriptor count.</summary>
    public int EditableDescriptorCount => CountEditableDescriptors();

    /// <summary>Gets the modified descriptor count.</summary>
    public int ModifiedDescriptorCount => CountModifiedDescriptors();

    /// <summary>Gets the invalid descriptor count.</summary>
    public int InvalidDescriptorCount => CountInvalidDescriptors();

    /// <summary>Gets a value indicating whether search text is active.</summary>
    public bool HasSearch => !string.IsNullOrWhiteSpace(SearchText);

    /// <summary>Gets a value indicating whether any descriptor is modified.</summary>
    public bool HasModifications => ModifiedDescriptorCount > 0;

    /// <summary>Gets a value indicating whether any descriptor has blocking validation.</summary>
    public bool HasValidationErrors => InvalidDescriptorCount > 0;

    /// <summary>Gets a value indicating whether modified descriptors can be committed.</summary>
    public bool CanCommit => HasModifications && !HasValidationErrors && !IsCommitting;

    /// <summary>Gets a value indicating whether at least one descriptor can be reset.</summary>
    public bool CanReset => !IsCommitting && HasResettableDescriptor();

    /// <summary>Gets a compact inspector summary.</summary>
    public string SummaryText
    {
        get
        {
            if (DescriptorCount == 0)
            {
                return "No properties";
            }

            var invalid = InvalidDescriptorCount;
            if (invalid > 0)
            {
                return string.Create(CultureInfo.InvariantCulture, $"{DescriptorCount} properties, {invalid} invalid");
            }

            var modified = ModifiedDescriptorCount;
            return modified > 0
                ? string.Create(CultureInfo.InvariantCulture, $"{DescriptorCount} properties, {modified} modified")
                : string.Create(CultureInfo.InvariantCulture, $"{DescriptorCount} properties");
        }
    }

    /// <summary>Finds a descriptor by stable key.</summary>
    /// <param name="key">The descriptor key.</param>
    /// <returns>The descriptor when present; otherwise, <c>null</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public PropertyDescriptorModel? GetDescriptor(string key) => KeyedItems.Find(Descriptors, key);

    /// <summary>Determines whether one string contains another using ordinal-ignore-case comparison.</summary>
    /// <param name="source">The source text.</param>
    /// <param name="value">The value to find.</param>
    /// <returns><c>true</c> when the source contains the value; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool Contains(string source, string value) =>
        source.Contains(value, System.StringComparison.OrdinalIgnoreCase);

    /// <summary>Finds the descriptors that match a search.</summary>
    /// <param name="descriptors">The descriptors.</param>
    /// <param name="searchText">The search text. Blank text matches everything.</param>
    /// <returns>The matching descriptors, in order.</returns>
    private static PropertyDescriptorModel[] FindVisible(IReadOnlyList<PropertyDescriptorModel> descriptors, string? searchText)
    {
        PropertyDescriptorModel[] visible = [.. descriptors];
        if (string.IsNullOrWhiteSpace(searchText))
        {
            return visible;
        }

        var text = searchText!.Trim();
        var count = 0;
        foreach (var descriptor in visible)
        {
            if (!MatchesSearch(descriptor, text))
            {
                continue;
            }

            visible[count] = descriptor;
            count++;
        }

        System.Array.Resize(ref visible, count);
        return visible;
    }

    /// <summary>Groups descriptors by category. The categories and their descriptors keep their order.</summary>
    /// <param name="descriptors">The descriptors.</param>
    /// <returns>One group for each category.</returns>
    private static PropertyDescriptorGroup[] GroupByCategory(PropertyDescriptorModel[] descriptors)
    {
        List<List<PropertyDescriptorModel>> members = [];
        foreach (var descriptor in descriptors)
        {
            var group = FindGroup(members, descriptor.Category);
            if (group is null)
            {
                group = [];
                members.Add(group);
            }

            group.Add(descriptor);
        }

        if (members.Count == 0)
        {
            return [];
        }

        var groups = new PropertyDescriptorGroup[members.Count];
        for (var index = 0; index < groups.Length; index++)
        {
            groups[index] = new(members[index][0].Category, members[index]);
        }

        return groups;
    }

    /// <summary>Finds the group of a category. Descriptors of one category usually stand together, so the newest group is tried first.</summary>
    /// <param name="groups">The groups. Each one has at least one descriptor.</param>
    /// <param name="category">The category.</param>
    /// <returns>The group, or <c>null</c> when the category has none yet.</returns>
    private static List<PropertyDescriptorModel>? FindGroup(List<List<PropertyDescriptorModel>> groups, string category)
    {
        for (var index = groups.Count - 1; index >= 0; index--)
        {
            if (string.Equals(groups[index][0].Category, category, System.StringComparison.Ordinal))
            {
                return groups[index];
            }
        }

        return null;
    }

    /// <summary>Determines whether a descriptor matches a search.</summary>
    /// <param name="descriptor">The descriptor.</param>
    /// <param name="searchText">The search text without space around it.</param>
    /// <returns><c>true</c> when the descriptor matches; otherwise, <c>false</c>.</returns>
    private static bool MatchesSearch(PropertyDescriptorModel descriptor, string searchText) =>
        Contains(descriptor.Key, searchText)
        || Contains(descriptor.DisplayName, searchText)
        || Contains(descriptor.Category, searchText)
        || Contains(descriptor.ValueDisplayText, searchText);

    /// <summary>Counts editable descriptors.</summary>
    /// <returns>The editable descriptor count.</returns>
    private int CountEditableDescriptors()
    {
        var count = 0;
        for (var index = 0; index < Descriptors.Count; index++)
        {
            var descriptor = Descriptors[index];
            if (descriptor.CanEdit)
            {
                count++;
            }
        }

        return count;
    }

    /// <summary>Counts modified descriptors.</summary>
    /// <returns>The modified descriptor count.</returns>
    private int CountModifiedDescriptors()
    {
        var count = 0;
        for (var index = 0; index < Descriptors.Count; index++)
        {
            var descriptor = Descriptors[index];
            if (descriptor.IsModified)
            {
                count++;
            }
        }

        return count;
    }

    /// <summary>Counts invalid descriptors.</summary>
    /// <returns>The invalid descriptor count.</returns>
    private int CountInvalidDescriptors()
    {
        var count = 0;
        for (var index = 0; index < Descriptors.Count; index++)
        {
            var descriptor = Descriptors[index];
            if (descriptor.IsInvalid)
            {
                count++;
            }
        }

        return count;
    }

    /// <summary>Determines whether a descriptor can be reset.</summary>
    /// <returns><c>true</c> when a descriptor can be reset; otherwise, <c>false</c>.</returns>
    private bool HasResettableDescriptor()
    {
        for (var index = 0; index < Descriptors.Count; index++)
        {
            var descriptor = Descriptors[index];
            if (descriptor.CanReset)
            {
                return true;
            }
        }

        return false;
    }
}
