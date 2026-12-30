// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks Rich Text against the document model.</summary>
public sealed partial class RtfDocumentConverterPropertyTests
{
    /// <summary>The number of documents each property is given.</summary>
    private const int ModelSamples = 300;

    /// <summary>The size Rich Text gives text with none, in half points.</summary>
    private const int DefaultHalfPoints = 24;

    /// <summary>Checks the Rich Text holds the model's characters and styles, read without the converter, and loads back to them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SavedDocument_HoldsTheModelAndLoadsBack()
    {
        DocumentModel.Paragraphs.Sample(
            static html =>
            {
                var expected = DocumentModel.Characters(html, DefaultHalfPoints);
                var rtf = RtfDocumentConverter.ToRtf(html);
                return new RichTextReader().Read(rtf) == expected
                    && DocumentModel.Characters(RtfDocumentConverter.ToHtml(rtf), DefaultHalfPoints) == expected;
            },
            iter: ModelSamples);

        await Assert.That(new RichTextReader().Read(RtfDocumentConverter.ToRtf("<p><b>a</b></p>")))
            .IsEqualTo(DocumentModel.Characters("<p><b>a</b></p>", DefaultHalfPoints));
    }

    /// <summary>Checks any HTML is saved and loaded, or refused with a documented exception.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnyHtml_IsSavedOrRefused() => await Assert.That(static () => HtmlDocuments.Any.Sample(
        static html =>
        {
            try
            {
                _ = RtfDocumentConverter.ToHtml(RtfDocumentConverter.ToRtf(html));
            }
            catch (Exception error) when (error is NotSupportedException or FormatException)
            {
                // Refused.
            }
        },
        iter: ModelSamples)).ThrowsNothing();

    /// <summary>Reads the characters and styles of Rich Text written by the editor, from the Rich Text specification.</summary>
    private sealed partial class RichTextReader
    {
        /// <summary>The groups that are open, each with the style in force.</summary>
        private readonly Stack<State> _groups = new();

        /// <summary>The colors of the color table. The first is the default.</summary>
        private readonly List<uint?> _colors = [];

        /// <summary>The characters found.</summary>
        private readonly StringBuilder _result = new();

        /// <summary>The style in force.</summary>
        private State _state;

        /// <summary>Reads a document.</summary>
        /// <param name="rtf">The document.</param>
        /// <returns>One entry for each character.</returns>
        public string Read(string rtf)
        {
            var tokens = Tokens().Matches(rtf);
            for (var index = 0; index < tokens.Count; index++)
            {
                Apply(tokens[index]);
            }

            return _result.ToString();
        }

        /// <summary>Splits Rich Text into braces, control words, control symbols and characters.</summary>
        /// <returns>The pattern.</returns>
        [GeneratedRegex(@"\{|\}|\\'([0-9a-fA-F]{2})|\\([a-zA-Z]+)(-?\d+)? ?|\\(.)|([^\\{}\r\n])", RegexOptions.Singleline)]
        private static partial Regex Tokens();

        /// <summary>Applies one token.</summary>
        /// <param name="token">The token.</param>
        private void Apply(Match token)
        {
            var text = token.Value;
            if (text == "{")
            {
                _groups.Push(_state);
                return;
            }

            if (text == "}")
            {
                _state = _groups.Pop();
                return;
            }

            if (token.Groups[2].Success)
            {
                ApplyWord(token.Groups[2].Value, token.Groups[3].Success ? int.Parse(token.Groups[3].Value, CultureInfo.InvariantCulture) : null);
                return;
            }

            if (token.Groups[4].Value == "*")
            {
                _state.IsHidden = true;
                return;
            }

            var character = token.Groups[1].Success
                ? Encoding.Latin1.GetString([byte.Parse(token.Groups[1].Value, NumberStyles.HexNumber, CultureInfo.InvariantCulture)])
                : token.Groups[4].Value + token.Groups[5].Value;
            Write(character[0]);
        }

        /// <summary>Adds a character in the style in force, unless it is in a hidden group or replaces a Unicode character already read.</summary>
        /// <param name="character">The character.</param>
        private void Write(char character)
        {
            if (_state.IsHidden)
            {
                return;
            }

            if (_state.Skip > 0)
            {
                _state.Skip--;
                return;
            }

            var color = _state.Color > 0 && _state.Color < _colors.Count ? _colors[_state.Color] : null;
            DocumentModel.Add(_result, character, DocumentModel.Style(_state.Bold, _state.Italic, _state.Underline, _state.Strike, _state.HalfPoints, color));
        }

        /// <summary>Applies one control word.</summary>
        /// <param name="word">The word.</param>
        /// <param name="value">Its number.</param>
        private void ApplyWord(string word, int? value)
        {
            switch (word)
            {
                case "fonttbl" or "info" or "fldinst" or "pict":
                    {
                        _state.IsHidden = true;
                        break;
                    }

                case "colortbl":
                    {
                        _state.IsColorTable = true;
                        _state.IsHidden = true;
                        break;
                    }

                case "red" or "green" or "blue":
                    {
                        AddColor(word, value ?? 0);
                        break;
                    }

                case "u":
                    {
                        Write((char)(ushort)(value ?? 0));
                        _state.Skip = 1;
                        break;
                    }

                default:
                    {
                        ApplyStyle(word, value);
                        break;
                    }
            }
        }

        /// <summary>Applies one style word.</summary>
        /// <param name="word">The word.</param>
        /// <param name="value">Its number.</param>
        private void ApplyStyle(string word, int? value)
        {
            var isOn = value != 0;
            switch (word)
            {
                case "b":
                    {
                        _state.Bold = isOn;
                        break;
                    }

                case "i":
                    {
                        _state.Italic = isOn;
                        break;
                    }

                case "ul" or "ulnone":
                    {
                        _state.Underline = isOn && word == "ul";
                        break;
                    }

                case "strike":
                    {
                        _state.Strike = isOn;
                        break;
                    }

                case "fs":
                    {
                        _state.HalfPoints = value ?? 0;
                        break;
                    }

                case "cf":
                    {
                        _state.Color = value ?? 0;
                        break;
                    }

                default:
                    {
                        break;
                    }
            }
        }

        /// <summary>Adds one part of a color to the color table. Red starts a new color.</summary>
        /// <param name="part">The part.</param>
        /// <param name="value">Its value.</param>
        private void AddColor(string part, int value)
        {
            const int RedShift = 16;
            const int GreenShift = 8;
            if (_colors.Count == 0)
            {
                _colors.Add(null);
            }

            if (part == "red")
            {
                _colors.Add((uint)value << RedShift);
                return;
            }

            _colors[^1] |= (uint)value << (part == "green" ? GreenShift : 0);
        }

        /// <summary>The style in force in one group.</summary>
        /// <param name="Bold">Whether text is bold.</param>
        /// <param name="Italic">Whether text is italic.</param>
        /// <param name="Underline">Whether text is underlined.</param>
        /// <param name="Strike">Whether text is struck through.</param>
        /// <param name="HalfPoints">The size in half points.</param>
        /// <param name="Color">The entry of the color table.</param>
        /// <param name="Skip">The characters left to skip.</param>
        /// <param name="IsHidden">Whether the group holds no document text.</param>
        /// <param name="IsColorTable">Whether the group is the color table.</param>
        private record struct State(bool Bold, bool Italic, bool Underline, bool Strike, int HalfPoints, int Color, int Skip, bool IsHidden, bool IsColorTable);
    }
}
