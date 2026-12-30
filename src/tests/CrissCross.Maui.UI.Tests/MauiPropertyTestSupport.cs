// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using CsCheck;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Generators and view tree helpers shared by the property tests.</summary>
internal static class MauiPropertyTestSupport
{
    /// <summary>The longest generated word.</summary>
    private const int MaximumLength = 6;

    /// <summary>The number of color channel steps.</summary>
    private const int ChannelSteps = 255;

    /// <summary>Gets a generator of non-blank words.</summary>
    internal static Gen<string> Word { get; } = Gen.String[Gen.Char["abcXYZ019"], 1, MaximumLength];

    /// <summary>Gets a generator of text that is often null, empty or blank.</summary>
    internal static Gen<string?> Text { get; } = Gen.OneOf(
        Gen.Const((string?)null),
        Gen.Const((string?)string.Empty),
        Gen.Const((string?)"  "),
        Word.Select(AsNullable));

    /// <summary>Gets a generator of opaque colors.</summary>
    internal static Gen<Color> Colour { get; } =
        Gen.Select(Gen.Int[0, ChannelSteps], Gen.Int[0, ChannelSteps], Gen.Int[0, ChannelSteps], Color.FromRgb);

    /// <summary>Gets a generator of new commands, or no command.</summary>
    internal static Gen<ICommand?> Commands { get; } = OrNull(Gen.Const(static () => (ICommand)new RecordingCommand()));

    /// <summary>Gets a generator of colors, or no color.</summary>
    internal static Gen<Color?> OptionalColour { get; } = OrNull(Colour);

    /// <summary>Adds the missing value to a generator of objects.</summary>
    /// <typeparam name="T">The object type.</typeparam>
    /// <param name="values">The generator of objects.</param>
    /// <returns>A generator of those objects and null.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Gen<T?> OrNull<T>(Gen<T> values)
        where T : class => Gen.OneOf(Gen.Const((T?)null), values.Select(static value => (T?)value));

    /// <summary>Lists an element and everything below it in the visual tree.</summary>
    /// <typeparam name="T">The element type to keep.</typeparam>
    /// <param name="root">The root element.</param>
    /// <returns>The matching elements in tree order.</returns>
    internal static List<T> Find<T>(object root)
    {
        var found = new List<T>();
        Add(root, found);
        return found;
    }

    /// <summary>Presses a button the way a platform does, which runs its command and then its click handlers.</summary>
    /// <param name="button">The button.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void Press(Button button) => ((IButtonController)button).SendClicked();

    /// <summary>Checks two sequences hold equal items in the same order.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="left">The first items.</param>
    /// <param name="right">The second items.</param>
    /// <returns>Whether the sequences match.</returns>
    internal static bool SameItems<T>(IReadOnlyList<T> left, IReadOnlyList<T> right)
    {
        if (left.Count != right.Count)
        {
            return false;
        }

        for (var index = 0; index < left.Count; index++)
        {
            if (!EqualityComparer<T>.Default.Equals(left[index], right[index]))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Keeps the items of one type.</summary>
    /// <typeparam name="T">The type to keep.</typeparam>
    /// <param name="items">The items.</param>
    /// <returns>The matching items.</returns>
    internal static List<T> OfKind<T>(System.Collections.IEnumerable items)
    {
        var found = new List<T>();
        foreach (var item in items)
        {
            if (item is T match)
            {
                found.Add(match);
            }
        }

        return found;
    }

    /// <summary>Describes what each element of a visual tree shows, so that two trees can be compared.</summary>
    /// <param name="root">The root element.</param>
    /// <returns>One line for each element, in tree order.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static List<string> Describe(object root) => Find<Element>(root).ConvertAll(static element =>
    {
        var shown = element switch
        {
            Label label => label.Text,
            Button button => $"{button.Text} {button.IsEnabled} {button.CommandParameter is not null}",
            Entry entry => entry.Text,
            Switch toggle => $"{toggle.IsToggled}",
            Picker picker => $"{picker.SelectedIndex} {string.Join('|', picker.Items)}",
            DatePicker date => $"{date.Date}",
            VisualElement visual => $"{visual.IsVisible}",
            _ => string.Empty,
        };
        return $"{element.GetType().Name}: {shown} / {SemanticProperties.GetDescription(element)}";
    });

    /// <summary>Gets the text of each label.</summary>
    /// <param name="root">The root element.</param>
    /// <returns>The label texts in tree order.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static List<string?> LabelTexts(object root) => Find<Label>(root).ConvertAll(static label => (string?)label.Text);

    /// <summary>Widens a word to nullable text.</summary>
    /// <param name="word">The word to widen.</param>
    /// <returns>The same word.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static string? AsNullable(string word) => word;

    /// <summary>Adds matching elements to a list.</summary>
    /// <typeparam name="T">The element type to keep.</typeparam>
    /// <param name="element">The element to inspect.</param>
    /// <param name="found">The list to add to.</param>
    private static void Add<T>(object element, List<T> found)
    {
        if (element is T match)
        {
            found.Add(match);
        }

        foreach (var child in ((IVisualTreeElement)element).GetVisualChildren())
        {
            Add(child, found);
        }
    }

    /// <summary>A command that records what it was asked to run.</summary>
    internal sealed class RecordingCommand : ICommand
    {
        /// <inheritdoc />
        public event EventHandler? CanExecuteChanged;

        /// <summary>Gets or sets a value indicating whether the command can run.</summary>
        internal bool Allowed { get; set; } = true;

        /// <summary>Gets the parameters the command ran with.</summary>
        internal List<object?> Executed { get; } = [];

        /// <summary>Gets the number of availability listeners.</summary>
        internal int ListenerCount => CanExecuteChanged?.GetInvocationList().Length ?? 0;

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => Allowed;

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Execute(object? parameter) => Executed.Add(parameter);

        /// <summary>Tells listeners that availability may have changed.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
