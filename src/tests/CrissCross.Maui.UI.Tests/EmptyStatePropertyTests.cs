// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the empty state shows its model and only offers complete actions.</summary>
public sealed class EmptyStatePropertyTests
{
    /// <summary>Checks each bindable property and its CLR property see the same value and default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindableProperties_MatchTheirProperties()
    {
        var models = OrNull(Word.Select(static word => new EmptyStateModel(word)));
        var checks = BindablePropertyCheck.Holds(models, EmptyState.ModelProperty, static (EmptyState c) => c.Model, static (c, v) => c.Model = v)
            + BindablePropertyCheck.Holds(Commands, EmptyState.PrimaryCommandProperty, static (EmptyState c) => c.PrimaryCommand, static (c, v) => c.PrimaryCommand = v);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the labels and buttons match the model and primary command.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Model_ShowsTextAndCompleteActions()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Text, Text, Gen.Enum<EmptyStateVariant>(), Text, Text, Gen.Bool, Drawn.Of), static input =>
        {
            var (title, message, variant, primary, secondary, overrideCommand) = input;
            var modelCommand = new RecordingCommand();
            var command = overrideCommand ? new RecordingCommand() : null;
            var model = new EmptyStateModel(title!, message, variant, primary, modelCommand, secondary, modelCommand);
            var control = new EmptyState { Model = model, PrimaryCommand = command };
            var labels = Find<Label>(control);
            var buttons = Find<Button>(control);
            var shown = EmptyState.GetTitle(model);
            return ReferenceEquals(control.Model, model)
                && ReferenceEquals(control.PrimaryCommand, command)
                && labels[0].Text == EmptyState.GetVariantGlyph(variant)
                && labels[1].Text == shown
                && labels[2].IsVisible == !string.IsNullOrWhiteSpace(message)
                && buttons[0].IsVisible == !string.IsNullOrWhiteSpace(primary)
                && buttons[1].IsVisible == !string.IsNullOrWhiteSpace(secondary)
                && ReferenceEquals(buttons[0].Command, command ?? modelCommand)
                && SemanticProperties.GetDescription(control) == EmptyState.GetAccessibleDescription(shown, message ?? string.Empty);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks titles, glyphs and descriptions have a value for every input.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Helpers_CoverEveryVariant()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Enum<EmptyStateVariant>(), Text, Word, Drawn.Of), static input =>
        {
            var (variant, message, title) = input;
            var glyph = variant switch
            {
                EmptyStateVariant.Error => "!",
                EmptyStateVariant.Offline => "\u21AF", // zigzag arrow
                EmptyStateVariant.NoResults => "\u2315", // search glyph
                EmptyStateVariant.PermissionRequired => "\u2298", // circled slash
                _ => "\u2205", // empty set
            };
            return EmptyState.GetVariantGlyph(variant) == glyph
                && EmptyState.GetTitle(null) == "No content"
                && EmptyState.GetTitle(new(title)) == title
                && EmptyState.GetAccessibleDescription(title, message ?? string.Empty) == (string.IsNullOrWhiteSpace(message) ? title : $"{title} {message}");
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
