// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="HtmlBuffer"/>.</summary>
public sealed class HtmlBufferTests
{
    /// <summary>A number of characters that does not fit in the smallest array.</summary>
    private const int Many = 100;

    /// <summary>Checks characters are appended and cleared.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Append_GrowsAndClearKeepsNothing()
    {
        var buffer = new HtmlBuffer();

        buffer.Append([]);
        buffer.Append("ab");
        buffer.Append('c');
        buffer.Append("defghijklmnopqrstuvwxyz");
        var all = buffer.Span.ToString();
        buffer.Clear();

        await Assert.That(all).IsEqualTo("abcdefghijklmnopqrstuvwxyz");
        await Assert.That(buffer.Length).IsEqualTo(0);
        await Assert.That(buffer.Span.IsEmpty).IsTrue();
    }

    /// <summary>Checks a buffer that holds its characters in shared arrays keeps them as it grows, and works again after it gives them back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Release_GivesSharedArraysBackAndTheBufferWorksAgain()
    {
        var shared = new HtmlBuffer(isPooled: true);

        shared.Release();
        shared.Append('a');
        shared.Append(new string('z', Many));
        var grown = shared.Length;
        var first = shared.Span[0];
        shared.Release();
        var released = shared.Length;
        shared.Append("b");
        var again = shared.Span.ToString();
        shared.Release();

        var own = new HtmlBuffer();
        own.Append("c");
        own.Release();

        await Assert.That(grown).IsEqualTo(Many + 1);
        await Assert.That(first).IsEqualTo('a');
        await Assert.That(released).IsEqualTo(0);
        await Assert.That(again).IsEqualTo("b");
        await Assert.That(own.Length).IsEqualTo(0);
    }

    /// <summary>Checks only the ASCII capitals of a buffer are changed to small letters.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToLowerAscii_ChangesTheCapitals()
    {
        var buffer = new HtmlBuffer();
        buffer.Append("AbC\u00C9");

        buffer.ToLowerAscii();

        await Assert.That(buffer.Span.ToString()).IsEqualTo("abc\u00C9");
    }
}
