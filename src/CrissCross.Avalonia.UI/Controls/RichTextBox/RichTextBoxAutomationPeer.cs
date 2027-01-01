// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Exposes the rich editor through Avalonia's supported value and semantic-element contracts.</summary>
[System.Diagnostics.DebuggerDisplay("RichTextBoxAutomationPeer: {IsReadOnly}")]
public sealed class RichTextBoxAutomationPeer : ControlAutomationPeer, IValueProvider
{
    /// <summary>The values that change while the object is in use.</summary>
    private RichTextBoxAutomationPeerState _state;

    /// <summary>Initializes a new instance of the <see cref="RichTextBoxAutomationPeer"/> class.</summary>
    /// <param name="owner">The associated editor.</param>
    public RichTextBoxAutomationPeer(RichTextBox owner)
        : base(owner)
    {
        ArgumentExceptionHelper.ThrowIfNull(owner);
        _state = _state with { Value = owner.Document.PlainText, IsReadOnly = owner.IsAutomationReadOnly };
        owner.Document.TextChanged += OnTextChanged;
        owner.SelectionChanged += OnSelectionChanged;
        owner.PropertyChanged += OnEditorPropertyChanged;
    }

    /// <summary>Occurs after the document selection or caret changes.</summary>
    public event EventHandler? TextSelectionChanged;

    /// <summary>Gets the effective read-only state, including display modes.</summary>
    public bool IsReadOnly => Editor.IsAutomationReadOnly;

    /// <summary>Gets rendered text rather than HTML source.</summary>
    public string Value => Editor.Document.PlainText;

    /// <summary>Gets the current whole-document range.</summary>
    public RichTextAutomationRange DocumentRange => new(Editor, 0, Editor.Document.Length);

    /// <summary>Gets the current selection, including a collapsed caret range.</summary>
    public RichTextAutomationRange SelectionRange => new(Editor, Editor.SelectionStart, Editor.SelectionEnd);

    /// <summary>Gets the associated document editor, which the peer's owner already holds.</summary>
    internal RichTextBox Editor => (RichTextBox)Owner;

    /// <summary>Replaces the entire document with literal text.</summary>
    /// <param name="value">The literal replacement text.</param>
    /// <exception cref="InvalidOperationException">Thrown when <c>IsReadOnly</c>.</exception>
    public void SetValue(string? value)
    {
        EnsureEnabled();
        if (IsReadOnly)
        {
            throw new InvalidOperationException("The rich text document is read-only.");
        }

        Editor.Select(0, Editor.Document.Length);
        Editor.ReplaceSelection(value ?? string.Empty);
    }

    /// <summary>Gets a validated document-position range.</summary>
    /// <param name="start">The first insertion position.</param>
    /// <param name="length">The number of positions.</param>
    /// <returns>A range associated with this document.</returns>
    public RichTextAutomationRange GetRange(int start, int length)
    {
        ArgumentOutOfRangeExceptionHelper.ThrowIfNegative(start);
        ArgumentOutOfRangeExceptionHelper.ThrowIfNegative(length);
        ArgumentOutOfRangeExceptionHelper.ThrowIfGreaterThan(start, Editor.Document.Length);
        ArgumentOutOfRangeExceptionHelper.ThrowIfGreaterThan(length, Editor.Document.Length - start);
        return new(Editor, start, start + length);
    }

    /// <summary>Gets the insertion range nearest a top-level point.</summary>
    /// <param name="point">The top-level device-independent point.</param>
    /// <returns>A collapsed insertion range.</returns>
    public RichTextAutomationRange RangeFromPoint(Point point)
    {
        var offset = Editor.GetAutomationDocumentPosition(point);
        return new(Editor, offset, offset);
    }

    /// <inheritdoc/>
    protected override AutomationControlType GetAutomationControlTypeCore() => AutomationControlType.Edit;

    /// <inheritdoc/>
    protected override string GetClassNameCore() => nameof(RichTextBox);

    /// <inheritdoc/>
    protected override string? GetPlaceholderTextCore() => Editor.Watermark;

    /// <inheritdoc/>
    protected override IReadOnlyList<AutomationPeer> GetChildrenCore()
    {
        var children = new List<AutomationPeer>(RichTextSemanticAutomationPeer.CreateChildren(Editor));
        children.AddRange(Editor.GetAutomationStories());
        return children;
    }

    /// <summary>Announces rendered content and semantic-tree changes.</summary>
    /// <param name="sender">The editor.</param>
    /// <param name="args">The text event.</param>
    private void OnTextChanged(object? sender, EventArgs args)
    {
        var value = Value;
        if (_state.Value != value)
        {
            RaisePropertyChangedEvent(ValuePatternIdentifiers.ValueProperty, _state.Value, value);
            _state = _state with { Value = value };
        }

        InvalidateChildren();
    }

    /// <summary>Announces a change to the effective editing mode.</summary>
    /// <param name="sender">The editor.</param>
    /// <param name="args">The property event.</param>
    private void OnEditorPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs args)
    {
        if (args.Property == RichTextBox.PageCountProperty || args.Property == RichTextBox.IsPageLayoutEnabledProperty)
        {
            InvalidateChildren();
        }

        var readOnly = IsReadOnly;
        if (_state.IsReadOnly == readOnly)
        {
            return;
        }

        RaisePropertyChangedEvent(ValuePatternIdentifiers.IsReadOnlyProperty, _state.IsReadOnly, readOnly);
        _state = _state with { IsReadOnly = readOnly };
    }

    /// <summary>Announces document selection changes to application accessibility integrations.</summary>
    /// <param name="sender">The editor.</param>
    /// <param name="args">The routed event.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void OnSelectionChanged(object? sender, global::Avalonia.Interactivity.RoutedEventArgs args) => TextSelectionChanged?.Invoke(this, EventArgs.Empty);

    /// <summary>The values that change while the object is in use.</summary>
    private readonly record struct RichTextBoxAutomationPeerState
    {
        /// <summary>Gets the last rendered value announced to accessibility clients.</summary>
        public string Value { get; init; }

        /// <summary>Gets the last effective read-only state.</summary>
        public bool IsReadOnly { get; init; }
    }
}
