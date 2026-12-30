// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks searching, grouping and counting for any properties.</summary>
public sealed class PropertyGridStatePropertyTests
{
    /// <summary>The most properties.</summary>
    private const int MaximumProperties = 6;

    /// <summary>The largest number of properties or messages to generate.</summary>
    private const int MaximumItems = 4;

    /// <summary>Generates properties with few names and categories, so that searches and groups overlap.</summary>
    private static readonly Gen<PropertyDescriptorModel> Property = Gen.Select(
        Gen.OneOf("width", "height"),
        Gen.OneOf(null, " ", "Layout", "layout"),
        Gen.OneOf<object?>(null, 1, true, "Wide"),
        Gen.OneOf<object?>(null, 1, true, "Wide"),
        Gen.Bool,
        Gen.Enum<ValidationSeverity>().Nullable(),
        static (key, category, value, original, readOnly, severity) => new PropertyDescriptorModel(key, "Extent", new()
        {
            Category = category,
            Value = value,
            OriginalValue = original,
            IsReadOnly = readOnly,
            ValidationMessages = severity is { } kind ? [new(null, null, "message", kind)] : null,
        }));

    /// <summary>Validation messages of every severity.</summary>
    private static readonly Gen<ValidationMessage> Message = Gen.Enum<ValidationSeverity>()
        .Select(static severity => new ValidationMessage("field", "Field", "message", severity));

    /// <summary>Property values of the kinds that are displayed differently.</summary>
    private static readonly Gen<object?> Value = Gen.OneOf<object?>(
        null,
        string.Empty,
        " ",
        "Wide",
        1,
        1.5,
        true,
        false,
        new DateTime(2026, 3, 4, 5, 6, 7, DateTimeKind.Utc),
        new DateTimeOffset(2026, 3, 4, 5, 6, 7, TimeSpan.FromHours(10)));

    /// <summary>Property descriptors with every option.</summary>
    private static readonly Gen<PropertyDescriptorOptions> Options = Gen.Select(
        Gen.Select(Generators.OptionalText, Gen.Enum<PropertyEditorKind>(), Value, Value, Gen.Bool, Drawn.Of),
        Gen.Select(Generators.OptionalText, Generators.OptionalCommand, Generators.OptionalCommand, Message.Array[0, MaximumItems], Value.Array[0, MaximumItems], Drawn.Of),
        static (first, second) => new PropertyDescriptorOptions
        {
            Category = first.First,
            EditorKind = first.Second,
            Value = first.Third,
            OriginalValue = first.Fourth,
            IsReadOnly = first.Fifth,
            TemplateKey = second.First,
            SetValueCommand = second.Second,
            ResetCommand = second.Third,
            ValidationMessages = second.Fourth,
            Choices = second.Fifth,
        });

    /// <summary>Checks the visible properties, that groups hold each of them once, and that counts ignore the search.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task State_SearchesAndGroups()
    {
        var inputs = Gen.Select(Property.Array[0, MaximumProperties], Gen.OneOf(null, " ", "WID", " lay ", "general", "extent", "missing"), Gen.Bool, Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (properties, search, committing) = input;
            var state = new PropertyGridState(properties, search, committing);
            var visible = Array.FindAll(properties, candidate => Matches(candidate, search?.Trim() ?? string.Empty));
            var modified = Array.FindAll(properties, static candidate => !Equals(candidate.Value, candidate.OriginalValue)).Length;
            var invalid = Array.FindAll(properties, static candidate => Array.Exists([.. candidate.ValidationMessages], static message => message.Severity == ValidationSeverity.Error)).Length;
            return state.VisibleDescriptors.SequenceEqual(visible)
                && HoldsEachOnce(state.Categories, visible)
                && state.ModifiedDescriptorCount == modified
                && state.InvalidDescriptorCount == invalid
                && state.CanCommit == (modified > 0 && invalid == 0 && !committing);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a property grid's counts, commands, summary and lookup.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Grid_SummarizesItsDescriptors()
    {
        var descriptor = Gen.Select(Gen.OneOf("a", "A", "b"), Options, static (key, options) => new PropertyDescriptorModel(key, "Name", options));
        var inputs = Gen.Select(descriptor.Array[0, MaximumItems], Gen.OneOf("a", "A", "missing"), Generators.OptionalText, Gen.Bool, Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (items, key, search, committing) = input;
            var grid = new PropertyGridState(items, search, committing);
            var modified = Array.FindAll(items, static item => item.IsModified).Length;
            var invalid = Array.FindAll(items, static item => item.IsInvalid).Length;
            var summary = $"{items.Length} properties";
            if (items.Length == 0)
            {
                summary = "No properties";
            }
            else if (invalid > 0)
            {
                summary = $"{items.Length} properties, {invalid} invalid";
            }
            else if (modified > 0)
            {
                summary = $"{items.Length} properties, {modified} modified";
            }

            return grid.Descriptors.SequenceEqual(items)
                && grid.SearchText == search
                && grid.IsCommitting == committing
                && grid.DescriptorCount == items.Length
                && grid.VisibleDescriptorCount == grid.VisibleDescriptors.Count
                && grid.EditableDescriptorCount == Array.FindAll(items, static item => !item.IsReadOnly).Length
                && grid.HasSearch == !string.IsNullOrWhiteSpace(search)
                && grid.HasModifications == modified > 0
                && grid.HasValidationErrors == invalid > 0
                && grid.CanReset == (!committing && Array.Exists(items, static item => item.CanReset))
                && grid.SummaryText == summary
                && ReferenceEquals(grid.GetDescriptor(key), Array.Find(items, item => item.Key == key));
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks the shorter grid constructors show everything and are not committing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Grid_ShortConstructorsShowEverything()
    {
        var checkedInputs = PropertyCheck.Holds(Generators.OptionalText, static search =>
        {
            PropertyDescriptorModel[] items = [new("key", "Name")];
            return new PropertyGridState() is { DescriptorCount: 0, VisibleDescriptorCount: 0, IsCommitting: false, SearchText: null }
                && new PropertyGridState(items) is { VisibleDescriptorCount: 1, SearchText: null, IsCommitting: false }
                && new PropertyGridState(items, search) is { DescriptorCount: 1, IsCommitting: false } grid
                && grid.SearchText == search;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a missing key finds no descriptor.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullKey_FindsNoDescriptor()
    {
        var checkedInputs = PropertyCheck.Holds(Generators.RequiredText, static key => new PropertyGridState([new(key, key)]).GetDescriptor(null!) is null);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks that the groups have distinct names and hold the visible properties, in order, under their own category.</summary>
    /// <param name="groups">The groups.</param>
    /// <param name="visible">The visible properties.</param>
    /// <returns>Whether every visible property is in its group and nothing else is.</returns>
    private static bool HoldsEachOnce(IReadOnlyList<PropertyDescriptorGroup> groups, PropertyDescriptorModel[] visible)
    {
        var names = new HashSet<string>(StringComparer.Ordinal);
        var grouped = 0;
        foreach (var group in groups)
        {
            if (!names.Add(group.Name) || !group.Descriptors.SequenceEqual(Array.FindAll(visible, candidate => candidate.Category == group.Name)))
            {
                return false;
            }

            grouped += group.Count;
        }

        return grouped == visible.Length;
    }

    /// <summary>Checks whether any text a property shows contains the search text.</summary>
    /// <param name="property">The property.</param>
    /// <param name="search">The trimmed search text.</param>
    /// <returns>Whether it matches.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool Matches(PropertyDescriptorModel property, string search) =>
        Array.Exists(
            [property.Key, property.DisplayName, property.Category, property.Value?.ToString() ?? string.Empty],
            text => text.Contains(search, StringComparison.OrdinalIgnoreCase));
}
