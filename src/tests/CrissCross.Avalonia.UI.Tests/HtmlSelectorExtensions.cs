// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>
/// Finds elements by the selectors the tests name them with: element names, <c>[attribute]</c> and <c>[attribute='value']</c>,
/// <c>:not()</c>, <c>:last-child</c>, the descendant and child combinators, and lists of those.
/// </summary>
internal static class HtmlSelectorExtensions
{
    /// <summary>The distance from the end of a chain to a child combinator.</summary>
    private const int Combinator = 2;

    /// <summary>The condition that an element is the last.</summary>
    private const string LastChild = ":last-child";

    /// <summary>The start of a condition that must not be met.</summary>
    private const string Not = ":not(";

    /// <summary>Finds elements below a node.</summary>
    /// <param name="node">The node.</param>
    extension(HtmlNode node)
    {
        /// <summary>Gets the first element below the node that a selector selects.</summary>
        /// <param name="selector">The selector.</param>
        /// <returns>The element, or <see langword="null"/>.</returns>
        internal HtmlNode? QuerySelector(string selector)
        {
            var found = node.QuerySelectorAll(selector);
            return found.Count == 0 ? null : found[0];
        }

        /// <summary>Gets every element below the node that a selector selects, in document order.</summary>
        /// <param name="selector">The selector.</param>
        /// <returns>The elements.</returns>
        internal List<HtmlNode> QuerySelectorAll(string selector)
        {
            var choices = Split(selector.Replace(">", " > ", StringComparison.Ordinal), ',');
            var found = new List<HtmlNode>();
            foreach (var element in node.FindAllElements())
            {
                if (SelectsAny(element, choices))
                {
                    found.Add(element);
                }
            }

            return found;
        }
    }

    /// <summary>Determines whether any of some selectors selects an element.</summary>
    /// <param name="element">The element.</param>
    /// <param name="choices">The selectors.</param>
    /// <returns><see langword="true"/> when one does.</returns>
    private static bool SelectsAny(HtmlNode element, List<string> choices)
    {
        foreach (var choice in choices)
        {
            if (Selects(element, Split(choice, ' ')))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Splits a selector at a character that is outside brackets and parentheses.</summary>
    /// <param name="selector">The selector.</param>
    /// <param name="separator">The character.</param>
    /// <returns>The parts that are not empty.</returns>
    private static List<string> Split(string selector, char separator)
    {
        var parts = new List<string>();
        var depth = 0;
        var start = 0;
        for (var index = 0; index <= selector.Length; index++)
        {
            if (index == selector.Length || (selector[index] == separator && depth == 0))
            {
                AddPart(parts, selector[start..index].Trim());
                start = index + 1;
                continue;
            }

            depth += selector[index] switch { '(' or '[' => 1, ')' or ']' => -1, _ => 0 };
        }

        return parts;
    }

    /// <summary>Keeps a part that is not empty.</summary>
    /// <param name="parts">The parts.</param>
    /// <param name="part">The part.</param>
    private static void AddPart(List<string> parts, string part)
    {
        if (part.Length == 0)
        {
            return;
        }

        parts.Add(part);
    }

    /// <summary>Determines whether a chain of compound selectors selects an element.</summary>
    /// <param name="element">The element.</param>
    /// <param name="chain">The compound selectors, with <c>&gt;</c> between those that are parent and child.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    private static bool Selects(HtmlNode element, List<string> chain)
    {
        if (!Matches(element, chain[^1]))
        {
            return false;
        }

        if (chain.Count == 1)
        {
            return true;
        }

        if (chain[^Combinator] == ">")
        {
            return element.ParentElement is { } parent && Selects(parent, chain[..^Combinator]);
        }

        for (var ancestor = element.ParentElement; ancestor is not null; ancestor = ancestor.ParentElement)
        {
            if (Selects(ancestor, chain[..^1]))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Determines whether one compound selector selects an element.</summary>
    /// <param name="element">The element.</param>
    /// <param name="compound">The selector.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    private static bool Matches(HtmlNode element, string compound)
    {
        var end = compound.AsSpan().IndexOfAny('[', ':');
        var name = end < 0 ? compound : compound[..end];
        if (name is not ("" or "*") && element.LocalName != name)
        {
            return false;
        }

        var rest = end < 0 ? string.Empty : compound[end..];
        while (rest.Length > 0)
        {
            if (!TryMatchFirst(element, ref rest))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Tests the first condition of the rest of a selector.</summary>
    /// <param name="element">The element.</param>
    /// <param name="rest">The conditions, which the first is taken from.</param>
    /// <returns><see langword="true"/> when the element meets it.</returns>
    private static bool TryMatchFirst(HtmlNode element, ref string rest)
    {
        if (rest.StartsWith(LastChild, StringComparison.Ordinal))
        {
            rest = rest[LastChild.Length..];
            return element.NextElementSibling is null;
        }

        if (rest.StartsWith(Not, StringComparison.Ordinal))
        {
            var end = rest.LastIndexOf(')');
            var excluded = rest[Not.Length..end];
            rest = rest[(end + 1)..];
            return !Selects(element, Split(excluded, ' '));
        }

        var close = rest.IndexOf(']', StringComparison.Ordinal);
        var test = rest[1..close];
        rest = rest[(close + 1)..];
        return HasTestedAttribute(element, test);
    }

    /// <summary>Tests the inside of an attribute condition.</summary>
    /// <param name="element">The element.</param>
    /// <param name="test">A name, or a name, an equals sign and a value.</param>
    /// <returns><see langword="true"/> when the element meets it.</returns>
    private static bool HasTestedAttribute(HtmlNode element, string test)
    {
        var equals = test.IndexOf('=', StringComparison.Ordinal);
        return equals < 0 ? element.HasAttribute(test) : element.GetAttribute(test[..equals]) == test[(equals + 1)..].Trim('\'', '"');
    }
}
