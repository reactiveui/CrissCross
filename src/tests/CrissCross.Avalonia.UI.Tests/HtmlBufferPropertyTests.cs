// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Property tests for <see cref="HtmlBuffer"/>.</summary>
public sealed class HtmlBufferPropertyTests
{
    /// <summary>Checks a buffer holds what was appended since it was last cleared, as a list does.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Append_AgreesWithAList() =>
        await Assert.That(static () => Gen.Select(Gen.Char.Array[0, 40], Gen.Int[0, 5], Gen.Bool, Drawn.Of).Array[0, 20].Sample(static steps =>
        {
            var buffer = new HtmlBuffer();
            var shared = new HtmlBuffer(isPooled: true);
            var model = new List<char>();
            foreach (var (characters, kind, oneByOne) in steps)
            {
                if (kind == 0)
                {
                    buffer.Clear();
                    shared.Release();
                    model.Clear();
                }

                Append(buffer, characters, oneByOne);
                Append(shared, characters, oneByOne);
                model.AddRange(characters);
            }

            var expected = model.ToArray();
            var agrees = buffer.Span.SequenceEqual(expected) && shared.Span.SequenceEqual(expected) && buffer.Length == expected.Length;
            shared.Release();
            return agrees;
        })).ThrowsNothing();

    /// <summary>Appends characters together or one at a time.</summary>
    /// <param name="buffer">The buffer.</param>
    /// <param name="characters">The characters.</param>
    /// <param name="oneByOne">Whether to append each character on its own.</param>
    private static void Append(HtmlBuffer buffer, char[] characters, bool oneByOne)
    {
        if (!oneByOne)
        {
            buffer.Append(characters);
            return;
        }

        foreach (var character in characters)
        {
            buffer.Append(character);
        }
    }
}
