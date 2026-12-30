// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks property descriptors.</summary>
public sealed class PropertyDescriptorModelPropertyTests
{
    /// <summary>The category of a descriptor or group that names none.</summary>
    private const string DefaultCategory = "General";

    /// <summary>The largest number of properties or messages to generate.</summary>
    private const int MaximumItems = 4;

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

    /// <summary>Validation messages of every severity.</summary>
    private static readonly Gen<ValidationMessage> Message = Gen.Enum<ValidationSeverity>()
        .Select(static severity => new ValidationMessage("field", "Field", "message", severity));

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

    /// <summary>Checks a property descriptor normalizes its text and derives its state from value and messages.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Descriptor_DerivesItsState()
    {
        var inputs = Gen.Select(Generators.RequiredText, Generators.RequiredText, Options, Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (key, name, options) = input;
            var model = new PropertyDescriptorModel(key, name, options);
            var category = string.IsNullOrWhiteSpace(options.Category) ? DefaultCategory : options.Category.Trim();
            var modified = !Equals(options.Value, options.OriginalValue);
            ValidationMessage[] messages = [.. options.ValidationMessages!];
            return model.Key == key.Trim()
                && model.DisplayName == name.Trim()
                && model.Category == category
                && model.CategoryKey == $"{category}:{key.Trim()}"
                && model.EditorKind == options.EditorKind
                && ReferenceEquals(model.Value, options.Value)
                && ReferenceEquals(model.OriginalValue, options.OriginalValue)
                && model.IsReadOnly == options.IsReadOnly
                && ReferenceEquals(model.Choices, options.Choices)
                && ReferenceEquals(model.SetValueCommand, options.SetValueCommand)
                && ReferenceEquals(model.ResetCommand, options.ResetCommand)
                && ReferenceEquals(model.ValidationMessages, options.ValidationMessages)
                && model.TemplateKey == (string.IsNullOrWhiteSpace(options.TemplateKey) ? null : options.TemplateKey.Trim())
                && model.HasValue == (options.Value is not null && !(options.Value is string text && string.IsNullOrWhiteSpace(text)))
                && model.HasChoices == options.Choices!.Count > 0
                && model.HasValidationMessages == messages.Length > 0
                && model.IsInvalid == (Count(messages, ValidationSeverity.Error) > 0)
                && model.IsPending == (Count(messages, ValidationSeverity.Pending) > 0)
                && model.IsModified == modified
                && model.CanEdit == !options.IsReadOnly
                && model.CanReset == (!options.IsReadOnly && modified && options.ResetCommand is not null)
                && model.ValueDisplayText == Format(options.Value);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks a new value changes nothing else.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Descriptor_WithValueChangesOnlyTheValue()
    {
        var checkedInputs = PropertyCheck.Holds(Gen.Select(Options, Value, Drawn.Of), static input =>
        {
            var (options, value) = input;
            var before = new PropertyDescriptorModel("key", "Name", options);
            var after = before.WithValue(value);
            return ReferenceEquals(after.Value, value)
                && ReferenceEquals(before.Value, options.Value)
                && after.Key == before.Key
                && after.DisplayName == before.DisplayName
                && after.Category == before.Category
                && after.EditorKind == before.EditorKind
                && ReferenceEquals(after.OriginalValue, before.OriginalValue)
                && after.IsReadOnly == before.IsReadOnly
                && ReferenceEquals(after.Choices, before.Choices)
                && ReferenceEquals(after.SetValueCommand, before.SetValueCommand)
                && ReferenceEquals(after.ResetCommand, before.ResetCommand)
                && ReferenceEquals(after.ValidationMessages, before.ValidationMessages)
                && after.TemplateKey == before.TemplateKey;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks blank keys or names and missing options are rejected, and the defaults are empty.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Descriptor_RejectsBlankNames()
    {
        var checkedInputs = PropertyCheck.Holds(Generators.BlankText, static blank =>
        {
            var plain = new PropertyDescriptorModel("key", "Name");
            return Rejects(() => new PropertyDescriptorModel(blank!, "Name"))
                && Rejects(() => new PropertyDescriptorModel("key", blank!))
                && Rejects(static () => new PropertyDescriptorModel("key", "Name", null!))
                && plain is { Category: DefaultCategory, EditorKind: PropertyEditorKind.Text, Value: null, TemplateKey: null, HasChoices: false, HasValidationMessages: false };
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks both constructors require a key and a name, and the longer one its options.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullArguments_AreRejected()
    {
        var checkedInputs = PropertyCheck.Holds(Generators.RequiredText, static text =>
            Nulls.Rejected(() => _ = new PropertyDescriptorModel(null!, text), Nulls.Key)
            && Nulls.Rejected(() => _ = new PropertyDescriptorModel(text, null!), Nulls.DisplayName)
            && Nulls.Rejected(() => _ = new PropertyDescriptorModel(null!, text, new()), Nulls.Key)
            && Nulls.Rejected(() => _ = new PropertyDescriptorModel(text, null!, new()), Nulls.DisplayName)
            && Nulls.Rejected(() => _ = new PropertyDescriptorModel(text, text, null!), Nulls.Options));

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Counts the messages of one severity.</summary>
    /// <param name="messages">The messages.</param>
    /// <param name="severity">The severity.</param>
    /// <returns>The count.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static int Count(ValidationMessage[] messages, ValidationSeverity severity) =>
        Array.FindAll(messages, candidate => candidate.Severity == severity).Length;

    /// <summary>Formats a value as a property grid shows it.</summary>
    /// <param name="value">The value.</param>
    /// <returns>Dates to the minute, anything else in the invariant culture.</returns>
    private static string? Format(object? value) => value switch
    {
        null => string.Empty,
        DateTime date => date.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
        DateTimeOffset date => date.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
        _ => Convert.ToString(value, CultureInfo.InvariantCulture),
    };

    /// <summary>Gets whether an action throws an argument exception.</summary>
    /// <param name="create">The action.</param>
    /// <returns>Whether it was rejected.</returns>
    private static bool Rejects(Func<object> create)
    {
        try
        {
            _ = create();
            return false;
        }
        catch (ArgumentException)
        {
            return true;
        }
    }
}
