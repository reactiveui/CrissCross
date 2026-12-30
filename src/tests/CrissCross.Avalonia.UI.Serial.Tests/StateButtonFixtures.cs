// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.VisualTree;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the state button tests share.</summary>
internal static class StateButtonFixtures
{
    /// <summary>The number of items on a page.</summary>
    internal const int PageSize = 10;

    /// <summary>The number of items that fill three pages.</summary>
    internal const int ThreePages = 30;

    /// <summary>The index of the last of three pages.</summary>
    internal const int LastPage = 2;

    /// <summary>The key of the first step.</summary>
    internal const string FirstKey = "first";

    /// <summary>The key of the second step.</summary>
    internal const string SecondKey = "second";

    /// <summary>The key of the step that cannot be entered.</summary>
    internal const string ClosedKey = "closed";

    /// <summary>The title of the first step, and the caption of the button for the first page.</summary>
    internal const string FirstCaption = "First";

    /// <summary>The caption of the button that applies filters.</summary>
    internal const string ApplyCaption = "Apply";

    /// <summary>The caption of the button that saves changes.</summary>
    internal const string CommitCaption = "Commit";

    /// <summary>The caption of the button that moves on.</summary>
    internal const string NextCaption = "Next";

    /// <summary>Finds the last button with a caption, which is the control's own rather than an item's.</summary>
    /// <param name="control">The control.</param>
    /// <param name="caption">The caption.</param>
    /// <returns>The button.</returns>
    /// <exception cref="InvalidOperationException">The control has no such button.</exception>
    internal static Button FindButton(Control control, string caption)
    {
        Button? found = null;
        foreach (var visual in control.GetVisualDescendants())
        {
            if (visual is Button button && Equals(button.Content, caption))
            {
                found = button;
            }
        }

        return found ?? throw new InvalidOperationException($"The control has no {caption} button.");
    }
}
