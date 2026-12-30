// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the form field shows its header, state and messages.</summary>
public sealed class ReactiveFormFieldPropertyTests
{
    /// <summary>Checks each bindable property and its CLR property see the same value and default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindableProperties_MatchTheirProperties()
    {
        var fieldStates = Gen.Enum<FormFieldState>().Select(static state => (FormFieldState?)state);
        var headers = OrNull(Word.Select(static word => (object)word));
        var messages = OrNull(Word.Select(static word => (IEnumerable<ValidationMessage>)new ValidationMessage[] { new(word, word, word) }));
        var checks = BindablePropertyCheck.Holds(fieldStates, ReactiveFormField.FieldStateProperty, static (ReactiveFormField c) => c.FieldState, static (c, v) => c.FieldState = v)
            + BindablePropertyCheck.Holds(Gen.Enum<FormFieldState>(), ReactiveFormField.StateProperty, static (ReactiveFormField c) => c.State, static (c, v) => c.State = v)
            + BindablePropertyCheck.Holds(headers, ReactiveFormField.HeaderProperty, static (ReactiveFormField c) => c.Header, static (c, v) => c.Header = v)
            + BindablePropertyCheck.Holds(Text, ReactiveFormField.HelperTextProperty, static (ReactiveFormField c) => c.HelperText, static (c, v) => c.HelperText = v)
            + BindablePropertyCheck.Holds(Text, ReactiveFormField.FieldKeyProperty, static (ReactiveFormField c) => c.FieldKey, static (c, v) => c.FieldKey = v)
            + BindablePropertyCheck.Holds(messages, ReactiveFormField.MessagesProperty, static (ReactiveFormField c) => c.Messages, static (c, v) => c.Messages = v)
            + BindablePropertyCheck.Holds(Gen.Bool, ReactiveFormField.IsRequiredProperty, static (ReactiveFormField c) => c.IsRequired, static (c, v) => c.IsRequired = v);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks every property reaches the template and the description.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Properties_AreShownAndDescribed()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Text, Text, Text, Gen.Bool, Gen.Enum<FormFieldState>(), Gen.Enum<ValidationSeverity>().Array[0, 3], Drawn.Of), static input =>
        {
            var (header, helper, key, required, state, severities) = input;
            var messages = new List<ValidationMessage>(severities.Length);
            for (var index = 0; index < severities.Length; index++)
            {
                messages.Add(new("f", "F", $"m{index}", severities[index]));
            }

            var field = new ReactiveFormField { Header = header, HelperText = helper, FieldKey = key, IsRequired = required, FieldState = state, Messages = messages };
            var texts = LabelTexts(field);
            var (status, _) = ReactiveFormField.DescribeState(state);
            var description = $"{key} {header} {(required ? "Required" : string.Empty)} {status} {helper}".Trim();
            return field.State == state
                && field.FieldState == state
                && Equals(field.Header, header)
                && field.HelperText == helper
                && field.FieldKey == key
                && field.IsRequired == required
                && ReferenceEquals(field.Messages, messages)
                && messages.TrueForAll(m => texts.Contains(m.Message))
                && SemanticProperties.GetDescription(field) == description;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a null state becomes normal and the two state properties stay equal.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FieldState_FollowsState()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Enum<FormFieldState>(), Gen.Enum<FormFieldState>().Nullable(), Drawn.Of), static input =>
        {
            var (first, second) = input;
            var field = new ReactiveFormField { State = first };
            var followed = field.FieldState == first;
            field.FieldState = second;
            var assigned = field.State == (second ?? FormFieldState.Normal);
            return followed && assigned && field.FieldState == field.State;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a view header is read by its text, never by its type name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DescribeHeader_UsesVisibleText()
    {
        var checks = PropertyCheck.Holds(Word, static word =>
            ReactiveFormField.DescribeHeader(word) == word
            && ReactiveFormField.DescribeHeader(new Label { Text = word }) == word
            && ReactiveFormField.DescribeHeader(new Label()).Length == 0
            && ReactiveFormField.DescribeHeader(new BoxView()).Length == 0
            && ReactiveFormField.DescribeHeader(null).Length == 0
            && ReactiveFormField.DescribeHeader(new NullText()).Length == 0);

        var header = new Label { Text = "Name" };
        var field = new ReactiveFormField { Header = header };

        await Assert.That(checks).IsGreaterThan(0);
        await Assert.That(Find<Label>(field)).Contains(header);
        await Assert.That(SemanticProperties.GetDescription(field)).IsEqualTo("Name");
    }

    /// <summary>Checks each state and severity has its color.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Resources_MatchStateAndSeverity()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Enum<FormFieldState>(), Gen.Enum<ValidationSeverity>(), Drawn.Of), static input =>
        {
            var (state, severity) = input;
            var (status, resource) = ReactiveFormField.DescribeState(state);
            var message = ReactiveFormField.GetMessageResource(severity);
            return (status.Length == 0) == (state == FormFieldState.Normal)
                && resource.StartsWith("CrissCross", StringComparison.Ordinal)
                && message == severity switch
                {
                    ValidationSeverity.Error => "CrissCrossDangerColor",
                    ValidationSeverity.Warning => "CrissCrossCautionColor",
                    ValidationSeverity.Success => "CrissCrossSuccessColor",
                    ValidationSeverity.Pending => "CrissCrossAccentColor",
                    _ => "CrissCrossMutedTextColor",
                };
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>An object without text.</summary>
    private sealed class NullText
    {
        /// <summary>Gets the missing text.</summary>
        private static string? Missing => null;

        /// <inheritdoc />
        public override string ToString() => Missing!;
    }
}
