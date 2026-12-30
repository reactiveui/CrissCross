// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks property descriptor groups.</summary>
public sealed class PropertyDescriptorGroupPropertyTests
{
    /// <summary>The largest number of properties or messages to generate.</summary>
    private const int MaximumItems = 4;

    /// <summary>The category of a descriptor or group that names none.</summary>
    private const string DefaultCategory = "General";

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

    /// <summary>Checks a group reports whether any of its descriptors is invalid or modified.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Group_ReportsItsDescriptors()
    {
        var descriptors = Options.Select(static options => new PropertyDescriptorModel("key", "Name", options)).Array[0, MaximumItems];

        var checkedInputs = PropertyCheck.Holds(Gen.Select(Generators.OptionalText, descriptors, Drawn.Of), static input =>
        {
            var (name, items) = input;
            var group = new PropertyDescriptorGroup(name!, items);
            return group.Name == (string.IsNullOrWhiteSpace(name) ? DefaultCategory : name.Trim())
                && ReferenceEquals(group.Descriptors, items)
                && group.Count == items.Length
                && group.HasValidationErrors == Array.Exists(items, static item => item.IsInvalid)
                && group.HasModifiedDescriptors == Array.Exists(items, static item => item.IsModified)
                && new PropertyDescriptorGroup(name!) is { Count: 0, HasValidationErrors: false, HasModifiedDescriptors: false };
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a missing name becomes the default category.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullName_IsTheDefaultCategory()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Bool, static _ => new PropertyDescriptorGroup(null!) is { Name: "General", Count: 0 });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Counts the messages of one severity.</summary>
    /// <param name="messages">The messages.</param>
    /// <param name="severity">The severity.</param>
    /// <returns>The count.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static int Count(ValidationMessage[] messages, ValidationSeverity severity) =>
        Array.FindAll(messages, candidate => candidate.Severity == severity).Length;
}
