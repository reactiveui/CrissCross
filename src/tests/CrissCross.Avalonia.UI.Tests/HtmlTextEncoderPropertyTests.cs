// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Net;
using System.Text;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Property tests for <see cref="HtmlTextEncoder"/>.</summary>
public sealed class HtmlTextEncoderPropertyTests
{
    /// <summary>The most bytes of a sample, which is more than two pieces.</summary>
    private const int MostBytes = 2_000;

    /// <summary>The most characters of a sample.</summary>
    private const int MostCharacters = 40;

    /// <summary>The size of the first piece of a buffer, so that longer text is in several pieces.</summary>
    private const int SmallBuffer = 1;

    /// <summary>Text with the characters that are written in another way, and halves of surrogate pairs.</summary>
    private static readonly Gen<string> Texts = Gen.OneOf(
        Gen.String[Gen.Char["ab<>\"'& \n\0\u009F"], 0, MostCharacters],
        Gen.String[Gen.Char["a<\u009F\u00A0\u00FF\u0100\uD83D\uDE00\uFFFD"], 0, MostCharacters],
        Gen.String);

    /// <summary>Checks text is written as the runtime writes it, after what is there already.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Append_WritesTextAsTheRuntimeDoes() =>
        await Assert.That(static () => Texts.Sample(static text =>
        {
            var output = new StringBuilder("<p>");
            HtmlTextEncoder.Append(output, text);
            return output.ToString() == $"<p>{WebUtility.HtmlEncode(text)}";
        })).ThrowsNothing();

    /// <summary>Checks a buffer in several pieces is written as one string is, and is not changed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Append_WritesABufferAsItsText() =>
        await Assert.That(static () => Texts.Sample(static text =>
        {
            var buffer = new StringBuilder(SmallBuffer);
            foreach (var character in text)
            {
                _ = buffer.Append(character);
            }

            var output = new StringBuilder();
            HtmlTextEncoder.Append(output, buffer);
            return output.ToString() == WebUtility.HtmlEncode(text) && buffer.ToString() == text;
        })).ThrowsNothing();

    /// <summary>Checks bytes of any length are written as the runtime writes them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AppendBase64_WritesBytesAsTheRuntimeDoes() =>
        await Assert.That(static () => Gen.Byte.Array[0, MostBytes].Sample(static data =>
        {
            var output = new StringBuilder("x");
            HtmlTextEncoder.AppendBase64(output, data);
            return output.ToString() == $"x{Convert.ToBase64String(data)}";
        })).ThrowsNothing();
}
