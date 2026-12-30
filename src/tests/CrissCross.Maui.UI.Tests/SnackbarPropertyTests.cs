// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the snackbar mirrors its properties.</summary>
public sealed class SnackbarPropertyTests
{
    /// <summary>Checks each bindable property and its CLR property see the same value and default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindableProperties_MatchTheirProperties()
    {
        var checks = BindablePropertyCheck.Holds(Gen.Bool, Snackbar.IsShownProperty, static (Snackbar c) => c.IsShown, static (c, v) => c.IsShown = v)
            + BindablePropertyCheck.Holds(Gen.Bool, Snackbar.IsCloseButtonEnabledProperty, static (Snackbar c) => c.IsCloseButtonEnabled, static (c, v) => c.IsCloseButtonEnabled = v)
            + BindablePropertyCheck.Holds(Text, Snackbar.TitleProperty, static (Snackbar c) => c.Title, static (c, v) => c.Title = v)
            + BindablePropertyCheck.Holds(Text, Snackbar.MessageProperty, static (Snackbar c) => c.Message, static (c, v) => c.Message = v)

            // A new snackbar supplies its own command, which hides it.
            + BindablePropertyCheck.Holds(
                Commands,
                Snackbar.CloseCommandProperty,
                static (Snackbar c) => c.CloseCommand,
                static (c, v) => c.CloseCommand = v,
                static c =>
                {
                    c.Show();
                    c.CloseCommand!.Execute(null);
                    return !c.IsShown;
                });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks showing makes the snackbar visible, from shown or hidden and as often as asked.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Show_AlwaysShows()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Bool, Text, Drawn.Of), static input =>
        {
            var (shown, message) = input;
            var snackbar = new Snackbar { IsShown = shown, Message = message };
            snackbar.Show();
            snackbar.Show();
            return snackbar.IsShown && snackbar.IsVisible;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks visibility, text and the close button follow the properties.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Properties_AreShown()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Text, Text, Drawn.Of), static input =>
        {
            var (shown, enabled, hasCommand, title, message) = input;
            var command = hasCommand ? new RecordingCommand() : null;
            var snackbar = new Snackbar { IsShown = shown, IsCloseButtonEnabled = enabled, Title = title, Message = message, CloseCommand = command };
            var labels = Find<Label>(snackbar);
            return snackbar.IsShown == shown
                && snackbar.IsVisible == shown
                && snackbar.IsCloseButtonEnabled == enabled
                && snackbar.Title == title
                && snackbar.Message == message
                && ReferenceEquals(snackbar.CloseCommand, command)
                && labels[0].IsVisible == !string.IsNullOrWhiteSpace(title)
                && Find<Button>(snackbar)[0].IsVisible == (enabled && hasCommand)
                && SemanticProperties.GetDescription(snackbar) == $"{title}: {message}";
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks show makes it visible and the default command hides it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Show_ThenClose_Hides()
    {
        var snackbar = new Snackbar();
        snackbar.Show();
        var shown = snackbar.IsVisible;
        snackbar.CloseCommand!.Execute(null);

        await Assert.That(shown).IsTrue();
        await Assert.That(snackbar.IsVisible).IsFalse();
    }
}
