// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Text;

#if CRISSCROSS_AVALONIA && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls.BBCode;
#elif CRISSCROSS_AVALONIA
namespace CrissCross.Avalonia.UI.Controls.BBCode;
#elif CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls.BBCode;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls.BBCode;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls.BBCode;
#else
namespace CrissCross.WPF.UI.Controls.BBCode;
#endif

/// <summary>One text or tag node in a parsed BBCode document.</summary>
internal sealed record BbCodeNode
{
    /// <summary>The children of every text node, which takes none.</summary>
    private static readonly BbCodeNode[] NoChildren = [];

    /// <summary>The named attributes, made on first use because most nodes have none.</summary>
    private Dictionary<string, string>? _attributes;

    /// <summary>Initializes a new instance of the <see cref="BbCodeNode"/> class as a text node.</summary>
    /// <param name="text">The text content.</param>
    internal BbCodeNode(string text)
    {
        Text = text;
        Name = string.Empty;
        RawOpeningTag = string.Empty;
        Children = NoChildren;
    }

    /// <summary>Initializes a new instance of the <see cref="BbCodeNode"/> class as a tag node.</summary>
    /// <param name="name">The normalized tag name.</param>
    /// <param name="value">The shorthand attribute value.</param>
    /// <param name="attributes">The named attributes, or <see langword="null"/> for none.</param>
    /// <param name="rawOpeningTag">The opening tag as written.</param>
    internal BbCodeNode(string name, string? value, IDictionary<string, string>? attributes, string rawOpeningTag)
    {
        Name = name;
        Value = value;
        RawOpeningTag = rawOpeningTag;
        _attributes = attributes is { Count: > 0 } ? new(attributes, StringComparer.OrdinalIgnoreCase) : null;
        Children = [];
    }

    /// <summary>Gets the normalized tag name, or an empty string for text.</summary>
    internal string Name { get; }

    /// <summary>Gets the text content.</summary>
    internal string? Text { get; }

    /// <summary>Gets the shorthand attribute value.</summary>
    internal string? Value { get; }

    /// <summary>Gets the named attributes.</summary>
    internal IDictionary<string, string> Attributes => _attributes ??= [with(StringComparer.OrdinalIgnoreCase)];

    /// <summary>Gets the child nodes. A text node has none and takes none.</summary>
    internal IList<BbCodeNode> Children { get; }

    /// <summary>Gets the opening tag as written.</summary>
    internal string RawOpeningTag { get; }

    /// <summary>Gets a value indicating whether this is a text node.</summary>
    internal bool IsText => Name.Length == 0;

    /// <summary>A node is only equal to itself, however many of its parts have been made.</summary>
    /// <param name="other">The other node.</param>
    /// <returns>Whether both are the same node.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool Equals(BbCodeNode? other) => ReferenceEquals(this, other);

    /// <inheritdoc/>
    public override int GetHashCode() => RuntimeHelpers.GetHashCode(this);

    /// <summary>Returns all descendant text without formatting.</summary>
    /// <returns>The concatenated text.</returns>
    internal string GetText()
    {
        if (IsText)
        {
            // A node without a name is made from its text.
            return Text ?? string.Empty;
        }

        if (Children.Count == 0)
        {
            return string.Empty;
        }

        // A tag around one piece of text reuses that string instead of copying it.
        if (Children.Count == 1 && Children[0] is { IsText: true } only)
        {
            return only.Text!;
        }

        StringBuilder text = new();
        AppendText(text);
        return text.ToString();
    }

    /// <summary>Appends this node's text and that of everything inside it, without building it level by level.</summary>
    /// <param name="text">The builder to append to.</param>
    private void AppendText(StringBuilder text)
    {
        // The walk keeps its own stack, so no tree is too deep for it.
        Stack<BbCodeNode> pending = new();
        pending.Push(this);
        while (pending.Count > 0)
        {
            var node = pending.Pop();
            if (node.IsText)
            {
                _ = text.Append(node.Text);
                continue;
            }

            for (var i = node.Children.Count - 1; i >= 0; i--)
            {
                pending.Push(node.Children[i]);
            }
        }
    }
}
