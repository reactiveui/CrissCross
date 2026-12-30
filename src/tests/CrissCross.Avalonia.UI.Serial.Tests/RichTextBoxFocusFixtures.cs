// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using Button = Avalonia.Controls.Button;
using StackPanel = Avalonia.Controls.StackPanel;
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text box focus tests share.</summary>
public static class RichTextBoxFocusFixtures
{
    /// <summary>The content.</summary>
    internal const string Words = "alpha bravo charlie";

    /// <summary>The content after the selected word is typed over.</summary>
    internal const string Replaced = "alpha Z charlie";

    /// <summary>The typed text.</summary>
    internal const string Typed = "Z";

    /// <summary>The start of the selected word.</summary>
    internal const int Start = 6;

    /// <summary>The length of the selected word.</summary>
    internal const int Length = 5;

    /// <summary>The ways focus comes back to the editor without a pointer.</summary>
    public enum Way
    {
        /// <summary>Focus moved by code.</summary>
        Code = 0,

        /// <summary>The Tab key.</summary>
        Tab = 1,

        /// <summary>Another window taking focus, and this one coming back.</summary>
        Window = 2,

        /// <summary>Shift and Tab, from the control after the editor.</summary>
        ShiftTab = 3,
    }

    /// <summary>Writes a selection and caret.</summary>
    /// <param name="start">The selection start.</param>
    /// <param name="end">The selection end.</param>
    /// <param name="caret">The caret.</param>
    /// <returns>The description.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string Describe(int start, int end, int caret) =>
        string.Create(CultureInfo.InvariantCulture, $"start {start} end {end} caret {caret}");

    /// <summary>Finds a button of a ribbon by its label.</summary>
    /// <param name="ribbon">The ribbon.</param>
    /// <param name="label">The label.</param>
    /// <returns>The button.</returns>
    /// <exception cref="InvalidOperationException">The ribbon has no such button.</exception>
    internal static Button FindButton(RichTextEditorRibbon ribbon, string label)
    {
        foreach (var visual in ribbon.GetVisualDescendants())
        {
            if (visual is Button button && Equals(button.Content, label))
            {
                return button;
            }
        }

        throw new InvalidOperationException($"The ribbon has no {label} button.");
    }

    /// <summary>A window holding a button, an editor and another button.</summary>
    internal sealed class Scene : IDisposable
    {
        /// <summary>The width of the window.</summary>
        private const int Width = 600;

        /// <summary>The height of the window.</summary>
        private const int Height = 400;

        /// <summary>The height of the editor.</summary>
        private const int EditorHeight = 200;

        /// <summary>The button after the editor.</summary>
        private readonly Button _after = new() { Content = "after" };

        /// <summary>Initializes a new instance of the <see cref="Scene"/> class.</summary>
        /// <param name="source">The content of the editor.</param>
        /// <param name="pages">Whether page layout is on.</param>
        internal Scene(string source, bool pages)
        {
            Editor = new() { Text = source, EditMode = RichTextEditMode.Edit, IsPageLayoutEnabled = pages, Height = EditorHeight };
            Panel = new() { Children = { Before, Editor, _after } };
            Window = new() { Content = Panel, Width = Width, Height = Height };
            Window.Show();
            Dispatcher.UIThread.RunJobs();
        }

        /// <summary>Gets the button before the editor.</summary>
        internal Button Before { get; } = new() { Content = "before" };

        /// <summary>Gets the editor.</summary>
        internal RichTextBox Editor { get; }

        /// <summary>Gets the panel.</summary>
        internal StackPanel Panel { get; }

        /// <summary>Gets the window.</summary>
        internal Window Window { get; }

        /// <summary>Gets the box the editor takes typing in.</summary>
        /// <exception cref="InvalidOperationException">The editor has no box.</exception>
        internal global::Avalonia.Controls.TextBox Box
        {
            get
            {
                foreach (var visual in Editor.GetVisualDescendants())
                {
                    if (visual is global::Avalonia.Controls.TextBox { Name: "PART_TextBox" } box)
                    {
                        return box;
                    }
                }

                throw new InvalidOperationException("The editor has no editing box.");
            }
        }

        /// <summary>Gets the part of the box that lays its text out.</summary>
        /// <exception cref="InvalidOperationException">The box has none.</exception>
        internal global::Avalonia.Controls.Presenters.TextPresenter Presenter
        {
            get
            {
                foreach (var visual in Box.GetVisualDescendants())
                {
                    if (visual is global::Avalonia.Controls.Presenters.TextPresenter presenter)
                    {
                        return presenter;
                    }
                }

                throw new InvalidOperationException("The editing box has no text presenter.");
            }
        }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Dispose() => Window.Close();

        /// <summary>Moves focus away from the editor and back.</summary>
        /// <param name="way">How it comes back.</param>
        internal void LeaveAndReturn(Way way)
        {
            if (way == Way.Window)
            {
                var button = new Button();
                var other = new Window { Content = button, Width = Width, Height = Height };
                _ = Editor.Focus();
                other.Show();
                _ = button.Focus();
                Dispatcher.UIThread.RunJobs();
                other.Close();
                Window.Activate();
                _ = Editor.Focus();
            }
            else if (way == Way.Code)
            {
                _ = Before.Focus();
                Dispatcher.UIThread.RunJobs();
                _ = Editor.Focus();
            }
            else
            {
                var backwards = way == Way.ShiftTab;
                _ = (backwards ? _after : Before).Focus();
                Dispatcher.UIThread.RunJobs();
                Window.KeyPressQwerty(PhysicalKey.Tab, backwards ? RawInputModifiers.Shift : RawInputModifiers.None);
            }

            Dispatcher.UIThread.RunJobs();
        }

        /// <summary>Types text into whatever has focus.</summary>
        /// <param name="text">The text.</param>
        internal void Type(string text)
        {
            Window.KeyTextInput(text);
            Dispatcher.UIThread.RunJobs();
        }

        /// <summary>Writes the selection and caret of the editor.</summary>
        /// <returns>The description.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal string Describe() => RichTextBoxFocusFixtures.Describe(Editor.SelectionStart, Editor.SelectionEnd, Editor.CaretIndex);
    }
}
