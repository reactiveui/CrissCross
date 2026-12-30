// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks the property descriptor options.</summary>
public sealed class PropertyDescriptorOptionsPropertyTests
{
    /// <summary>Checks the options keep what they are given and start as an empty text property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Options_KeepTheirValues()
    {
        var inputs = Gen.Select(Generators.OptionalText, Gen.Enum<PropertyEditorKind>(), Gen.Bool, Generators.OptionalCommand, Generators.OptionalText, Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (category, kind, readOnly, command, template) = input;
            var value = new object();
            object?[] choices = [value];
            ValidationMessage[] messages = [];
            var options = new PropertyDescriptorOptions
            {
                Category = category,
                EditorKind = kind,
                Value = value,
                OriginalValue = choices,
                IsReadOnly = readOnly,
                Choices = choices,
                SetValueCommand = command,
                ResetCommand = command,
                ValidationMessages = messages,
                TemplateKey = template,
            };
            return options.Category == category
                && options.EditorKind == kind
                && ReferenceEquals(options.Value, value)
                && ReferenceEquals(options.OriginalValue, choices)
                && options.IsReadOnly == readOnly
                && ReferenceEquals(options.Choices, choices)
                && ReferenceEquals(options.SetValueCommand, command)
                && ReferenceEquals(options.ResetCommand, command)
                && ReferenceEquals(options.ValidationMessages, messages)
                && options.TemplateKey == template
                && new PropertyDescriptorOptions() is { EditorKind: PropertyEditorKind.Text, Category: null, Value: null, Choices: null, IsReadOnly: false };
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
