// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using Button = Avalonia.Controls.Button;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the dialog tests share.</summary>
internal static class DialogFixtures
{
    /// <summary>The title of the dialog.</summary>
    internal const string Heading = "Unsaved file";

    /// <summary>The text of the dialog.</summary>
    internal const string Question = "Keep the changes?";

    /// <summary>The caption of the primary button.</summary>
    internal const string SaveCaption = "Save";

    /// <summary>The caption of the secondary button.</summary>
    internal const string DiscardCaption = "Discard";

    /// <summary>The caption of the close button.</summary>
    internal const string CloseCaption = "Close";

    /// <summary>The longest time to wait for a dialog to close.</summary>
    internal static readonly TimeSpan CloseTimeout = TimeSpan.FromSeconds(10);

    /// <summary>Shows a dialog and lays it out.</summary>
    /// <param name="dialog">The dialog.</param>
    /// <returns>The result to come.</returns>
    internal static Task<ContentDialogResult> Show(ContentDialog dialog)
    {
        var result = dialog.ShowAsync();
        Dispatcher.UIThread.RunJobs();
        return result;
    }

    /// <summary>Creates a dialog with three buttons and a place to show it.</summary>
    /// <returns>The dialog.</returns>
    internal static ContentDialog CreateDialog() =>
        new() { Title = Heading, Content = Question, PrimaryButtonText = SaveCaption, SecondaryButtonText = DiscardCaption, ContentPresenter = new() };

    /// <summary>Creates a message box with three buttons.</summary>
    /// <returns>The message box.</returns>
    internal static MessageBox CreateMessageBox() =>
        new() { Title = Heading, Content = Question, PrimaryButtonText = SaveCaption, SecondaryButtonText = DiscardCaption };

    /// <summary>Finds a button by its caption.</summary>
    /// <param name="control">The control that shows it.</param>
    /// <param name="caption">The caption.</param>
    /// <returns>The button.</returns>
    /// <exception cref="InvalidOperationException">There is no such button.</exception>
    internal static Button FindButton(Control control, string caption)
    {
        foreach (var visual in control.GetVisualDescendants())
        {
            if (visual is Button button && Equals(button.Content, caption))
            {
                return button;
            }
        }

        throw new InvalidOperationException($"There is no {caption} button.");
    }

    /// <summary>Checks whether a control shows some text.</summary>
    /// <param name="control">The control.</param>
    /// <param name="text">The text.</param>
    /// <returns>Whether the text is visible.</returns>
    internal static bool HasText(Control control, string text)
    {
        foreach (var visual in control.GetVisualDescendants())
        {
            if (visual is global::Avalonia.Controls.TextBlock { IsEffectivelyVisible: true } block && block.Text == text)
            {
                return true;
            }
        }

        return false;
    }
}
