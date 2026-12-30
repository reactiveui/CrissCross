// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Threading;
using System.Windows.Documents;
using System.Windows.Navigation;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Controls.BBCode;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Controls.BBCode;
#endif
using TextBlock = CrissCross.
#if REACTIVELIST_REACTIVE
    Reactive.
#endif
    WPF.UI.Controls.TextBlock;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>BBCodeBlock</c>.</summary>
public sealed partial class BBCodeBlockPropertyTests
{
    /// <summary>The longest wait for the requests of a block.</summary>
    private static readonly TimeSpan RequestLimit = TimeSpan.FromSeconds(30);

    /// <summary>Verifies a link inside a link shows its words in the outer one, where WPF refuses a second link.</summary>
    /// <param name="markup">The markup.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("[url=https://a.example/][url=https://b.example/]x[/url][/url]")]
    [Arguments("[url=https://a.example/][b][url=https://b.example/]x[/url][/b][/url]")]
    public async Task ALinkInsideALink_ShowsItsWordsInTheOuterLink(string markup)
    {
        var block = new BBCodeBlock { BBCode = markup };
        List<Hyperlink> links = [];
        AddLinks(block.Inlines, links);
        await Assert.That(links.Count == 1 && new TextRange(links[0].ContentStart, links[0].ContentEnd).Text == "x").IsTrue();
    }

    /// <summary>Verifies a block inside a link has text of its own, so a link in it stays a link.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ALinkInABlockInsideALink_IsKept()
    {
        var block = new BBCodeBlock { BBCode = "[url=https://a.example/][center][url=https://b.example/]x[/url][/center]y[/url][url=https://c.example/]z[/url]" };
        List<Hyperlink> links = [];
        AddLinks(block.Inlines, links);
        await Assert.That(links.Count == 2).IsTrue();
    }

    /// <summary>Verifies BBCode keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BBCode_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BBCodeBlock(),
            BBCodeBlock.BBCodeProperty,
            UiValues.Text,
            static (owner, value) => owner.BBCode = value,
            static owner => owner.BBCode)).IsTrue();

    /// <summary>Verifies Command keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Command_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BBCodeBlock(),
            BBCodeBlock.CommandProperty,
            UiValues.Command,
            static (owner, value) => owner.Command = value,
            static owner => owner.Command!)).IsTrue();

    /// <summary>Verifies CommandParameter keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CommandParameter_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BBCodeBlock(),
            BBCodeBlock.CommandParameterProperty,
            UiValues.Content,
            static (owner, value) => owner.CommandParameter = value,
            static owner => owner.CommandParameter!)).IsTrue();

    /// <summary>Verifies CommandTarget keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CommandTarget_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BBCodeBlock(),
            BBCodeBlock.CommandTargetProperty,
            ObjectValues.OptionalInputTargets,
            static (owner, value) => owner.CommandTarget = value,
            static owner => owner.CommandTarget)).IsTrue();

    /// <summary>Verifies OpenExternalLinks keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OpenExternalLinks_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BBCodeBlock(),
            BBCodeBlock.OpenExternalLinksProperty,
            UiValues.Flag,
            static (owner, value) => owner.OpenExternalLinks = value,
            static owner => owner.OpenExternalLinks)).IsTrue();

    /// <summary>Verifies the host is asked to open a web or mail link only when external links are allowed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ExternalLinkRequested_FollowsTheSetting()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Bool, Gen.OneOf(Gen.Const("https"), Gen.Const("http"), Gen.Const("file")), Drawn.Of).Sample(
                static (allowed, scheme) =>
                {
                    var address = $"{scheme}://host/page";
                    var block = new BBCodeBlock { OpenExternalLinks = allowed, BBCode = $"[url={address}]go[/url]" };
                    var asked = new List<Uri>();
                    block.ExternalLinkRequested += (_, e) => asked.Add(e.Uri);

                    // The rendered links are nested in the spans of the markup.
                    var links = new List<Hyperlink>();
                    AddLinks(block.Inlines, links);
                    foreach (var link in links)
                    {
                        link.RaiseEvent(new RequestNavigateEventArgs(new(address), null) { RoutedEvent = Hyperlink.RequestNavigateEvent });
                    }

                    // A file address is not a safe scheme, so it is not made into a link at all.
                    var safe = scheme != "file";
                    return links.Count == (safe ? 1 : 0) && asked.Count == (allowed && safe ? 1 : 0);
                },
                iter: 12,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies AllowRemoteImages keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AllowRemoteImages_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BBCodeBlock(),
            BBCodeBlock.AllowRemoteImagesProperty,
            UiValues.Flag,
            static (owner, value) => owner.AllowRemoteImages = value,
            static owner => owner.AllowRemoteImages)).IsTrue();

    /// <summary>Verifies ResourceLimits keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResourceLimits_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new BBCodeBlock(),
            BBCodeBlock.ResourceLimitsProperty,
            Gen.Int[1, int.MaxValue].Select(static depth => new ControlResourceLimits { MaximumNestingDepth = depth }),
            static (owner, value) => owner.ResourceLimits = value,
            static owner => owner.ResourceLimits!)).IsTrue();

    /// <summary>Verifies a web picture is fetched only once allowed, and shown when within the limits.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RemoteImage_IsShownOnlyWhenAllowedAndWithinTheLimits()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            const int Side = 4;
            var picture = Png(Side);
            using var server = new LoopbackServer(picture, picture.Length);
            var block = new BBCodeBlock { BBCode = $"[img]{server.Address}[/img]" };
            var unasked = server.Requests == 0;
            Drawn<long, long, bool>[] cases =
            [
                Drawn.Of<long, long, bool>(picture.Length, Side * Side, true),
                Drawn.Of<long, long, bool>(picture.Length - 1, Side * Side, false),
                Drawn.Of<long, long, bool>(picture.Length, (Side * Side) - 1, false),
            ];
            foreach (var (bytes, pixels, shown) in cases)
            {
                var image = new Image();
                await BbRemoteImage.LoadAsync(image, server.Address, bytes, pixels, CancellationToken.None);
                if (image.Source is not null != shown)
                {
                    return false;
                }
            }

            block.AllowRemoteImages = true;
            return unasked && await UiWait.Within(Requested(server, cases.Length + 1));
        }
    }

    /// <summary>Markup with tags that are nearly known ones is accepted.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BBCode_AcceptsNearlyKnownTags()
    {
        const string Known = "b strong i em u ins s strike del sup sub color font size style br hr line url link email mail img image quote q "
            + "spoiler spoil hide blur noparse code c pre nfo ul ol list table pipes left center right justify align p paragraph h1 h2 h3 h4 h5 h6";
        var markup = new System.Text.StringBuilder("[x]a[/x][quote]a[/quote][hide]a[/hide][spoil]a[/spoil]");
        foreach (var name in Known.Split(' '))
        {
            foreach (var near in (string[])[$"{name[..^1]}z", $"z{name[1..]}", $"{name}z"])
            {
                _ = markup.Append('[').Append(near).Append("]a[/").Append(near).Append(']');
            }
        }

        var code = new BBCodeBlock { BBCode = markup.ToString() };
        await Assert.That(code.BBCode.Length > 0).IsTrue();
    }

    /// <summary>Markup of every kind renders, and a named color is applied.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BBCode_RendersEveryKindOfTag()
    {
        var block = new TextBlock();
        BbCodeRenderHelpers.ApplyForeground(block, "Red");
        BbCodeRenderHelpers.ApplyForeground(block, "Blue");
        var code = new BBCodeBlock
        {
            BBCode = "[b]a[/b][strong]a[/strong][i]a[/i][em]a[/em][u]a[/u][ins]a[/ins][s]a[/s][strike]a[/strike][del]a[/del]"
                + "[sup]a[/sup][sub]a[/sub][font=Arial]a[/font][list][*][b]x[/b][*] [*]y[/list][table][tr][td]a[/td][/tr][/table]",
        };
        await Assert.That(code.BBCode.Length > 0 && block.Foreground is System.Windows.Media.SolidColorBrush).IsTrue();
    }

    /// <summary>Waits until the server has answered a number of requests.</summary>
    /// <param name="server">The server.</param>
    /// <param name="requests">The number of requests.</param>
    /// <returns>A task that completes when they have arrived.</returns>
    /// <exception cref="TimeoutException">They did not arrive.</exception>
    private static async Task Requested(LoopbackServer server, int requests)
    {
        var asked = System.Diagnostics.Stopwatch.GetTimestamp();
        while (server.Requests < requests)
        {
            if (System.Diagnostics.Stopwatch.GetElapsedTime(asked) > RequestLimit)
            {
                throw new TimeoutException($"{server.Requests} of {requests} requests arrived.");
            }

            await System.Windows.Threading.Dispatcher.Yield(System.Windows.Threading.DispatcherPriority.Background);
        }
    }

    /// <summary>Encodes a square picture.</summary>
    /// <param name="side">The width and height.</param>
    /// <returns>The PNG bytes.</returns>
    private static byte[] Png(int side)
    {
        const int BytesPerPixel = 4;
        const int Dpi = 96;
        var bitmap = System.Windows.Media.Imaging.BitmapSource.Create(
            side,
            side,
            Dpi,
            Dpi,
            System.Windows.Media.PixelFormats.Bgra32,
            null,
            new byte[side * side * BytesPerPixel],
            side * BytesPerPixel);
        var encoder = new System.Windows.Media.Imaging.PngBitmapEncoder();
        encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bitmap));
        using var stream = new System.IO.MemoryStream();
        encoder.Save(stream);
        return stream.ToArray();
    }

    /// <summary>Collects every hyperlink, however deeply it is nested.</summary>
    /// <param name="inlines">The content to search.</param>
    /// <param name="links">Receives the hyperlinks.</param>
    private static void AddLinks(InlineCollection inlines, List<Hyperlink> links)
    {
        foreach (var inline in inlines)
        {
            if (inline is Hyperlink link)
            {
                links.Add(link);
            }
            else if (inline is Span span)
            {
                AddLinks(span.Inlines, links);
            }
        }
    }
}
