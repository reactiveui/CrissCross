// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks validation messages.</summary>
public sealed class ValidationMessagePropertyTests
{
    /// <summary>Checks a validation message trims its text and reports what it can.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Message_NormalizesItsText()
    {
        var inputs = Gen.Select(Generators.OptionalText, Generators.OptionalText, Generators.RequiredText, Gen.Enum<ValidationSeverity>(), Generators.OptionalCommand, Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (key, name, text, severity, remediation) = input;
            var message = new ValidationMessage(key, name, text, severity, remediation);
            var field = string.IsNullOrWhiteSpace(key) ? null : key.Trim();
            var display = string.IsNullOrWhiteSpace(name) ? null : name.Trim();
            return message.FieldKey == field
                && message.FieldDisplayName == display
                && message.Message == text.Trim()
                && message.Severity == severity
                && ReferenceEquals(message.RemediationCommand, remediation)
                && message.HasField == field is not null
                && message.IsBlocking == (severity == ValidationSeverity.Error)
                && message.HasRemediation == remediation is not null
                && message.DisplayText == (display is null ? text.Trim() : $"{display}: {text.Trim()}")
                && new ValidationMessage(key, name, text) is { Severity: ValidationSeverity.Error, RemediationCommand: null }
                && new ValidationMessage(key, name, text, severity) is { RemediationCommand: null };
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks blank message text is rejected.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Message_RejectsBlankText()
    {
        var checkedInputs = PropertyCheck.Holds(Generators.BlankText, static text => Rejects(() => new ValidationMessage("key", "Name", text!)));

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Checks every constructor requires the message text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullMessage_IsRejected()
    {
        var inputs = Gen.Select(Generators.OptionalText, Gen.Enum<ValidationSeverity>(), Generators.OptionalCommand, Drawn.Of);

        var checkedInputs = PropertyCheck.Holds(inputs, static input =>
        {
            var (field, severity, command) = input;
            return Nulls.Rejected(() => _ = new ValidationMessage(field, field, null!), Nulls.Message)
                && Nulls.Rejected(() => _ = new ValidationMessage(field, field, null!, severity), Nulls.Message)
                && Nulls.Rejected(() => _ = new ValidationMessage(field, field, null!, severity, command), Nulls.Message);
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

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
