// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Controls.BBCode;
using CrissCross.Reactive.WinUI.UI.Controls.Decoding;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Controls.BBCode;
using CrissCross.WinUI.UI.Controls.Decoding;
#endif

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the defaults of <see cref="ControlResourceLimits"/> and the code that obeys them.</summary>
public sealed class ControlResourceLimitsTests
{
    /// <summary>The same defaults as the WPF controls have.</summary>
    /// <returns>A task.</returns>
    [Test]
    public async Task Constructor_UsesTheDocumentedDefaults()
    {
        const long Pixels = 16_777_216;
        const long Download = 33_554_432;
        const long Cache = 268_435_456;
        const int TagLength = 2048;
        const int Depth = 32;
        const int Queued = 50;
        const int History = 32;
        const int GaugeTicks = 10_000;
        const long SettingsFile = 4_194_304;
        var limits = new ControlResourceLimits();

        await Assert.That(limits.MaximumAnimationPixels).IsEqualTo(Pixels);
        await Assert.That(limits.MaximumImagePixels).IsEqualTo(Pixels);
        await Assert.That(limits.MaximumImageBytes).IsEqualTo(Download);
        await Assert.That(limits.MaximumDownloadBytes).IsEqualTo(Download);
        await Assert.That(limits.MaximumFrameCacheBytes).IsEqualTo(Cache);
        await Assert.That(limits.MaximumDownloadCacheBytes).IsEqualTo(Cache);
        await Assert.That(limits.MaximumTagLength).IsEqualTo(TagLength);
        await Assert.That(limits.MaximumNestingDepth).IsEqualTo(Depth);
        await Assert.That(limits.MaximumQueuedMessages).IsEqualTo(Queued);
        await Assert.That(limits.MaximumNavigationHistory).IsEqualTo(History);
        await Assert.That(limits.MaximumGaugeTicks).IsEqualTo(GaugeTicks);
        await Assert.That(limits.MaximumSettingsFileBytes).IsEqualTo(SettingsFile);
    }

    /// <summary>A limit of zero or less is refused.</summary>
    /// <returns>A task.</returns>
    [Test]
    public async Task Limits_MustBePositive()
    {
        await Assert.That(static () => new ControlResourceLimits { MaximumImagePixels = 0 }).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => new ControlResourceLimits { MaximumGaugeTicks = -1 }).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => ControlResourceLimits.Default = null!).Throws<ArgumentNullException>();
    }

    /// <summary>A tag longer than the limit is left as text.</summary>
    /// <returns>A task.</returns>
    [Test]
    public async Task Parser_ReadsATagUpToTheLengthLimit()
    {
        const string Tag = "[color=red]";
        const string Markup = $"{Tag}x[/color]";

        var within = new BbCodeParser(Markup, new() { MaximumTagLength = Tag.Length }).Parse();
        var past = new BbCodeParser(Markup, new() { MaximumTagLength = Tag.Length - 1 }).Parse();

        await Assert.That(within.GetText()).IsEqualTo("x");
        await Assert.That(past.GetText()).IsEqualTo(Markup);
    }

    /// <summary>A tag deeper than the limit is left as text.</summary>
    /// <returns>A task.</returns>
    [Test]
    public async Task Parser_ReadsTagsUpToTheDepthLimit()
    {
        const string Markup = "[b][i]x[/i][/b]";

        const int Levels = 2;

        var within = new BbCodeParser(Markup, new() { MaximumNestingDepth = Levels }).Parse();
        var past = new BbCodeParser(Markup, new() { MaximumNestingDepth = 1 }).Parse();

        await Assert.That(within.GetText()).IsEqualTo("x");
        await Assert.That(past.GetText()).IsEqualTo("[i]x[/i]");
    }

    /// <summary>Only application files load by default, and web addresses only when allowed.</summary>
    /// <param name="address">The address of the picture.</param>
    /// <param name="allowRemote">Whether web pictures are allowed.</param>
    /// <param name="expected">The expected origin, by name.</param>
    /// <returns>A task.</returns>
    [Test]
    [Arguments("ms-appx:///Assets/a.png", false, "Resource")]
    [Arguments("https://example.com/a.png", false, "Refused")]
    [Arguments("https://example.com/a.png", true, "Remote")]
    [Arguments("http://example.com/a.png", true, "Remote")]
    [Arguments("ftp://example.com/a.png", true, "Refused")]
    public async Task ImagePolicy_DownloadsOnlyWhenAllowed(string address, bool allowRemote, string expected) =>
        await Assert.That(BbImagePolicy.Classify(new(address), allowRemote).ToString()).IsEqualTo(expected);

    /// <summary>A tag without a usable address loads nothing.</summary>
    /// <returns>A task.</returns>
    [Test]
    public async Task ImagePolicy_RefusesAMissingAddress() =>
        await Assert.That(BbImagePolicy.Classify(null, true).ToString()).IsEqualTo("Refused");

    /// <summary>The size in the header is checked before the pixels are allocated.</summary>
    /// <returns>A task.</returns>
    [Test]
    public async Task FrameRenderer_RefusesAnImageAboveThePixelLimit()
    {
        const int Width = 8;
        await using var stream = new GifDrawingBuilder("........").Frame("00000000").ToStream();
        var metadata = await GifDataStream.ReadAsync(stream);

        await Assert.That(() => new GifFrameRenderer(metadata, stream, false, new() { MaximumAnimationPixels = Width - 1 }))
            .Throws<InvalidDataException>();
        await Assert.That(new GifFrameRenderer(metadata, stream, false, new() { MaximumAnimationPixels = Width }).Width)
            .IsEqualTo(Width);
    }

    /// <summary>A forgotten host releases what keeps it alive, once.</summary>
    /// <returns>A task.</returns>
    [Test]
    public async Task HandlerList_ReleasesTheHostsThatItForgets()
    {
        const int Hosts = 2;
        var handlers = new HandlerList<string>();
        var first = new object();
        var second = new object();
        List<object> released = [];
        _ = handlers.Set(first, "first");
        _ = handlers.Set(second, "second");
        handlers.SetRelease(first, () => released.Add(first));
        handlers.SetRelease(second, () => released.Add(second));

        handlers.RemoveWhere(first, ReferenceEquals);
        handlers.Remove(first);
        handlers.Remove(second);

        await Assert.That(released.Count).IsEqualTo(Hosts);
        await Assert.That(handlers.Current).IsNull();
    }

    /// <summary>The resource limits accept only positive numbers.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ResourceLimits_RefuseNumbersThatAreNotPositive()
    {
        await Assert.That(static () => ControlResourceLimits.Default with { MaximumImageBytes = 0 }).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => ControlResourceLimits.Default with { MaximumTagLength = 0 }).Throws<ArgumentOutOfRangeException>();
        await Assert.That(static () => ControlResourceLimits.Default = null!).Throws<ArgumentNullException>();
    }
}
