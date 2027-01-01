// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;

namespace CrissCross.ControlRules.Tests;

/// <summary>Tests for <see cref="BbCodeTags"/>.</summary>
public sealed class BbCodeTagsTests
{
    /// <summary>The size of the largest heading.</summary>
    private const double FirstHeadingSize = 32D;

    /// <summary>The third heading level.</summary>
    private const int ThirdLevel = 3;

    /// <summary>The size of the third heading.</summary>
    private const double ThirdHeadingSize = 26D;

    /// <summary>A mail tag adds the mail scheme once.</summary>
    /// <param name="tag">The tag.</param>
    /// <param name="address">The address.</param>
    /// <param name="expected">The address that is followed.</param>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    [Arguments("email", "a@b.c", "mailto:a@b.c")]
    [Arguments("mail", "MAILTO:a@b.c", "MAILTO:a@b.c")]
    [Arguments("url", "a@b.c", "a@b.c")]
    public async Task LinkAddressAddsMailScheme(string tag, string address, string expected) =>
        await Assert.That(BbCodeTags.LinkAddress(tag, address)).IsEqualTo(expected);

    /// <summary>Only web, mail and command addresses can be followed.</summary>
    /// <param name="value">The address.</param>
    /// <param name="expected">Whether it can be followed.</param>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    [Arguments("http://a.example", true)]
    [Arguments("https://a.example", true)]
    [Arguments("mailto:a@b.c", true)]
    [Arguments("cmd:run", true)]
    [Arguments("ftp://a.example", false)]
    [Arguments("relative/path", false)]
    [Arguments(null, false)]
    public async Task TryCreateAllowedUriLimitsSchemes(string? value, bool expected)
    {
        var allowed = BbCodeTags.TryCreateAllowedUri(value, out var uri);
        await Assert.That(allowed).IsEqualTo(expected);
        await Assert.That(uri is not null).IsEqualTo(expected);
    }

    /// <summary>Video tags build the address of their site.</summary>
    /// <param name="tag">The tag.</param>
    /// <param name="expected">The address.</param>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    [Arguments("youtube", "https://www.youtube.com/watch?v=x")]
    [Arguments("gvideo", "https://video.google.com/videoplay?docid=x")]
    [Arguments("video", "x")]
    public async Task MediaAddressFollowsTag(string tag, string expected) => await Assert.That(BbCodeTags.MediaAddress(tag, "x")).IsEqualTo(expected);

    /// <summary>An ordered list is numbered whatever its value says.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task ListStylePrefersOrderedList()
    {
        await Assert.That(BbCodeTags.ListStyle("ol", "a")).IsEqualTo("1");
        await Assert.That(BbCodeTags.ListStyle("list", "a")).IsEqualTo("a");
        await Assert.That(BbCodeTags.ListStyle("ul", null)).IsEqualTo("disc");
    }

    /// <summary>The alignment comes from the tag name or the align value.</summary>
    /// <param name="tag">The tag.</param>
    /// <param name="value">The value.</param>
    /// <param name="expected">The number of the alignment.</param>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    [Arguments("center", null, (int)BbCodeAlignment.Center)]
    [Arguments("align", "RIGHT", (int)BbCodeAlignment.Right)]
    [Arguments("justify", null, (int)BbCodeAlignment.Justify)]
    [Arguments("align", "middle", (int)BbCodeAlignment.Left)]
    [Arguments("align", null, (int)BbCodeAlignment.Left)]
    public async Task AlignmentReadsTagOrValue(string tag, string? value, int expected) =>
        await Assert.That((int)BbCodeTags.Alignment(tag, value)).IsEqualTo(expected);

    /// <summary>A heading level stays between one and six, and is two when it cannot be read.</summary>
    /// <param name="tag">The tag.</param>
    /// <param name="value">The value.</param>
    /// <param name="expected">The level.</param>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    [Arguments("h1", null, 1)]
    [Arguments("h6", "1", 6)]
    [Arguments("h0", null, 2)]
    [Arguments("header", "9", 6)]
    [Arguments("heading", "-4", 1)]
    [Arguments("heading", "x", 2)]
    [Arguments("xy", null, 2)]
    [Arguments("H3", null, 2)]
    [Arguments("h3", "1", 3)]
    [Arguments("h9", null, 6)]
    [Arguments("hx", "4", 2)]
    public async Task HeadingLevelIsBounded(string tag, string? value, int expected) =>
        await Assert.That(BbCodeTags.HeadingLevel(tag, value)).IsEqualTo(expected);

    /// <summary>Each heading level is smaller than the one before.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task HeadingFontSizeFallsWithLevel()
    {
        await Assert.That(BbCodeTags.HeadingFontSize(1)).IsEqualTo(FirstHeadingSize);
        await Assert.That(BbCodeTags.HeadingFontSize(ThirdLevel)).IsEqualTo(ThirdHeadingSize);
    }

    /// <summary>A rating is rounded to whole stars and held inside its maximum.</summary>
    /// <param name="value">The rating text.</param>
    /// <param name="maximum">The maximum text.</param>
    /// <param name="description">The description.</param>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    [Arguments("2.5", null, "Rating 2.5 out of 5")]
    [Arguments("20", "20", "Rating 10 out of 10")]
    [Arguments("-1", "0", "Rating 0 out of 1")]
    [Arguments("NaN", "x", "Rating 0 out of 5")]
    [Arguments(null, "3", "Rating 0 out of 3")]
    public async Task RatingIsBounded(string? value, string? maximum, string description) =>
        await Assert.That(BbCodeTags.Rating(value, maximum).Description).IsEqualTo(description);

    /// <summary>Half a star rounds up.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task RatingDrawsStars() =>
        await Assert.That(BbCodeTags.Rating("1.5", "3").Stars).IsEqualTo("\u2605\u2605\u2606 1.5/3");

    /// <summary>Checks only a command link has a parameter.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CommandParameter_IsTheTextAfterTheScheme()
    {
        await Assert.That(BbCodeTags.CommandParameter(new("cmd:save"))).IsEqualTo("save");
        await Assert.That(BbCodeTags.CommandParameter(new("cmd:"))).IsEqualTo(string.Empty);
        await Assert.That(BbCodeTags.CommandParameter(new("https://example.test/"))).IsNull();
    }

    /// <summary>Checks which links may leave the application.</summary>
    /// <param name="address">The address.</param>
    /// <param name="expected">Whether it may be opened.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("http://example.test/", true)]
    [Arguments("https://example.test/", true)]
    [Arguments("mailto:someone@example.test", true)]
    [Arguments("cmd:save", false)]
    [Arguments("ftp://example.test/", false)]
    public async Task IsExternalLink_AllowsWebAndMail(string address, bool expected) =>
        await Assert.That(BbCodeTags.IsExternalLink(new(address))).IsEqualTo(expected);
}
