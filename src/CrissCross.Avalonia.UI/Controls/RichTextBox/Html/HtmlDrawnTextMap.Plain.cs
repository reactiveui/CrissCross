// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Buffers;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// Reads the positions of plain markup in one pass. Plain markup is properly nested, uses only elements which a parser
/// leaves where they are written, and draws its characters in the order of the source.
/// </summary>
internal static partial class HtmlDrawnTextMap
{
    /// <summary>Finds where each drawn character of plain markup was written, without parsing it a second time.</summary>
    /// <param name="source">The markup.</param>
    /// <param name="drawn">The text the parsed document draws.</param>
    /// <returns>The range of each character, or <see langword="null"/> when the markup is not plain.</returns>
    internal static List<SourceRange>? TryReadPlain(string source, string drawn)
    {
        var reader = new PlainReader(source, drawn);
        return reader.TryRead() ? reader.Ranges : null;
    }

    /// <summary>One pass over plain markup.</summary>
    /// <param name="source">The markup.</param>
    /// <param name="drawn">The text the parsed document draws.</param>
    private sealed class PlainReader(string source, string drawn)
    {
        /// <summary>The characters which end a tag or an attribute name.</summary>
        private static readonly SearchValues<char> NameEnds = SearchValues.Create(" \t\n/>=\"'<");

        /// <summary>The characters which make text other than plain.</summary>
        private static readonly SearchValues<char> Special = SearchValues.Create("\r\f\0");

        /// <summary>What each element of a plain document is, by name.</summary>
        private static readonly Dictionary<string, Kind>.AlternateLookup<ReadOnlySpan<char>> Kinds = new Dictionary<string, Kind>(StringComparer.OrdinalIgnoreCase)
        {
            ["span"] = Kind.Inline,
            ["b"] = Kind.Inline,
            ["i"] = Kind.Inline,
            ["u"] = Kind.Inline,
            ["s"] = Kind.Inline,
            ["em"] = Kind.Inline,
            ["strong"] = Kind.Inline,
            ["font"] = Kind.Inline,
            ["sub"] = Kind.Inline,
            ["sup"] = Kind.Inline,
            ["del"] = Kind.Inline,
            ["code"] = Kind.Inline,
            ["a"] = Kind.Link,
            ["p"] = Kind.Paragraph,
            ["h1"] = Kind.Paragraph,
            ["h2"] = Kind.Paragraph,
            ["h3"] = Kind.Paragraph,
            ["h4"] = Kind.Paragraph,
            ["h5"] = Kind.Paragraph,
            ["h6"] = Kind.Paragraph,
            ["div"] = Kind.Division,
            ["ul"] = Kind.List,
            ["ol"] = Kind.List,
            ["li"] = Kind.Item,
            ["table"] = Kind.Table,
            ["thead"] = Kind.Section,
            ["tbody"] = Kind.Section,
            ["tfoot"] = Kind.Section,
            ["tr"] = Kind.Row,
            ["td"] = Kind.Cell,
            ["th"] = Kind.Cell,
            ["br"] = Kind.Break,
            ["img"] = Kind.Picture,
        }.GetAlternateLookup<ReadOnlySpan<char>>();

        /// <summary>The open elements.</summary>
        private readonly List<Element> _open = [];

        /// <summary>The values that change while the object is in use.</summary>
        private PlainReaderState _state;

        /// <summary>What an element is, as far as its place and what it draws are concerned.</summary>
        private enum Kind
        {
            /// <summary>Anything else, which is not plain.</summary>
            Other = 0,

            /// <summary>Any element which only changes how its text looks.</summary>
            Inline = 1,

            /// <summary>A link, which cannot hold another.</summary>
            Link = 2,

            /// <summary>A paragraph or heading, which cannot hold a block.</summary>
            Paragraph = 3,

            /// <summary>A block which may hold blocks.</summary>
            Division = 4,

            /// <summary>A list.</summary>
            List = 5,

            /// <summary>An item of a list.</summary>
            Item = 6,

            /// <summary>A table.</summary>
            Table = 7,

            /// <summary>A head, body or foot of a table.</summary>
            Section = 8,

            /// <summary>A row.</summary>
            Row = 9,

            /// <summary>A cell.</summary>
            Cell = 10,

            /// <summary>A line break.</summary>
            Break = 11,

            /// <summary>A picture.</summary>
            Picture = 12,
        }

        /// <summary>Gets the range of each drawn character.</summary>
        internal List<SourceRange> Ranges { get; } = [with(drawn.Length + TypingRoom)];

        /// <summary>Reads the markup.</summary>
        /// <returns><see langword="true"/> when it is plain and draws the expected text.</returns>
        internal bool TryRead()
        {
            if (source.AsSpan().ContainsAny(Special) || source.StartsWith('\uFEFF'))
            {
                return false;
            }

            while (_state.Index < source.Length)
            {
                var isRead = source[_state.Index] switch
                {
                    '<' => TryReadTag(),
                    '&' => TryReadReference(),
                    _ => TryReadCharacter(),
                };
                if (!isRead)
                {
                    return false;
                }
            }

            return _open.Count == 0 && Ranges.Count == drawn.Length;
        }

        /// <summary>Tells whether text directly inside an element is drawn where it is written.</summary>
        /// <param name="kind">The element.</param>
        /// <returns><see langword="true"/> outside the structure of lists and tables.</returns>
        private static bool HoldsText(Kind kind) => kind is not (Kind.List or Kind.Table or Kind.Section or Kind.Row);

        /// <summary>Draws one character and checks it is the expected one.</summary>
        /// <param name="character">The character.</param>
        /// <param name="range">Where it was written.</param>
        /// <returns><see langword="true"/> when it is expected.</returns>
        private bool TryDraw(char character, SourceRange range)
        {
            if (Ranges.Count >= drawn.Length || drawn[Ranges.Count] != character)
            {
                return false;
            }

            Ranges.Add(range);
            return true;
        }

        /// <summary>Draws a line ending.</summary>
        /// <param name="range">The tag which ends the line.</param>
        /// <returns><see langword="true"/> when it is expected.</returns>
        private bool TryDrawLine(SourceRange range)
        {
            foreach (var character in Environment.NewLine)
            {
                if (!TryDraw(character, range))
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>Tells whether text is allowed at the current place.</summary>
        /// <returns><see langword="true"/> when it is.</returns>
        private bool IsAtText() => _open.Count == 0 || HoldsText(_open[^1].Kind);

        /// <summary>Reads one character of text.</summary>
        /// <returns><see langword="true"/> when it is plain.</returns>
        private bool TryReadCharacter()
        {
            var start = _state.Index;
            _state = _state with { Index = _state.Index + 1 };
            return IsAtText() && TryDraw(source[start], new(start, _state.Index));
        }

        /// <summary>Reads one of the common character references.</summary>
        /// <returns><see langword="true"/> when it is one of them.</returns>
        private bool TryReadReference()
        {
            var rest = source.AsSpan(_state.Index);
            var (length, character) = rest switch
            {
                ['&', 'a', 'm', 'p', ';', ..] => new PlainReference("&amp;".Length, '&'),
                ['&', 'l', 't', ';', ..] => new PlainReference("&lt;".Length, '<'),
                ['&', 'g', 't', ';', ..] => new PlainReference("&gt;".Length, '>'),
                ['&', 'q', 'u', 'o', 't', ';', ..] => new PlainReference("&quot;".Length, '"'),
                ['&', 'n', 'b', 's', 'p', ';', ..] => new PlainReference("&nbsp;".Length, '\u00A0'),
                _ => new PlainReference(0, '\0'),
            };
            var start = _state.Index;
            _state = _state with { Index = _state.Index + length };
            return length > 0 && IsAtText() && TryDraw(character, new(start, _state.Index));
        }

        /// <summary>Reads a start or end tag.</summary>
        /// <returns><see langword="true"/> when it is plain.</returns>
        private bool TryReadTag()
        {
            var start = _state.Index;
            _state = _state with { Index = _state.Index + 1 };
            var isEnd = _state.Index < source.Length && source[_state.Index] == '/';
            _state = _state with { Index = _state.Index + (isEnd ? 1 : 0) };
            var name = ReadName();
            return Kinds.TryGetValue(name, out var kind) && (isEnd ? TryClose(name, start) : TryOpen(kind, name, start));
        }

        /// <summary>Reads a tag or attribute name.</summary>
        /// <returns>The name, which is empty when there is none.</returns>
        private ReadOnlySpan<char> ReadName()
        {
            var rest = source.AsSpan(_state.Index);
            var length = rest.IndexOfAny(NameEnds);
            length = length < 0 ? rest.Length : length;
            _state = _state with { Index = _state.Index + length };
            return rest[..length];
        }

        /// <summary>Steps over spaces and line feeds.</summary>
        /// <returns><see langword="true"/> when there was at least one.</returns>
        private bool SkipSpace()
        {
            var start = _state.Index;
            var index = start;
            while (index < source.Length && source[index] is ' ' or '\t' or '\n')
            {
                index++;
            }

            _state = _state with { Index = index };
            return index > start;
        }

        /// <summary>Steps over one character if it is next.</summary>
        /// <param name="character">The character.</param>
        /// <returns><see langword="true"/> when it was next.</returns>
        private bool TryTake(char character)
        {
            if (_state.Index >= source.Length || source[_state.Index] != character)
            {
                return false;
            }

            _state = _state with { Index = _state.Index + 1 };
            return true;
        }

        /// <summary>Reads the attributes of a start tag and its closing bracket.</summary>
        /// <param name="address">The first source attribute, which is empty when there is none.</param>
        /// <param name="count">The number of attributes.</param>
        /// <returns><see langword="true"/> when the tag is well formed.</returns>
        private bool TryReadAttributes(out ReadOnlySpan<char> address, out int count)
        {
            address = default;
            count = 0;
            var hasAddress = false;
            var isSpaced = SkipSpace();
            while (!TryTake('>'))
            {
                if (TryTake('/'))
                {
                    return TryTake('>');
                }

                var name = ReadName();
                if (!isSpaced || name.IsEmpty || !TryReadValue(out var value))
                {
                    return false;
                }

                count++;

                // The first of two attributes with one name counts.
                var isAddress = !hasAddress && name.Equals("src", StringComparison.OrdinalIgnoreCase);
                address = isAddress ? value : address;
                hasAddress |= isAddress;
                isSpaced = SkipSpace();
            }

            return true;
        }

        /// <summary>Reads the quoted value of an attribute, if it has one.</summary>
        /// <param name="value">The value.</param>
        /// <returns><see langword="true"/> when there is no value or it is quoted.</returns>
        private bool TryReadValue(out ReadOnlySpan<char> value)
        {
            value = default;
            if (!TryTake('='))
            {
                return true;
            }

            if (_state.Index >= source.Length || source[_state.Index] is not ('"' or '\''))
            {
                return false;
            }

            var quote = source[_state.Index];
            _state = _state with { Index = _state.Index + 1 };
            var length = source.AsSpan(_state.Index).IndexOf(quote);
            if (length < 0)
            {
                return false;
            }

            value = source.AsSpan(_state.Index, length);
            _state = _state with { Index = _state.Index + (length + 1) };
            return true;
        }

        /// <summary>Tells whether a parser leaves an element where it is written.</summary>
        /// <param name="kind">The element.</param>
        /// <returns><see langword="true"/> when it does.</returns>
        private bool MayOpen(Kind kind)
        {
            var parent = _open.Count == 0 ? Kind.Division : _open[^1].Kind;
            return kind switch
            {
                Kind.Item => parent == Kind.List,
                Kind.Section => parent == Kind.Table,
                Kind.Row => parent is Kind.Table or Kind.Section,
                Kind.Cell => parent == Kind.Row,
                _ => HoldsText(parent) && MayHold(kind),
            };
        }

        /// <summary>Tells whether the open elements leave an element of a kind where it is written.</summary>
        /// <param name="kind">The element.</param>
        /// <returns><see langword="true"/> when they do.</returns>
        private bool MayHold(Kind kind) => kind switch
        {
            Kind.Paragraph or Kind.Division or Kind.List or Kind.Table => !IsInside(Kind.Paragraph),
            Kind.Link => !IsInside(Kind.Link),
            _ => true,
        };

        /// <summary>Tells whether any open element is of a kind.</summary>
        /// <param name="kind">The kind.</param>
        /// <returns><see langword="true"/> when one is.</returns>
        private bool IsInside(Kind kind)
        {
            foreach (var element in _open)
            {
                if (element.Kind == kind)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>Opens an element, and draws what its start tag draws.</summary>
        /// <param name="kind">The element.</param>
        /// <param name="name">Its name.</param>
        /// <param name="start">Where its tag starts.</param>
        /// <returns><see langword="true"/> when it is plain.</returns>
        private bool TryOpen(Kind kind, ReadOnlySpan<char> name, int start)
        {
            var nameStart = start + 1;
            if (!MayOpen(kind) || !TryReadAttributes(out var address, out var count))
            {
                return false;
            }

            return kind switch
            {
                // A style can make a break start a page instead.
                Kind.Break => count == 0 && TryDrawLine(new(start, _state.Index)),
                Kind.Picture => !address.IsWhiteSpace() && !address.Contains('&') && TryDraw(Picture, new(start, _state.Index)),
                _ => TryEnter(new(kind, nameStart, name.Length)),
            };
        }

        /// <summary>Enters an element which holds others, drawing the tab in front of a cell.</summary>
        /// <param name="element">The element whose start tag was just read.</param>
        /// <returns><see langword="true"/> when it is plain.</returns>
        private bool TryEnter(in Element element)
        {
            // A self-closing tag does not close any other element.
            if (source[_state.Index - "/>".Length] == '/')
            {
                return false;
            }

            _state = _state with { CellEnd = element.Kind == Kind.Row ? default : _state.CellEnd };
            var isDrawn = element.Kind != Kind.Cell || _state.CellEnd == default || TryDraw('\t', _state.CellEnd);
            _open.Add(element);
            return isDrawn;
        }

        /// <summary>Closes the current element, and draws what its end tag draws.</summary>
        /// <param name="name">The name in the end tag.</param>
        /// <param name="start">Where the tag starts.</param>
        /// <returns><see langword="true"/> when it closes the current element.</returns>
        private bool TryClose(ReadOnlySpan<char> name, int start)
        {
            _ = SkipSpace();
            if (!TryTake('>') || _open.Count == 0)
            {
                return false;
            }

            var element = _open[^1];
            if (!name.Equals(source.AsSpan(element.NameStart, element.NameLength), StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            _open.RemoveAt(_open.Count - 1);
            if (element.Kind == Kind.Cell)
            {
                _state = _state with { CellEnd = new(start, _state.Index) };
                return true;
            }

            return element.Kind is not (Kind.Paragraph or Kind.Division or Kind.Item or Kind.Row) || TryDrawLine(new(start, _state.Index));
        }

        /// <summary>An open element.</summary>
        /// <param name="Kind">What it is.</param>
        /// <param name="NameStart">Where its name starts.</param>
        /// <param name="NameLength">The length of its name.</param>
        private readonly record struct Element(Kind Kind, int NameStart, int NameLength);

        /// <summary>The values that change while the object is in use.</summary>
        private readonly record struct PlainReaderState
        {
            /// <summary>Gets the place in the source.</summary>
            public int Index { get; init; }

            /// <summary>Gets the range of the end tag of the last cell.</summary>
            public SourceRange CellEnd { get; init; }
        }
    }
}
