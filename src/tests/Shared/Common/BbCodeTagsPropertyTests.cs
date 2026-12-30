// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Globalization;
using CrissCross.ControlRules;
using CsCheck;

namespace CrissCross.ControlRules.Tests;

/// <summary>Property tests for <see cref="BbCodeTags"/>.</summary>
public sealed class BbCodeTagsPropertyTests
{
    /// <summary>The number of heading levels.</summary>
    private const int HeadingLevels = 6;

    /// <summary>The size of the smallest heading.</summary>
    private const double SmallestHeading = 17D;

    /// <summary>The size of the largest heading.</summary>
    private const double LargestHeading = 32D;

    /// <summary>The most stars a rating draws.</summary>
    private const int MostStars = 10;

    /// <summary>The tag names the rules tell apart.</summary>
    private static readonly string[] Tags = ["url", "email", "mail", "youtube", "gvideo", "ol", "ul", "align", "center", "right", "h1", "h9", "heading"];

    /// <summary>A mail address has the scheme after the rule, and applying it again changes nothing.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task LinkAddressIsStable() =>
        await Assert.That(static () => Gen.Select(Gen.OneOf(Tags), Gen.String, Drawn.Of).Sample(static (tag, address) =>
        {
            var once = BbCodeTags.LinkAddress(tag, address);
            return BbCodeTags.LinkAddress(tag, once) == once && once.EndsWith(address, StringComparison.Ordinal);
        })).ThrowsNothing();

    /// <summary>A followed address always has an allowed scheme.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task TryCreateAllowedUriNeverAllowsOtherSchemes() =>
        await Assert.That(static () => Gen.String.Sample(static value =>
            !BbCodeTags.TryCreateAllowedUri(value, out var uri) || uri.Scheme is "http" or "https" or "mailto" or "cmd")).ThrowsNothing();

    /// <summary>A media address always contains the identifier.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task MediaAddressKeepsIdentifier() =>
        await Assert.That(static () => Gen.Select(Gen.OneOf(Tags), Gen.String, Drawn.Of).Sample(static (tag, value) =>
            BbCodeTags.MediaAddress(tag, value).Contains(value, StringComparison.Ordinal))).ThrowsNothing();

    /// <summary>A list that is not ordered keeps its own style.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task ListStyleKeepsValue() =>
        await Assert.That(static () => Gen.String.Sample(static value => BbCodeTags.ListStyle("list", value) == value)).ThrowsNothing();

    /// <summary>The alignment does not depend on letter case.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task AlignmentIgnoresCase() =>
        await Assert.That(static () => Gen.OneOf("left", "center", "right", "justify", "none").Sample(static value =>
            BbCodeTags.Alignment("align", value) == BbCodeTags.Alignment("align", value.ToUpperInvariant()))).ThrowsNothing();

    /// <summary>Every heading has a level from one to six and a size that falls with it.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task HeadingLevelAlwaysHasSize() =>
        await Assert.That(static () => Gen.Select(Gen.OneOf(Tags), Gen.Int, Drawn.Of).Sample(static (tag, value) =>
        {
            var level = BbCodeTags.HeadingLevel(tag, $"{value}");
            var size = BbCodeTags.HeadingFontSize(level);
            return level is >= 1 and <= HeadingLevels && size is >= SmallestHeading and <= LargestHeading;
        })).ThrowsNothing();

    /// <summary>A rating always draws as many stars as its maximum.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    [Cultures("en-US", "sv-SE", "de-DE")]
    public async Task RatingDrawsMaximumStars() =>
        await Assert.That(static () => Gen.Select(Gen.Double, Gen.Int[-20, 20], Drawn.Of).Sample(static (value, maximum) =>
        {
            var stars = BbCodeTags.Rating(value.ToString(CultureInfo.InvariantCulture), maximum.ToString(CultureInfo.InvariantCulture)).Stars;
            return stars.IndexOf(' ', StringComparison.Ordinal) == Math.Clamp(maximum, 1, MostStars);
        })).ThrowsNothing();

    /// <summary>A command link gives back the word it was made with and is never external.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task CommandParameterReadsBack() =>
        await Assert.That(static () => Gen.Char['a', 'z'].Array[1, 12].Sample(static characters =>
        {
            var word = new string(characters);
            var uri = new Uri($"cmd:{word}");
            return BbCodeTags.CommandParameter(uri) == word && !BbCodeTags.IsExternalLink(uri);
        })).ThrowsNothing();

    /// <summary>A web link is external and runs no command.</summary>
    /// <returns>A task that represents the asynchronous test.</returns>
    [Test]
    public async Task IsExternalLinkForWebAddresses() =>
        await Assert.That(static () => Gen.Char['a', 'z'].Array[1, 12].Sample(static characters =>
        {
            var uri = new Uri($"https://{new string(characters)}.test/");
            return BbCodeTags.IsExternalLink(uri) && BbCodeTags.CommandParameter(uri) is null;
        })).ThrowsNothing();
}
