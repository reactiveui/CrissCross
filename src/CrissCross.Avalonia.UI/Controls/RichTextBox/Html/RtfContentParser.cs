// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Globalization;
using System.Net;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Reads scoped RTF groups into the editor's HTML representation.</summary>
/// <param name = "source">The source input.</param>
/// <param name = "limits">The limits of this operation.</param>
internal sealed class RtfContentParser(string source, ControlResourceLimits limits)
{
    /// <summary>Stores the HexByteLength conversion state.</summary>
    private const int HexByteLength = 2;

    /// <summary>The number of decimal digits.</summary>
    private const int DecimalDigits = 10;

    /// <summary>The number of hexadecimal digits.</summary>
    private const int HexadecimalDigits = 16;

    /// <summary>The value that stands for no hexadecimal digit.</summary>
    private const int NoDigit = -1;

    /// <summary>The message for a picture whose digits cannot be read.</summary>
    private const string InvalidPicture = "The RTF picture hexadecimal payload is invalid.";

    /// <summary>Stores the WindowsCodePage conversion state.</summary>
    private const int WindowsCodePage = 1252;

    /// <summary>Stores the AnsiExtensionStart conversion state.</summary>
    private const int AnsiExtensionStart = 128;

    /// <summary>Stores the AnsiExtensionEnd conversion state.</summary>
    private const int AnsiExtensionEnd = 160;

    /// <summary>Stores the HalfPointsPerPoint conversion state.</summary>
    private const double HalfPointsPerPoint = 2D;

    /// <summary>Stores the TwipsPerPixel conversion state.</summary>
    private const double TwipsPerPixel = 15D;

    /// <summary>Stores the HyperlinkInstruction conversion state.</summary>
    private const string HyperlinkInstruction = "HYPERLINK ";

    /// <summary>The characters of a line break in the source, which is not part of the text.</summary>
    private const string LineBreaks = "\r\n";

    /// <summary>Stores the MetadataDestinations conversion state.</summary>
    private static readonly HashSet<string> MetadataDestinations = ["fonttbl", "colortbl", "stylesheet", "info", "listtable", "listoverridetable", "generator", "nonshppict"];

    /// <summary>Stores the UnsupportedDestinations conversion state.</summary>
    private static readonly HashSet<string> UnsupportedDestinations = ["object", "shp", "footnote", "header", "footer", "headerl", "headerr", "footerl", "footerr", "annotation"];

    /// <summary>Stores the SpecialCharacters conversion state.</summary>
    private static readonly Dictionary<string, string> SpecialCharacters = new(StringComparer.Ordinal)
    {
        ["tab"] = "\t",
        ["~"] = "\u00a0",
        ["_"] = "\u2011",
        ["-"] = "\u00ad",
        ["emdash"] = "\u2014",
        ["endash"] = "\u2013",
        ["bullet"] = "\u2022",
        ["lquote"] = "\u2018",
        ["rquote"] = "\u2019",
        ["ldblquote"] = "\u201c",
        ["rdblquote"] = "\u201d",
    };

    /// <summary>Stores the fonts conversion state.</summary>
    private readonly Dictionary<int, string> _fonts = [];

    /// <summary>Stores the colors conversion state.</summary>
    private readonly List<string> _colors = [];

    /// <summary>Stores the output conversion state.</summary>
    private readonly StringBuilder _output = new();

    /// <summary>Stores the paragraph conversion state.</summary>
    private readonly StringBuilder _paragraph = new();

    /// <summary>The tokens of the groups that are still open.</summary>
    private readonly List<Token> _pending = [];

    /// <summary>The style of the start tag being made, which the next start tag uses again.</summary>
    private readonly StringBuilder _style = new();

    /// <summary>The start tag being made, which the next start tag uses again.</summary>
    private readonly StringBuilder _opening = new();

    /// <summary>The start tag of each character formatting that has been used. A document has few of them, and many runs of each.</summary>
    private readonly Dictionary<RtfCharacterFormatting, string> _openings = [];

    /// <summary>Buffers native table structures and cell definitions.</summary>
    private readonly RtfTableReader _tables = new();

    /// <summary>The values that change while the object is in use.</summary>
    private RtfContentParserState _state = new() { ParagraphDepth = 1, Alignment = "left", SurrogateFormatting = new() };

    /// <summary>What a token holds.</summary>
    private enum TokenKind
    {
        /// <summary>A control word or symbol.</summary>
        Word = 0,

        /// <summary>A control word with a number.</summary>
        NumberedWord = 1,

        /// <summary>A run of text.</summary>
        Text = 2,

        /// <summary>A payload, with a byte in each character.</summary>
        Binary = 3,

        /// <summary>A group.</summary>
        Group = 4,
    }

    /// <summary>Gets the current cell or document output buffer.</summary>
    private StringBuilder Output => _tables.Output(_output);

    /// <summary>Returns HTML after validating and decoding the complete RTF document.</summary>
    /// <returns>The conversion result.</returns>
    /// <exception cref="FormatException">Thrown when <c>!source.StartsWith("{\\rtf", StringComparison.Ordinal)</c>.</exception>
    internal string Read()
    {
        if (!source.StartsWith("{\\rtf", StringComparison.Ordinal))
        {
            throw new FormatException("The document is not an RTF document.");
        }

        var root = ReadGroup(0);
        if (!source.AsSpan(_state.Offset).IsWhiteSpace())
        {
            throw new FormatException("Unexpected content follows the RTF document.");
        }

        ReadTables(root);
        _tables.Colors.AddRange(_colors);
        Render(root, new RtfCharacterFormatting { Font = _state.DefaultFont });
        if (_state.HighSurrogate is not null)
        {
            throw new FormatException("The RTF document ends with an incomplete Unicode surrogate pair.");
        }

        FlushFinalContent();
        CloseTable();
        return _output.ToString();
    }

    /// <summary>Updates character decoration without mutating the parent group.</summary>
    /// <param name = "token">The token input.</param>
    /// <param name = "formatting">The formatting input.</param>
    /// <returns>The conversion result.</returns>
    private static RtfCharacterFormatting ApplyDecorations(Token token, in RtfCharacterFormatting formatting)
    {
        var enabled = token.Number != 0;
        return token.Word switch
        {
            "b" => formatting with
            {
                Bold = enabled
            },
            "i" => formatting with
            {
                Italic = enabled
            },
            "ul" => formatting with
            {
                Underline = enabled
            },
            "ulnone" => formatting with
            {
                Underline = false
            },
            "strike" => formatting with
            {
                Strike = enabled
            },
            "super" or "sub" => formatting with
            {
                Baseline = token.Word
            },
            "nosupersub" => formatting with
            {
                Baseline = string.Empty
            },
            _ => formatting,
        };
    }

    /// <summary>Maps a Windows-1252 byte to its Unicode character.</summary>
    /// <param name = "value">The value input.</param>
    /// <returns>The conversion result.</returns>
    private static char DecodeAnsi(byte value)
    {
        const string Windows1252 = "\u20ac\u0081\u201a\u0192\u201e\u2026\u2020\u2021\u02c6\u2030\u0160\u2039\u0152\u008d\u017d\u008f"
            + "\u0090\u2018\u2019\u201c\u201d\u2022\u2013\u2014\u02dc\u2122\u0161\u203a\u0153\u009d\u017e\u0178";
        return value is >= AnsiExtensionStart and < AnsiExtensionEnd ? Windows1252[value - AnsiExtensionStart] : (char)value;
    }

    /// <summary>Returns the first destination control, skipping the ignorable marker.</summary>
    /// <param name = "tokens">The tokens input.</param>
    /// <returns>The conversion result.</returns>
    private static string Destination(ReadOnlySpan<Token> tokens)
    {
        foreach (var token in tokens)
        {
            if (token.Word is { } word and not "*")
            {
                return word;
            }
        }

        return string.Empty;
    }

    /// <summary>Finds the first use of a control word in a group.</summary>
    /// <param name="tokens">The tokens of the group.</param>
    /// <param name="word">The control word.</param>
    /// <returns>The token, which has no word when the group does not use it.</returns>
    private static Token Find(ReadOnlySpan<Token> tokens, string word)
    {
        foreach (var token in tokens)
        {
            if (token.Word == word)
            {
                return token;
            }
        }

        return default;
    }

    /// <summary>Finds the first group with a destination.</summary>
    /// <param name="tokens">The tokens of the parent group.</param>
    /// <param name="destination">The destination.</param>
    /// <returns>The tokens of the group, or <see langword="null"/> when there is none.</returns>
    private static Token[]? FindGroup(ReadOnlySpan<Token> tokens, string destination)
    {
        foreach (var token in tokens)
        {
            if (token.Children is { } children && Destination(children) == destination)
            {
                return children;
            }
        }

        return null;
    }

    /// <summary>Decodes Unicode and fallback characters in destination text.</summary>
    /// <param name = "tokens">The tokens input.</param>
    /// <returns>The conversion result.</returns>
    private static string ReadDestinationText(ReadOnlySpan<Token> tokens)
    {
        var text = new StringBuilder();
        var fallback = 0;
        var uc = 1;
        foreach (var token in tokens)
        {
            if (token.Children is { } children)
            {
                _ = text.Append(ReadNestedDestinationText(children));
                continue;
            }

            if (token.Word == "uc")
            {
                uc = Math.Max(0, token.Number ?? 1);
            }
            else if (token.Word == "u")
            {
                _ = text.Append((char)(token.Number ?? 0));
                fallback = uc;
            }
            else if (token.Text is { } part)
            {
                var skip = Math.Min(fallback, part.Length);
                fallback -= skip;
                _ = text.Append(part.AsSpan(skip));
            }
        }

        return text.ToString();
    }

    /// <summary>Reads visible nested destination text while excluding ignorable metadata.</summary>
    /// <param name="tokens">The nested destination tokens.</param>
    /// <returns>The decoded text or an empty ignored destination.</returns>
    private static string ReadNestedDestinationText(ReadOnlySpan<Token> tokens) =>
        !tokens.IsEmpty && tokens[0].Word == "*" ? string.Empty : ReadDestinationText(tokens);

    /// <summary>Adds inline character decoration to the generated CSS.</summary>
    /// <param name = "style">The style input.</param>
    /// <param name = "formatting">The formatting input.</param>
    private static void AppendDecorations(StringBuilder style, in RtfCharacterFormatting formatting)
    {
        if (formatting.Bold)
        {
            _ = style.Append("font-weight:bold;");
        }

        if (formatting.Italic)
        {
            _ = style.Append("font-style:italic;");
        }

        if (formatting.Underline || formatting.Strike)
        {
            _ = style.Append("text-decoration:").Append(formatting.Underline ? "underline " : string.Empty).Append(formatting.Strike ? "line-through" : string.Empty).Append(';');
        }

        if (formatting.Baseline.Length == 0)
        {
            return;
        }

        _ = style.Append("vertical-align:").Append(formatting.Baseline).Append(';');
    }

    /// <summary>Combines binary or hexadecimal picture bytes.</summary>
    /// <param name = "tokens">The tokens input.</param>
    /// <returns>The conversion result.</returns>
    /// <exception cref="FormatException">The operation cannot complete.</exception>
    private static List<byte> ReadPictureData(ReadOnlySpan<Token> tokens)
    {
        // Binary bytes come before the ones written as digits.
        var data = new List<byte>();
        var decoded = new List<byte>();
        var high = NoDigit;
        foreach (var token in tokens)
        {
            high = token.Text is { } text ? AppendHexadecimal(text, decoded, high) : high;
            foreach (var c in token.Binary ?? string.Empty)
            {
                data.Add((byte)c);
            }
        }

        if (high != NoDigit)
        {
            throw new FormatException(InvalidPicture);
        }

        data.AddRange(decoded);
        return data;
    }

    /// <summary>Decodes hexadecimal digits, which may have white space between them.</summary>
    /// <param name = "text">The digits.</param>
    /// <param name = "data">The bytes.</param>
    /// <param name = "high">The first digit of a byte that the text before this ended in, or no digit.</param>
    /// <returns>The first digit of a byte that this text ends in, or no digit.</returns>
    /// <exception cref="FormatException">A character is not a digit.</exception>
    private static int AppendHexadecimal(string text, List<byte> data, int high)
    {
        foreach (var c in text)
        {
            if (char.IsWhiteSpace(c))
            {
                continue;
            }

            if (!char.IsAsciiHexDigit(c))
            {
                throw new FormatException(InvalidPicture);
            }

            var digit = char.IsAsciiDigit(c) ? c - '0' : (c | ' ') - 'a' + DecimalDigits;
            if (high == NoDigit)
            {
                high = digit;
                continue;
            }

            data.Add((byte)((high * HexadecimalDigits) + digit));
            high = NoDigit;
        }

        return high;
    }

    /// <summary>Reads an optional signed control parameter.</summary>
    /// <param name="source">The RTF text.</param>
    /// <param name="position">Where the number starts. It is moved past the number.</param>
    /// <returns>The number, or <see langword="null"/> when there is none.</returns>
    /// <exception cref="FormatException">The digits are not a number that fits in an <see cref="int"/>.</exception>
    private static int? ReadNumber(string source, ref int position)
    {
        var start = position;
        if (position < source.Length && source[position] == '-')
        {
            position++;
        }

        while (position < source.Length && char.IsAsciiDigit(source[position]))
        {
            position++;
        }

        if (position == start)
        {
            return null;
        }

        if (!int.TryParse(source.AsSpan(start, position - start), NumberStyles.Integer, CultureInfo.InvariantCulture, out var number))
        {
            throw new FormatException("An RTF numeric parameter is invalid.");
        }

        return number;
    }

    /// <summary>Reads one balanced group, rejecting truncated or deeply nested input.</summary>
    /// <param name = "depth">The depth input.</param>
    /// <returns>The conversion result.</returns>
    /// <exception cref="FormatException">The group is nested more deeply than the limit, or than the thread can walk.</exception>
    private Token[] ReadGroup(int depth)
    {
        if (depth > limits.MaximumRtfNestingDepth || (DepthGuard.IsStep(depth) && !DepthGuard.CanReach(depth)))
        {
            throw new FormatException("RTF group nesting exceeds the supported depth.");
        }

        _state = _state with { Offset = _state.Offset + 1 };

        // Every open group collects its tokens in one shared list, and a finished group keeps an array of the exact size.
        var first = _pending.Count;
        while (_state.Offset < source.Length)
        {
            var c = source[_state.Offset];
            if (c == '}')
            {
                _state = _state with { Offset = _state.Offset + 1 };
                var tokens = CollectionsMarshal.AsSpan(_pending)[first..].ToArray();
                _pending.RemoveRange(first, tokens.Length);
                return tokens;
            }

            _pending.Add(ReadToken(depth));
        }

        throw new FormatException("An RTF group is not closed.");
    }

    /// <summary>Reads the next group, control, escape, or text run.</summary>
    /// <param name = "depth">The depth input.</param>
    /// <returns>The conversion result.</returns>
    /// <exception cref="FormatException">The text ends straight after a backslash.</exception>
    private Token ReadToken(int depth)
    {
        var c = source[_state.Offset];
        if (c == '{')
        {
            return Token.OfGroup(ReadGroup(depth + 1));
        }

        if (c != '\\')
        {
            return ReadText();
        }

        var escaped = _state.Offset + 1;
        if (escaped == source.Length)
        {
            throw new FormatException("An RTF escape is incomplete.");
        }

        c = source[escaped];
        _state = _state with { Offset = escaped + 1 };
        return char.IsAsciiLetter(c) ? ReadControlWord() : ReadSymbol(c);
    }

    /// <summary>Reads literal text while ignoring RTF source line endings.</summary>
    /// <returns>The conversion result.</returns>
    private Token ReadText()
    {
        var run = source.AsSpan(_state.Offset);
        var length = run.IndexOfAny('{', '}', '\\');
        run = length < 0 ? run : run[..length];
        _state = _state with { Offset = _state.Offset + run.Length };

        // Most line breaks are at an end of a run, or are all of it.
        run = run.Trim(LineBreaks);
        if (run.IsEmpty)
        {
            return Token.OfText(string.Empty);
        }

        var text = run.ToString();
        return Token.OfText(run.ContainsAny('\r', '\n')
            ? text.Replace("\r", string.Empty, StringComparison.Ordinal).Replace("\n", string.Empty, StringComparison.Ordinal)
            : text);
    }

    /// <summary>Decodes an escaped literal, hexadecimal byte, or control symbol.</summary>
    /// <param name = "c">The c input.</param>
    /// <returns>The conversion result.</returns>
    /// <exception cref="FormatException">The data is not in the expected format.</exception>
    private Token ReadSymbol(char c)
    {
        if (c != '\'')
        {
            return c is '\\' or '{' or '}'
                ? Token.OfText(c.ToString())
                : Token.OfWord([c], null);
        }

        if (_state.Offset + HexByteLength > source.Length || !byte.TryParse(source.AsSpan(_state.Offset, HexByteLength), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var value))
        {
            throw new FormatException("An RTF hexadecimal escape is invalid.");
        }

        _state = _state with { Offset = _state.Offset + HexByteLength };
        return Token.OfText(DecodeAnsi(value).ToString());
    }

    /// <summary>Reads a control parameter or an exact-length binary payload.</summary>
    /// <returns>The conversion result.</returns>
    /// <exception cref="FormatException">A binary payload has no length, or is longer than the text that is left.</exception>
    private Token ReadControlWord()
    {
        // The word and its number are read with a local position, so the state is copied once for the control and not for each character.
        var start = _state.Offset - 1;
        var position = _state.Offset;
        while (position < source.Length && char.IsAsciiLetter(source[position]))
        {
            position++;
        }

        var word = source.AsSpan(start, position - start);
        var number = ReadNumber(source, ref position);
        if (position < source.Length && source[position] == ' ')
        {
            position++;
        }

        if (word is not "bin")
        {
            _state = _state with { Offset = position };
            return Token.OfWord(word, number);
        }

        var length = number ?? -1;
        if (length < 0 || length > source.Length - position)
        {
            throw new FormatException("An RTF binary payload is truncated.");
        }

        _state = _state with { Offset = position + length };
        return Token.OfBinary(source[position..(position + length)]);
    }

    /// <summary>Loads document defaults, font names, and color definitions.</summary>
    /// <param name = "tokens">The tokens input.</param>
    private void ReadTables(Token[] tokens)
    {
        foreach (var token in tokens)
        {
            CheckHeader(token);
            if (token.Children is not { } children)
            {
                continue;
            }

            var destination = Destination(children);
            if (destination == "fonttbl")
            {
                ReadFonts(children);
            }

            if (destination == "colortbl")
            {
                ReadColors(children);
            }
        }
    }

    /// <summary>Reads the default font and rejects unsupported byte encodings.</summary>
    /// <param name = "token">The token input.</param>
    /// <exception cref="NotSupportedException">The operation is not supported.</exception>
    private void CheckHeader(Token token)
    {
        if (token.Word == "deff")
        {
            _state = _state with { DefaultFont = token.Number ?? 0 };
        }

        if (!(token.Word == "ansicpg" && token.Number is not (null or WindowsCodePage)))
        {
            return;
        }

        throw new NotSupportedException("Only Windows-1252 RTF byte escapes are supported; use Unicode RTF for other scripts.");
    }

    /// <summary>Indexes font names from the RTF font table. Each font is a group of its own, or runs up to a semicolon.</summary>
    /// <param name = "tokens">The tokens input.</param>
    private void ReadFonts(Token[] tokens)
    {
        var font = new List<Token>();
        foreach (var token in tokens)
        {
            if (token.Children is { } group)
            {
                ReadFont(group);
                continue;
            }

            font.Add(token);
            if (token.Text is not { } text || !text.AsSpan().TrimEnd().EndsWith(";"))
            {
                continue;
            }

            ReadFont(CollectionsMarshal.AsSpan(font));
            font.Clear();
        }
    }

    /// <summary>Indexes the name of one font. Tokens without a font number are ignored.</summary>
    /// <param name = "tokens">The tokens of the font.</param>
    /// <exception cref="FormatException">The font name is too long, or there are too many fonts.</exception>
    private void ReadFont(ReadOnlySpan<Token> tokens)
    {
        var number = Find(tokens, "f");
        if (number.Word is null)
        {
            return;
        }

        var name = ReadDestinationText(tokens).Trim().TrimEnd(';');
        var identifier = number.Number ?? 0;
        if (name.Length > limits.MaximumFontNameLength || (_fonts.Count >= limits.MaximumFonts && !_fonts.ContainsKey(identifier)))
        {
            throw new FormatException("The RTF font table is larger than the editor accepts.");
        }

        _fonts[identifier] = name;
    }

    /// <summary>Reads automatic and explicit colors in table order.</summary>
    /// <param name = "tokens">The tokens input.</param>
    private void ReadColors(Token[] tokens)
    {
        var color = default(ColorComponents);
        foreach (var token in tokens)
        {
            color = color.With(token);
            if (token.Text is not { } text)
            {
                continue;
            }

            foreach (var c in text)
            {
                if (c != ';')
                {
                    continue;
                }

                _colors.Add(color.ToHtml());
                color = default;
            }
        }
    }

    /// <summary>Renders a scoped group while keeping parent character formatting intact.</summary>
    /// <param name = "tokens">The tokens input.</param>
    /// <param name = "formatting">The formatting input.</param>
    private void Render(Token[] tokens, in RtfCharacterFormatting formatting)
    {
        if (RenderDestination(tokens, formatting))
        {
            return;
        }

        var current = formatting;
        foreach (var token in tokens)
        {
            if (token.Children is { } children)
            {
                var paragraphDepth = _state.ParagraphDepth;
                var tableParagraph = _state.TableParagraph;
                Render(children, current);
                _state = _state with { ParagraphDepth = paragraphDepth, TableParagraph = tableParagraph };
                continue;
            }

            if (token.Text is { } text)
            {
                var skip = Math.Min(_state.Fallback, text.Length);
                _state = _state with { Fallback = _state.Fallback - skip };
                AppendText(text[skip..], current);
                continue;
            }

            if (_state.Fallback > 0 && token.Word is "~" or "_" or "-")
            {
                _state = _state with { Fallback = _state.Fallback - 1 };
                continue;
            }

            current = ApplyFormatting(token, current);
            RenderControl(token, current);
        }
    }

    /// <summary>Handles special destinations and skips ignorable metadata.</summary>
    /// <param name = "tokens">The tokens input.</param>
    /// <param name = "formatting">The formatting input.</param>
    /// <returns>The conversion result.</returns>
    /// <exception cref="NotSupportedException">Thrown when <c>UnsupportedDestinations.Contains(destination)</c>.</exception>
    private bool RenderDestination(Token[] tokens, in RtfCharacterFormatting formatting)
    {
        var destination = Destination(tokens);
        if (destination == "nonesttables")
        {
            return true;
        }

        if (destination == "nesttableprops")
        {
            _state = _state with { NestedProperties = true };
        }

        if (MetadataDestinations.Contains(destination))
        {
            return true;
        }

        if (UnsupportedDestinations.Contains(destination))
        {
            throw new NotSupportedException($"RTF destination '{destination}' cannot be represented by this editor.");
        }

        if (destination == "pict")
        {
            AppendPicture(tokens);
            return true;
        }

        if (destination == "field")
        {
            AppendField(tokens, formatting);
            return true;
        }

        return tokens.Length > 0 && tokens[0].Word == "*" && destination is not ("shppict" or "nesttableprops");
    }

    /// <summary>Preserves a hyperlink target and its formatted display text.</summary>
    /// <param name = "tokens">The tokens input.</param>
    /// <param name = "formatting">The formatting input.</param>
    /// <exception cref="NotSupportedException">Thrown when <c>!field.StartsWith(HyperlinkInstruction, StringComparison.OrdinalIgnoreCase)</c>.</exception>
    private void AppendField(Token[] tokens, in RtfCharacterFormatting formatting)
    {
        var instruction = FindGroup(tokens, "fldinst");
        var result = FindGroup(tokens, "fldrslt");
        var field = instruction is null ? string.Empty : ReadDestinationText(instruction).Trim();
        if (!field.StartsWith(HyperlinkInstruction, StringComparison.OrdinalIgnoreCase))
        {
            throw new NotSupportedException("Only HYPERLINK RTF fields are supported.");
        }

        var target = field[HyperlinkInstruction.Length..].Trim();
        if (target.StartsWith('"'))
        {
            var end = target.IndexOf('"', 1);
            target = end > 0 ? target[1..end] : target.Trim('"');
        }

        _ = _paragraph.Append("<a href=\"");
        HtmlTextEncoder.Append(_paragraph, target);
        _ = _paragraph.Append("\">");
        if (result is not null)
        {
            Render(result, formatting);
        }

        _ = _paragraph.Append("</a>");
    }

    /// <summary>Updates font, size, color, and Unicode fallback state.</summary>
    /// <param name = "token">The token input.</param>
    /// <param name = "formatting">The formatting input.</param>
    /// <returns>The conversion result.</returns>
    private RtfCharacterFormatting ApplyFormatting(Token token, in RtfCharacterFormatting formatting) => token.Word switch
    {
        "uc" => formatting with
        {
            UnicodeSkip = Math.Max(0, token.Number ?? 1)
        },
        "f" => formatting with
        {
            Font = token.Number ?? _state.DefaultFont
        },
        "fs" => formatting with
        {
            Size = token.Number ?? RtfCharacterFormatting.DefaultSize
        },
        "cf" => formatting with
        {
            Color = token.Number ?? 0
        },
        "highlight" or "cb" => formatting with
        {
            Background = token.Number ?? 0
        },
        "plain" => new RtfCharacterFormatting { Font = _state.DefaultFont, UnicodeSkip = formatting.UnicodeSkip },
        _ => ApplyDecorations(token, formatting),
    };

    /// <summary>Appends visible controls or applies document structure.</summary>
    /// <param name = "token">The token input.</param>
    /// <param name = "formatting">The formatting input.</param>
    private void RenderControl(Token token, in RtfCharacterFormatting formatting)
    {
        if (SpecialCharacters.TryGetValue(token.Word ?? string.Empty, out var character))
        {
            AppendText(character, formatting);
            return;
        }

        if (token.Word == "u")
        {
            AppendUnicode(token, formatting);
            return;
        }

        // A backslash before a line break means the same as \par.
        if (token.Word is "par" or "\r" or "\n")
        {
            FlushParagraph(true);
            return;
        }

        if (token.Word == "line")
        {
            _ = _paragraph.Append("<br>");
            return;
        }

        if (token.Word == "page")
        {
            AppendPageBreak();
            return;
        }

        RenderStructuralControl(token);
    }

    /// <summary>Appends a decoded Unicode character and starts fallback skipping.</summary>
    /// <param name = "token">The Unicode token.</param>
    /// <param name = "formatting">The character formatting.</param>
    /// <exception cref="FormatException">Thrown when <c>_highSurrogate is not null</c>.</exception>
    private void AppendUnicode(Token token, in RtfCharacterFormatting formatting)
    {
        var character = (char)(token.Number ?? 0);
        if (char.IsHighSurrogate(character))
        {
            if (_state.HighSurrogate is not null)
            {
                throw new FormatException("The RTF document contains consecutive Unicode high surrogates.");
            }

            _state = _state with { HighSurrogate = character, SurrogateFormatting = formatting };
        }
        else
        {
            AppendUnicodeCharacter(character, formatting);
        }

        _state = _state with { Fallback = formatting.UnicodeSkip };
    }

    /// <summary>Combines surrogate controls before encoding a complete Unicode scalar.</summary>
    /// <param name="character">The decoded UTF-16 character.</param>
    /// <param name="formatting">The character formatting.</param>
    /// <exception cref="FormatException">Thrown when <c>!char.IsLowSurrogate(character)</c>.</exception>
    private void AppendUnicodeCharacter(char character, in RtfCharacterFormatting formatting)
    {
        if (_state.HighSurrogate is { } high)
        {
            if (!char.IsLowSurrogate(character))
            {
                throw new FormatException("The RTF document contains an incomplete Unicode surrogate pair.");
            }

            _state = _state with { HighSurrogate = null };
            AppendText(new([high, character]), _state.SurrogateFormatting);
            return;
        }

        if (char.IsLowSurrogate(character))
        {
            throw new FormatException("The RTF document contains an unpaired Unicode low surrogate.");
        }

        AppendText(character.ToString(), formatting);
    }

    /// <summary>Ends the current block and appends an explicit page break.</summary>
    private void AppendPageBreak()
    {
        FlushParagraph();
        CloseTable();
        _ = Output.Append("<br style=\"break-before:page\" />");
    }

    /// <summary>Applies non-character document controls.</summary>
    /// <param name = "token">The structural control.</param>
    private void RenderStructuralControl(Token token)
    {
        RenderTableControl(token);
        ApplyParagraphFormatting(token);
    }

    /// <summary>Finishes a table cell.</summary>
    /// <returns>A recognized cell boundary result.</returns>
    private bool EndCell()
    {
        EnsureCell();
        FlushParagraph();
        _tables.EndCell();
        return true;
    }

    /// <summary>Finishes a table row.</summary>
    /// <returns>A recognized row boundary result.</returns>
    private bool EndRow()
    {
        FlushParagraph();
        _tables.EndRow();
        _state = _state with { NestedProperties = false, TableParagraph = false };
        return true;
    }

    /// <summary>Reads native row, cell, merge, and nesting controls.</summary>
    /// <param name="token">The table control.</param>
    private void RenderTableControl(Token token)
    {
        if (token.Word == "trowd")
        {
            FlushParagraph();
            if (!_state.NestedProperties)
            {
                _tables.SetDepth(_state.ParagraphDepth, limits.MaximumRtfTableDepth, _output);
            }

            _tables.BeginDefinition();
            _state = _state with { TableParagraph = true };
            return;
        }

        if (_tables.ApplyProperty(token.Word, token.Number))
        {
            return;
        }

        ApplyTableBoundary(token);
    }

    /// <summary>Changes table depth or terminates physical row and cell contents.</summary>
    /// <param name="token">The table boundary control.</param>
    private void ApplyTableBoundary(Token token) => _ = token.Word switch
    {
        "itap" => ChangeTableDepth(token.Number ?? 1),
        "intbl" => StartTableParagraph(),
        "cell" or "nestcell" => EndCell(),
        "row" or "nestrow" => EndRow(),
        "pard" => ResetTableParagraph(),
        _ => false,
    };

    /// <summary>Changes the active paragraph's table nesting level.</summary>
    /// <param name="depth">The requested table depth.</param>
    /// <returns>A recognized nesting control result.</returns>
    private bool ChangeTableDepth(int depth)
    {
        FlushParagraph();
        _state = _state with { ParagraphDepth = depth };
        _tables.SetDepth(_state.ParagraphDepth, limits.MaximumRtfTableDepth, _output);
        return true;
    }

    /// <summary>Marks the current paragraph as part of a table.</summary>
    /// <returns>A recognized table paragraph result.</returns>
    private bool StartTableParagraph()
    {
        _state = _state with { TableParagraph = true };
        return true;
    }

    /// <summary>Restores the default paragraph state before subsequent table controls.</summary>
    /// <returns>A recognized paragraph reset result.</returns>
    private bool ResetTableParagraph()
    {
        // Text already read inside a nested table belongs to its cell, which would be closed if it waited for the next paragraph.
        if (_state.ParagraphDepth > 1)
        {
            FlushParagraph();
        }

        _state = _state with { TableParagraph = false, ParagraphDepth = 1 };
        return true;
    }

    /// <summary>Updates paragraph alignment from an RTF control.</summary>
    /// <param name = "token">The token input.</param>
    private void ApplyParagraphFormatting(Token token) =>
        _state = _state with
        {
            Alignment = token.Word switch
            {
                "ql" or "pard" => "left",
                "qr" => "right",
                "qc" => "center",
                "qj" => "justify",
                _ => _state.Alignment,
            },
        };

    /// <summary>Appends escaped text with its character formatting.</summary>
    /// <param name = "text">The text input.</param>
    /// <param name = "formatting">The formatting input.</param>
    /// <exception cref="FormatException">Thrown when <c>_highSurrogate is not null</c>.</exception>
    private void AppendText(string text, in RtfCharacterFormatting formatting)
    {
        if (text.Length == 0)
        {
            return;
        }

        if (_state.HighSurrogate is not null)
        {
            throw new FormatException("Text interrupts an RTF Unicode surrogate pair.");
        }

        if (_tables.HasTable && !_tables.InRow && !_state.TableParagraph)
        {
            CloseTable();
        }

        EnsureCell();
        ref var opening = ref CollectionsMarshal.GetValueRefOrAddDefault(_openings, formatting, out _);
        opening ??= CreateOpening(formatting);
        _ = _paragraph.Append(opening);
        HtmlTextEncoder.Append(_paragraph, text);
        _ = _paragraph.Append("</span>");
    }

    /// <summary>Builds the start tag for one character formatting scope.</summary>
    /// <param name = "formatting">The formatting input.</param>
    /// <returns>The tag.</returns>
    private string CreateOpening(in RtfCharacterFormatting formatting)
    {
        var style = _style.Clear();
        if (_fonts.TryGetValue(formatting.Font, out var font))
        {
            _ = style.Append("font-family:'").Append(font.Replace("'", "\\'", StringComparison.Ordinal)).Append("';");
        }

        _ = style.Append(CultureInfo.InvariantCulture, $"font-size:{formatting.Size / HalfPointsPerPoint}pt;");
        AppendDecorations(style, formatting);
        AppendColor(style, "color", formatting.Color);
        AppendColor(style, "background-color", formatting.Background);
        var opening = _opening.Clear().Append("<span style=\"");
        HtmlTextEncoder.Append(opening, style);
        return opening.Append("\">").ToString();
    }

    /// <summary>Adds a non-automatic table color to the generated CSS.</summary>
    /// <param name = "style">The style input.</param>
    /// <param name = "property">The property input.</param>
    /// <param name = "index">The index input.</param>
    private void AppendColor(StringBuilder style, string property, int index)
    {
        if (!(index >= 0 && index < _colors.Count && _colors[index].Length > 0))
        {
            return;
        }

        _ = style.Append(property).Append(':').Append(_colors[index]).Append(';');
    }

    /// <summary>Embeds PNG or JPEG bytes as a data URI.</summary>
    /// <param name = "tokens">The tokens input.</param>
    /// <exception cref="NotSupportedException">Thrown when <c>!png &amp;&amp; !tokens.Exists(static t =&gt; t.Word == "jpegblip")</c>.</exception>
    private void AppendPicture(Token[] tokens)
    {
        var png = Find(tokens, "pngblip").Word is not null;
        if (!png && Find(tokens, "jpegblip").Word is null)
        {
            throw new NotSupportedException("Only PNG and JPEG RTF pictures are supported.");
        }

        var data = ReadPictureData(tokens);
        EnsureCell();
        _ = _paragraph.Append("<img src=\"data:image/").Append(png ? "png" : "jpeg").Append(";base64,");
        HtmlTextEncoder.AppendBase64(_paragraph, CollectionsMarshal.AsSpan(data));
        _ = _paragraph.Append('"');
        AppendPictureSize(tokens, "picwgoal", "width");
        AppendPictureSize(tokens, "pichgoal", "height");
        _ = _paragraph.Append('>');
    }

    /// <summary>Converts a picture dimension from twips to CSS pixels.</summary>
    /// <param name = "tokens">The tokens input.</param>
    /// <param name = "word">The word input.</param>
    /// <param name = "attribute">The attribute input.</param>
    private void AppendPictureSize(Token[] tokens, string word, string attribute)
    {
        var size = Find(tokens, word).Number;
        if (size is not > 0)
        {
            return;
        }

        _ = _paragraph.Append(CultureInfo.InvariantCulture, $" {attribute}=\"{size.Value / TwipsPerPixel}\"");
    }

    /// <summary>Ensures the active physical cell exists before appending content.</summary>
    private void EnsureCell()
    {
        if (_state.TableParagraph)
        {
            _tables.SetDepth(_state.ParagraphDepth, limits.MaximumRtfTableDepth, _output);
            _tables.EnsureRow();
        }

        if (!_tables.InRow)
        {
            return;
        }

        _tables.EnsureContent();
    }

    /// <summary>Emits the accumulated paragraph, optionally retaining an empty paragraph.</summary>
    /// <param name = "force">The force input.</param>
    private void FlushParagraph(bool force = false)
    {
        if (!(_paragraph.Length > 0 || force))
        {
            return;
        }

        if (_tables.HasTable && !_tables.InRow && !_state.TableParagraph)
        {
            CloseTable();
        }

        EnsureCell();
        _ = Output.Append("<p style=\"text-align:").Append(_state.Alignment).Append(";white-space:pre-wrap\">").Append(_paragraph).Append("</p>");
        _ = _paragraph.Clear();
    }

    /// <summary>Emits unterminated final text without inventing a paragraph break.</summary>
    private void FlushFinalContent()
    {
        if (_paragraph.Length == 0)
        {
            return;
        }

        if (_tables.InRow)
        {
            FlushParagraph();
            return;
        }

        CloseTable();
        _ = Output.Append("<span style=\"text-align:").Append(_state.Alignment)
            .Append(";white-space:pre-wrap\">").Append(_paragraph).Append("</span>");
        _ = _paragraph.Clear();
    }

    /// <summary>Completes buffered table boundaries.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void CloseTable() => _tables.Close(_output);

    /// <summary>The values that change while the object is in use.</summary>
    private readonly record struct RtfContentParserState
    {
        /// <summary>Gets the position of the next character to read.</summary>
        public int Offset { get; init; }

        /// <summary>Gets the number of fallback characters still to skip after a Unicode control.</summary>
        public int Fallback { get; init; }

        /// <summary>Gets the number of the default font.</summary>
        public int DefaultFont { get; init; }

        /// <summary>Gets a value indicating whether Word's trailing nested table definition destination is being read.</summary>
        public bool NestedProperties { get; init; }

        /// <summary>Gets a value indicating whether the current paragraph belongs to a table.</summary>
        public bool TableParagraph { get; init; }

        /// <summary>Gets the nesting level inherited by the current paragraph.</summary>
        public int ParagraphDepth { get; init; }

        /// <summary>Gets the alignment of the current paragraph.</summary>
        public string Alignment { get; init; }

        /// <summary>Gets the pending high surrogate from a Unicode control.</summary>
        public char? HighSurrogate { get; init; }

        /// <summary>Gets the formatting attached to a pending surrogate pair.</summary>
        public RtfCharacterFormatting SurrogateFormatting { get; init; }
    }

    /// <summary>One entry of the color table while it is read. The default value is the automatic color, which has no parts.</summary>
    /// <param name="IsExplicit">Whether any part has been given.</param>
    /// <param name="Red">The red part.</param>
    /// <param name="Green">The green part.</param>
    /// <param name="Blue">The blue part.</param>
    private readonly record struct ColorComponents(bool IsExplicit, int Red, int Green, int Blue)
    {
        /// <summary>The maximum RGB component value.</summary>
        private const int MaximumColorComponent = 255;

        /// <summary>Reads a color component and marks the entry as explicit.</summary>
        /// <param name = "token">The token input.</param>
        /// <returns>The entry with the component, or as it was when the token is something else.</returns>
        internal ColorComponents With(Token token)
        {
            var number = Math.Clamp(token.Number ?? 0, 0, MaximumColorComponent);
            return token.Word switch
            {
                "red" => this with { IsExplicit = true, Red = number },
                "green" => this with { IsExplicit = true, Green = number },
                "blue" => this with { IsExplicit = true, Blue = number },
                _ => this,
            };
        }

        /// <summary>Returns a CSS color or an empty automatic color.</summary>
        /// <returns>The conversion result.</returns>
        internal string ToHtml() => IsExplicit ? $"#{Red:X2}{Green:X2}{Blue:X2}" : string.Empty;
    }

    /// <summary>
    /// One RTF control, scoped group, text run, or binary payload. A document has one for every few characters, so what it holds shares
    /// one field, and the list of a group holds the tokens themselves. The default value is a control with no name.
    /// </summary>
    /// <param name="Kind">What the value is.</param>
    /// <param name="Value">The control word, text, payload or list of tokens.</param>
    /// <param name="Argument">The number of a control that has one.</param>
    private readonly record struct Token(TokenKind Kind, object? Value, int Argument = 0)
    {
        /// <summary>The names of common controls, which are held once.</summary>
        private const string SharedWords = "* ~ _ - ansi ansicpg b blue bullet cell cellx cf cb colortbl deff deflang emdash endash f fcharset fi field fldinst fldrslt "
            + "fnil fonttbl fmodern froman fs fswiss green highlight i intbl itap jpegblip lang ldblquote li line lquote ltrpar nestcell nestrow nesttableprops nonesttables "
            + "page par pard pich pichgoal pict picw picwgoal plain pngblip ql qr qc qj rdblquote red ri row rquote rtf sa sb sl slmult strike sub super tab "
            + "trowd u uc ul ulnone nosupersub viewkind widctlpar trgaph trleft trql clbrdrt clbrdrl clbrdrb clbrdrr brdrs brdrdot brdrdash brdrdb brdrnil brdrnone "
            + "brdrw brdrcf clcbpat clvertalt clvertalc clvertalb clftsWidth clwWidth clmgf clmrg clvmgf clvmrg rtlch ltrch fcs af afs alang langfe langnp langfenp "
            + "loch hich dbch insrsid charrsid rsid cgrid kerning lin rin faauto adjustright aspalpha aspnum";

        /// <summary>The names, found by a piece of the source without making a string of it.</summary>
        private static readonly HashSet<string>.AlternateLookup<ReadOnlySpan<char>> Shared =
            new HashSet<string>(SharedWords.Split(' '), StringComparer.Ordinal).GetAlternateLookup<ReadOnlySpan<char>>();

        /// <summary>Gets the control word or symbol, or <see langword="null"/> for another token.</summary>
        internal string? Word => Kind is TokenKind.Word or TokenKind.NumberedWord ? (string?)Value : null;

        /// <summary>Gets the number of a control, or <see langword="null"/> when it has none.</summary>
        internal int? Number => Kind == TokenKind.NumberedWord ? Argument : null;

        /// <summary>Gets the text, or <see langword="null"/> for another token.</summary>
        internal string? Text => Kind == TokenKind.Text ? (string?)Value : null;

        /// <summary>Gets the payload, or <see langword="null"/> for another token.</summary>
        internal string? Binary => Kind == TokenKind.Binary ? (string?)Value : null;

        /// <summary>Gets the tokens of a group, or <see langword="null"/> for another token.</summary>
        internal Token[]? Children => Kind == TokenKind.Group ? (Token[]?)Value : null;

        /// <summary>Makes the token of a control.</summary>
        /// <param name="word">The control word or symbol.</param>
        /// <param name="number">The number, or <see langword="null"/>.</param>
        /// <returns>The token.</returns>
        internal static Token OfWord(ReadOnlySpan<char> word, int? number)
        {
            var name = Shared.TryGetValue(word, out var shared) ? shared : word.ToString();
            return number is { } value ? new(TokenKind.NumberedWord, name, value) : new(TokenKind.Word, name);
        }

        /// <summary>Makes the token of a run of text.</summary>
        /// <param name="text">The text.</param>
        /// <returns>The token.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Token OfText(string text) => new(TokenKind.Text, text);

        /// <summary>Makes the token of a payload.</summary>
        /// <param name="payload">The payload, with a byte in each character.</param>
        /// <returns>The token.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Token OfBinary(string payload) => new(TokenKind.Binary, payload);

        /// <summary>Makes the token of a group.</summary>
        /// <param name="tokens">The tokens of the group.</param>
        /// <returns>The token.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static Token OfGroup(Token[] tokens) => new(TokenKind.Group, tokens);
    }
}
