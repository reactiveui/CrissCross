// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.Versioning;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the windows text range tests share.</summary>
[SupportedOSPlatform("windows")]
internal static class WindowsTextRangePropertyFixtures
{
    /// <summary>The most operations in one run.</summary>
    internal const int Operations = 12;

    /// <summary>The furthest one operation moves.</summary>
    internal const int Furthest = 6;

    /// <summary>The number of kinds of operation.</summary>
    internal const int Kinds = 6;

    /// <summary>The identifier of the text pattern.</summary>
    internal const int TextPatternId = 10_014;

    /// <summary>The numbers describing one rectangle.</summary>
    internal const int RectangleValues = 4;

    /// <summary>A boundary at each side of a unit, and the number past the last end of a range.</summary>
    internal const int Pair = 2;

    /// <summary>The operation that searches.</summary>
    internal const int Searching = 3;

    /// <summary>Gets the units with boundaries a model of one line of words can tell.</summary>
    internal static IReadOnlyList<WindowsTextUnit> Units => [WindowsTextUnit.Character, WindowsTextUnit.Word, WindowsTextUnit.Paragraph, WindowsTextUnit.Document];

    /// <summary>Runs operations on a range and the model, and compares them after each.</summary>
    /// <param name="text">The document text.</param>
    /// <param name="steps">The operations.</param>
    /// <returns><see langword="true"/> when they always agree.</returns>
    internal static bool Follows(string text, Drawn<int, bool, bool, int, int, string>[] steps)
    {
        var editor = new RichTextBox { Text = text };
        using var context = SilentAutomationCalls.Context(new() { Content = editor });
        var provider = (IWindowsTextProvider)context.Node(new RichTextBoxAutomationPeer(editor)).GetPatternProvider(TextPatternId)!;
        var range = provider.GetDocumentRange();
        var other = range.Clone();
        var model = new Model(text) { End = text.Length };
        foreach (var step in steps)
        {
            if (!Apply(step, range, other, model) || !Agrees(range, provider, model) || !Selects(range, provider, editor, model))
            {
                return false;
            }
        }

        return Refuses(range);
    }

    /// <summary>Runs one operation.</summary>
    /// <param name="step">The operation.</param>
    /// <param name="range">The range under test.</param>
    /// <param name="other">A second range, of the whole document.</param>
    /// <param name="model">The model.</param>
    /// <returns><see langword="true"/> when what it returned agrees.</returns>
    internal static bool Apply(
        Drawn<int, bool, bool, int, int, string> step,
        IWindowsTextRangeProvider range,
        IWindowsTextRangeProvider other,
        Model model)
    {
        var endpoint = Endpoint(step.Second);
        var target = Endpoint(step.Third);
        var unit = Units[step.Fourth];
        switch (step.First)
        {
            case 0:
                return range.MoveEndpointByUnit(endpoint, unit, step.Fifth) == model.MoveEndpoint(step.Second, unit, step.Fifth);
            case 1:
                return range.Move(unit, step.Fifth) == model.Move(unit, step.Fifth);
            case Pair:
                {
                    range.ExpandToEnclosingUnit(unit);
                    model.Expand(unit);
                    return true;
                }

            case Searching:
                {
                    range.MoveEndpointByRange(endpoint, other, target);
                    model.Set(step.Second, step.Third ? 0 : model.Text.Length);
                    return true;
                }

            case RectangleValues:
                return Finds(range, model, step.Sixth, step.Second, step.Third);
            default:
                return range.CompareEndpoints(endpoint, other, target) == (step.Second ? model.Start : model.End) - (step.Third ? 0 : model.Text.Length);
        }
    }

    /// <summary>Searches a range and the model for some text.</summary>
    /// <param name="range">The range under test.</param>
    /// <param name="model">The model.</param>
    /// <param name="needle">The text to find.</param>
    /// <param name="backward">Whether to take the last match.</param>
    /// <param name="ignoreCase">Whether case is ignored.</param>
    /// <returns><see langword="true"/> when both find the same.</returns>
    internal static bool Finds(IWindowsTextRangeProvider range, Model model, string needle, bool backward, bool ignoreCase)
    {
        var found = range.FindText(needle, backward, ignoreCase);
        var source = model.Text[model.Start..model.End];
        var comparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        var index = backward ? source.LastIndexOf(needle, comparison) : source.IndexOf(needle, comparison);
        return index < 0
            ? found is null
            : found is not null && string.Equals(found.GetText(-1), source.Substring(index, needle.Length), StringComparison.Ordinal);
    }

    /// <summary>Compares a range with the model.</summary>
    /// <param name="range">The range under test.</param>
    /// <param name="provider">The document.</param>
    /// <param name="model">The model.</param>
    /// <returns><see langword="true"/> when its text and ends agree.</returns>
    internal static bool Agrees(IWindowsTextRangeProvider range, IWindowsTextProvider provider, Model model)
    {
        var all = provider.GetDocumentRange();
        var length = model.End - model.Start;
        return string.Equals(range.GetText(-1), model.Text[model.Start..model.End], StringComparison.Ordinal)
            && range.GetText(1).Length == Math.Min(1, length)
            && range.CompareEndpoints(WindowsTextPatternRangeEndpoint.Start, all, WindowsTextPatternRangeEndpoint.Start) == model.Start
            && range.CompareEndpoints(WindowsTextPatternRangeEndpoint.End, all, WindowsTextPatternRangeEndpoint.Start) == model.End
            && range.Compare(range.Clone())
            && range.Compare(all) == (model.Start == 0 && model.End == model.Text.Length);
    }

    /// <summary>Selects a range and reads the selection back through the document.</summary>
    /// <param name="range">The range under test.</param>
    /// <param name="provider">The document.</param>
    /// <param name="editor">The editor.</param>
    /// <param name="model">The model.</param>
    /// <returns><see langword="true"/> when the editor selects what the model holds.</returns>
    internal static bool Selects(IWindowsTextRangeProvider range, IWindowsTextProvider provider, RichTextBox editor, Model model)
    {
        range.Select();
        var selection = provider.GetSelection();
        return editor.SelectionStart == model.Start
            && editor.SelectionEnd == model.End
            && selection.Length == 1
            && selection[0].Compare(range);
    }

    /// <summary>Checks a range cannot add a second selection, or be compared with one of another document.</summary>
    /// <param name="range">The range under test.</param>
    /// <returns><see langword="true"/> when each is refused.</returns>
    internal static bool Refuses(IWindowsTextRangeProvider range)
    {
        var editor = new RichTextBox();
        using var context = SilentAutomationCalls.Context(new() { Content = editor });
        var stranger = new WindowsTextRangeProvider(context.Node(new RichTextBoxAutomationPeer(editor)), 0, 0);
        return Refused(range.AddToSelection) is InvalidOperationException
            && Refused(range.RemoveFromSelection) is InvalidOperationException
            && Refused(() => _ = range.Compare(stranger)) is ArgumentException
            && Refused(() => _ = range.GetText(-Pair)) is ArgumentOutOfRangeException
            && Refused(() => range.MoveEndpointByRange((WindowsTextPatternRangeEndpoint)Pair, range, WindowsTextPatternRangeEndpoint.Start)) is ArgumentOutOfRangeException;
    }

    /// <summary>Runs an action UI Automation should refuse.</summary>
    /// <param name="action">The action.</param>
    /// <returns>Why it was refused.</returns>
    internal static Exception? Refused(Action action)
    {
        try
        {
            action();
            return null;
        }
        catch (WindowsAutomationException exception)
        {
            return exception.InnerException;
        }
        catch (InvalidOperationException exception)
        {
            return exception;
        }
    }

    /// <summary>Names an end of a range.</summary>
    /// <param name="isStart">Whether it is the start.</param>
    /// <returns>The end.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static WindowsTextPatternRangeEndpoint Endpoint(bool isStart) =>
        isStart ? WindowsTextPatternRangeEndpoint.Start : WindowsTextPatternRangeEndpoint.End;

    /// <summary>Two offsets in one line of words.</summary>
    /// <param name="text">The line.</param>
    [System.Diagnostics.DebuggerDisplay("Model: {Start}-{End}")]
    internal sealed class Model(string text)
    {
        /// <summary>Gets the text.</summary>
        internal string Text => text;

        /// <summary>Gets the start.</summary>
        internal int Start { get; private set; }

        /// <summary>Gets or sets the end.</summary>
        internal int End { get; set; }

        /// <summary>Puts one end at an offset, dragging the other when they would cross.</summary>
        /// <param name="isStart">Which end.</param>
        /// <param name="offset">The offset.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Set(bool isStart, int offset)
        {
            Start = isStart ? offset : Math.Min(Start, offset);
            End = isStart ? Math.Max(End, offset) : offset;
        }

        /// <summary>Moves one end by whole units.</summary>
        /// <param name="isStart">Which end.</param>
        /// <param name="unit">The unit.</param>
        /// <param name="count">How many.</param>
        /// <returns>How many it moved.</returns>
        internal int MoveEndpoint(bool isStart, WindowsTextUnit unit, int count)
        {
            var (offset, moved) = Walk(Boundaries(unit), isStart ? Start : End, count);
            Set(isStart, offset);
            return moved;
        }

        /// <summary>Moves the range by whole units.</summary>
        /// <param name="unit">The unit.</param>
        /// <param name="count">How many.</param>
        /// <returns>How many it moved.</returns>
        internal int Move(WindowsTextUnit unit, int count)
        {
            if (count == 0)
            {
                return 0;
            }

            var boundaries = Boundaries(unit);
            if (Start == End)
            {
                var (offset, moved) = Walk(boundaries, Start, count);
                Start = offset;
                End = offset;
                return moved;
            }

            var origin = Containing(boundaries, Start);
            var target = Math.Clamp(origin + count, 0, Math.Max(0, boundaries.Count - Pair));
            Take(boundaries, target);
            return target - origin;
        }

        /// <summary>Grows the range to the unit holding its start.</summary>
        /// <param name="unit">The unit.</param>
        internal void Expand(WindowsTextUnit unit)
        {
            var boundaries = Boundaries(unit);
            Take(boundaries, Containing(boundaries, Start));
        }

        /// <summary>Finds the unit holding an offset.</summary>
        /// <param name="boundaries">The boundaries.</param>
        /// <param name="offset">The offset.</param>
        /// <returns>The unit's number.</returns>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        private static int Containing(List<int> boundaries, int offset) =>
            Math.Clamp(boundaries.FindLastIndex(boundary => boundary <= offset), 0, Math.Max(0, boundaries.Count - Pair));

        /// <summary>Walks an offset over boundaries.</summary>
        /// <param name="boundaries">The boundaries.</param>
        /// <param name="offset">Where to start.</param>
        /// <param name="count">How many to pass.</param>
        /// <returns>The offset reached and how many were passed.</returns>
        private static Drawn<int, int> Walk(List<int> boundaries, int offset, int count)
        {
            if (count == 0)
            {
                return new(offset, 0);
            }

            var origin = count > 0 ? boundaries.FindLastIndex(boundary => boundary <= offset) : boundaries.FindIndex(boundary => boundary >= offset);
            var target = Math.Clamp(origin + count, 0, boundaries.Count - 1);
            return new(boundaries[target], target - origin);
        }

        /// <summary>Takes one unit as the range.</summary>
        /// <param name="boundaries">The boundaries.</param>
        /// <param name="index">The unit's number.</param>
        private void Take(List<int> boundaries, int index)
        {
            Start = boundaries[index];
            End = boundaries[Math.Min(index + 1, boundaries.Count - 1)];
        }

        /// <summary>Lists where a unit starts and the text ends.</summary>
        /// <param name="unit">The unit.</param>
        /// <returns>The offsets, in order.</returns>
        private List<int> Boundaries(WindowsTextUnit unit)
        {
            List<int> boundaries = [0];
            for (var index = 1; index < Text.Length; index++)
            {
                if (unit == WindowsTextUnit.Character || (unit == WindowsTextUnit.Word && Text[index - 1] == ' ' && Text[index] != ' '))
                {
                    boundaries.Add(index);
                }
            }

            if (Text.Length > 0)
            {
                boundaries.Add(Text.Length);
            }

            return boundaries;
        }
    }
}
