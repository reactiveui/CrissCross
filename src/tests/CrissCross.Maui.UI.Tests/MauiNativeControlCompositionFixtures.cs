// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace CrissCross.Maui.UI.Tests;

/// <summary>The setup the maui native control composition tests share.</summary>
internal static class MauiNativeControlCompositionFixtures
{
    /// <summary>The selected time range label.</summary>
    internal const string ShiftWindowLabel = "Shift window";

    /// <summary>Provides the pager page size used by tests.</summary>
    internal const int PageSize = 10;

    /// <summary>Provides the pager total item count used by tests.</summary>
    internal const int TotalItemCount = 25;

    /// <summary>Provides the middle page index used by tests.</summary>
    internal const int MiddlePageIndex = 1;

    /// <summary>Provides the next page index expected after pressing Next.</summary>
    internal const int NextPageIndex = 2;

    /// <summary>Provides the expected composed pager button count.</summary>
    internal const int PagerButtonCount = 4;

    /// <summary>Provides the expected composed theme button count when high contrast is supported.</summary>
    internal const int ThemeButtonCount = 4;

    /// <summary>Provides the expected single element count.</summary>
    internal const int ExpectedSingleCount = 1;

    /// <summary>Provides the expected number of endpoint input pairs.</summary>
    internal const int EndpointInputCount = 2;

    /// <summary>Provides the fixed sample year used by range tests.</summary>
    internal const int RangeYear = 2026;

    /// <summary>Provides the fixed sample month used by range tests.</summary>
    internal const int RangeMonth = 9;

    /// <summary>Provides the fixed sample day used by range tests.</summary>
    internal const int RangeDay = 6;

    /// <summary>Provides the fixed sample start hour used by range tests.</summary>
    internal const int RangeStartHour = 8;

    /// <summary>Provides the fixed sample end hour used by range tests.</summary>
    internal const int RangeEndHour = 10;

    /// <summary>Provides the fixed minute/second component used by range tests.</summary>
    internal const int EmptyTimeComponent = 0;

    /// <summary>Provides the end offset hour used by the mixed-offset range test.</summary>
    internal const int MixedRangeEndOffsetHours = 2;

    /// <summary>Provides a valid range start offset used by tests.</summary>
    internal static readonly DateTimeOffset RangeStart = new(
        RangeYear,
        RangeMonth,
        RangeDay,
        RangeStartHour,
        EmptyTimeComponent,
        EmptyTimeComponent,
        TimeSpan.Zero);

    /// <summary>Provides a valid range end offset used by tests.</summary>
    internal static readonly DateTimeOffset RangeEnd = new(
        RangeYear,
        RangeMonth,
        RangeDay,
        RangeEndHour,
        EmptyTimeComponent,
        EmptyTimeComponent,
        TimeSpan.Zero);

    /// <summary>Finds descendants of the requested MAUI element type.</summary>
    /// <typeparam name="T">The descendant element type.</typeparam>
    /// <param name="root">The root element.</param>
    /// <returns>The matching descendants.</returns>
    internal static List<T> FindDescendants<T>(Element root)
        where T : Element
    {
        var matches = new List<T>();
        AddDescendants(root, matches);
        return matches;
    }

    /// <summary>Adds descendants of the requested type to the supplied list.</summary>
    /// <typeparam name="T">The descendant element type.</typeparam>
    /// <param name="element">The element to inspect.</param>
    /// <param name="matches">The collected matches.</param>
    internal static void AddDescendants<T>(Element element, ICollection<T> matches)
        where T : Element
    {
        if (element is T match)
        {
            matches.Add(match);
        }

        if (element is ContentView { Content: Element content })
        {
            AddDescendants(content, matches);
        }

        if (element is not Layout layout)
        {
            return;
        }

        foreach (var child in layout.Children)
        {
            if (child is not Element childElement)
            {
                continue;
            }

            AddDescendants(childElement, matches);
        }
    }

    /// <summary>Finds a button by text.</summary>
    /// <param name="buttons">The buttons to inspect.</param>
    /// <param name="text">The requested text.</param>
    /// <returns>The matching button.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <c>buttons.Find(button =&gt; button.Text == text)</c> is <see langword="null"/>.</exception>
    internal static Button FindButton(List<Button> buttons, string text) =>
        buttons.Find(button => button.Text == text) ?? throw new InvalidOperationException("Expected a matching button.");

    /// <summary>Gets button text values.</summary>
    /// <param name="buttons">The buttons to inspect.</param>
    /// <returns>The button text values.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <c>buttons[index].Text</c> is <see langword="null"/>.</exception>
    internal static string[] GetButtonTexts(List<Button> buttons)
    {
        var texts = new string[buttons.Count];
        for (var index = 0; index < buttons.Count; index++)
        {
            texts[index] = buttons[index].Text ?? throw new InvalidOperationException("Expected button text.");
        }

        return texts;
    }

    /// <summary>Gets label text values.</summary>
    /// <param name="labels">The labels to inspect.</param>
    /// <returns>The label text values.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <c>labels[index].Text</c> is <see langword="null"/>.</exception>
    internal static string[] GetLabelTexts(List<Label> labels)
    {
        var texts = new string[labels.Count];
        for (var index = 0; index < labels.Count; index++)
        {
            texts[index] = labels[index].Text ?? throw new InvalidOperationException("Expected label text.");
        }

        return texts;
    }

    /// <summary>Checks that all buttons use the expected command.</summary>
    /// <param name="buttons">The buttons to inspect.</param>
    /// <param name="command">The expected command.</param>
    /// <returns>Whether every button uses the command.</returns>
    internal static bool AllButtonsUseCommand(List<Button> buttons, ICommand command)
    {
        if (buttons.Count == 0)
        {
            return false;
        }

        for (var index = 0; index < buttons.Count; index++)
        {
            if (!ReferenceEquals(buttons[index].Command, command))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Gets a single item from a list.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="items">The items to inspect.</param>
    /// <returns>The only item.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <c>items.Count != ExpectedSingleCount</c>.</exception>
    internal static T GetSingle<T>(IReadOnlyList<T> items)
    {
        if (items.Count != ExpectedSingleCount)
        {
            throw new InvalidOperationException("Expected a single matching item.");
        }

        return items[0];
    }

    /// <summary>Captures the last command parameter.</summary>
    internal sealed class CaptureCommand : ICommand
    {
        /// <inheritdoc/>
        public event EventHandler? CanExecuteChanged;

        /// <summary>Gets or sets a value indicating whether the command can execute.</summary>
        public bool CanExecuteResult { get; set; } = true;

        /// <summary>Gets the last command parameter.</summary>
        public object? LastParameter { get; private set; }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => CanExecuteResult;

        /// <inheritdoc/>
        public void Execute(object? parameter)
        {
            LastParameter = parameter;
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>Raises command availability changes for tests.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
    }
}
