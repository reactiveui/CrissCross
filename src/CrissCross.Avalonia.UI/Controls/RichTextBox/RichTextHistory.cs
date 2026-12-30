// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// The undo and redo states of an editor, within <see cref="ControlResourceLimits.MaximumUndoSteps"/> and
/// <see cref="ControlResourceLimits.MaximumUndoBytes"/>. The DOCX package that a document carries is large and rarely changes, so
/// the states share one copy of it.
/// </summary>
internal sealed class RichTextHistory
{
    /// <summary>The start of the element that carries a DOCX package.</summary>
    private const string PackageStart = "<template data-docx-package=\"";

    /// <summary>The end of that element.</summary>
    private const string PackageEnd = "</template>";

    /// <summary>The states that undo can restore, oldest first.</summary>
    private readonly LinkedList<Entry> _undo = new();

    /// <summary>The states that redo can restore, the next one last.</summary>
    private readonly LinkedList<Entry> _redo = new();

    /// <summary>The package of the state saved last.</summary>
    private string _package = string.Empty;

    /// <summary>Gets the number of states that undo can restore.</summary>
    internal int UndoCount => _undo.Count;

    /// <summary>Gets the number of states that redo can restore.</summary>
    internal int RedoCount => _redo.Count;

    /// <summary>Gets the memory that the saved states hold, counting a shared package once.</summary>
    internal long Bytes
    {
        get
        {
            var packages = new HashSet<string>(ReferenceEqualityComparer.Instance);
            return Measure(_undo, packages) + Measure(_redo, packages);
        }
    }

    /// <summary>Saves the state before a change, and forgets the states that could be redone.</summary>
    /// <param name="before">The state before the change.</param>
    /// <param name="limits">The limits.</param>
    internal void Record(State before, ControlResourceLimits limits)
    {
        _redo.Clear();
        Push(_undo, before, limits);
    }

    /// <summary>Gets the state that undo restores next. There must be one.</summary>
    /// <returns>The state.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal State PeekUndo() => _undo.Last!.Value.ToState();

    /// <summary>Gets the state that redo restores next. There must be one.</summary>
    /// <returns>The state.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal State PeekRedo() => _redo.Last!.Value.ToState();

    /// <summary>Moves past an undo that has been restored.</summary>
    /// <param name="current">The state before the undo, which redo restores.</param>
    /// <param name="limits">The limits.</param>
    internal void CompleteUndo(State current, ControlResourceLimits limits)
    {
        _undo.RemoveLast();
        Push(_redo, current, limits);
    }

    /// <summary>Moves past a redo that has been restored.</summary>
    /// <param name="current">The state before the redo, which undo restores.</param>
    /// <param name="limits">The limits.</param>
    internal void CompleteRedo(State current, ControlResourceLimits limits)
    {
        _redo.RemoveLast();
        Push(_undo, current, limits);
    }

    /// <summary>Forgets every state.</summary>
    internal void Clear()
    {
        _undo.Clear();
        _redo.Clear();
        _package = string.Empty;
    }

    /// <summary>Adds up the memory of some states.</summary>
    /// <param name="entries">The states.</param>
    /// <param name="packages">The packages already counted.</param>
    /// <returns>The number of bytes.</returns>
    private static long Measure(LinkedList<Entry> entries, HashSet<string> packages)
    {
        long characters = 0;
        foreach (var entry in entries)
        {
            characters += entry.Html.Length;
            if (packages.Add(entry.Package))
            {
                characters += entry.Package.Length;
            }
        }

        return characters * sizeof(char);
    }

    /// <summary>Saves a state and drops the oldest ones that are over the limits.</summary>
    /// <param name="entries">The list to add to.</param>
    /// <param name="state">The state.</param>
    /// <param name="limits">The limits.</param>
    private void Push(LinkedList<Entry> entries, State state, ControlResourceLimits limits)
    {
        _ = entries.AddLast(Split(state));
        while (entries.Count > limits.MaximumUndoSteps)
        {
            entries.RemoveFirst();
        }

        // The oldest undo states go first, then the states furthest from being redone.
        while (Bytes > limits.MaximumUndoBytes)
        {
            (_undo.Count > 0 ? _undo : _redo).RemoveFirst();
        }
    }

    /// <summary>Separates the package from the rest of a document.</summary>
    /// <param name="state">The state.</param>
    /// <returns>The saved form.</returns>
    private Entry Split(State state)
    {
        var start = state.Html.IndexOf(PackageStart, StringComparison.Ordinal);
        var end = start < 0 ? -1 : state.Html.IndexOf(PackageEnd, start, StringComparison.Ordinal);
        if (end < 0)
        {
            return new(state.Html, string.Empty, 0, state.SelectionStart, state.SelectionEnd, state.CaretIndex);
        }

        var length = end + PackageEnd.Length - start;
        if (!state.Html.AsSpan(start, length).SequenceEqual(_package))
        {
            _package = state.Html.Substring(start, length);
        }

        return new(state.Html.Remove(start, length), _package, start, state.SelectionStart, state.SelectionEnd, state.CaretIndex);
    }

    /// <summary>A saved editor state.</summary>
    /// <param name="Html">The document source.</param>
    /// <param name="SelectionStart">The selection start position.</param>
    /// <param name="SelectionEnd">The selection end position.</param>
    /// <param name="CaretIndex">The caret position.</param>
    internal readonly record struct State(string Html, int SelectionStart, int SelectionEnd, int CaretIndex);

    /// <summary>A state as it is kept.</summary>
    /// <param name="Html">The document source without its package.</param>
    /// <param name="Package">The package element, or an empty string.</param>
    /// <param name="PackageOffset">Where the package element was.</param>
    /// <param name="SelectionStart">The selection start position.</param>
    /// <param name="SelectionEnd">The selection end position.</param>
    /// <param name="CaretIndex">The caret position.</param>
    private readonly record struct Entry(string Html, string Package, int PackageOffset, int SelectionStart, int SelectionEnd, int CaretIndex)
    {
        /// <summary>Puts the package back.</summary>
        /// <returns>The state.</returns>
        internal State ToState() => new(Package.Length == 0 ? Html : Html.Insert(PackageOffset, Package), SelectionStart, SelectionEnd, CaretIndex);
    }
}
