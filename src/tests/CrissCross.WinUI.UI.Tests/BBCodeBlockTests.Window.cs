// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <see cref="BBCodeBlock"/> while it is shown.</summary>
public sealed class BBCodeBlockTests
{
    /// <summary>The narrow width that the block is laid out in.</summary>
    private const double Narrow = 200D;

    /// <summary>The line height that the block is given.</summary>
    private const double Line = 20D;

    /// <summary>The most lines that the block is given.</summary>
    private const int MostLines = 100;

    /// <summary>The font size that the block is given.</summary>
    private const double Size = 15D;

    /// <summary>A document that uses each block tag and each inline tag.</summary>
    private const string Document =
        "[b]b[/b][i]i[/i][u]u[/u][s]s[/s][sup]1[/sup][sub]2[/sub][color=red]c[/color][color=nonsense]c[/color][font=Arial]f[/font]"
        + "[size=20]s[/size][size=x]s[/size][style size=14 color=blue font=Arial]t[/style][br][noparse][b]n[/b][/noparse]"
        + "[url=https://example.com/a]link[/url][url]https://example.com/b[/url][email]a@example.com[/email]"
        + "[url=https://example.com/block][quote]inside[/quote][/url][li]loose[/li][unknown]u[/unknown]"
        + "[hr][line]"
        + "[img]https://example.com/a.png[/img][image width=10 height=12 alt=Caption]ms-appx:///a.png[/image][img]file:///a.png[/img]"
        + "[quote=Author]quoted[/quote][q]plain[/q]"
        + "[spoiler=Name]hidden[/spoiler][hide]hidden[/hide]"
        + "[blur=red]blurred [blur]twice [url=https://example.com/c]link[/url][/blur][/blur]"
        + "[code=cs]var a;[/code][pre]text[/pre]"
        + "[ul][*]one[*]two[/ul][ol][li]one[/li][li]two[/li][/ol][list=a][*]one[/list]"
        + "[table][tr][th]head[/th][th]head[/th][/tr][tr][td]cell[/td][/tr][/table][pipes]a|b\nc|d[/pipes]"
        + "[left]l[/left][center]c[/center][right]r[/right][justify]j[/justify][align=center]a[/align]"
        + "[p]paragraph[/p][h1]1[/h1][h6]6[/h6][heading=2]two[/heading]"
        + "[rating=3]five[/rating][rate]2/10[/rate]"
        + "[youtube]abc[/youtube][video]https://example.com/v[/video][bbvideo=javascript:x]x[/bbvideo][gvideo]123[/gvideo]";

    /// <summary>A document with every tag is shown, resized and rendered again when its settings change.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Document_IsShownAndFollowsTheSettings()
    {
        var seen = string.Empty;
        var block = new BBCodeBlock { BBCode = Document };
        await TestWindow.Show(block, () =>
        {
            block.UpdateLayout();
            var shown = block.Inlines.Count;
            block.Width = Narrow;
            block.UpdateLayout();
            block.TextWrapping = Microsoft.UI.Xaml.TextWrapping.Wrap;
            block.TextTrimming = Microsoft.UI.Xaml.TextTrimming.CharacterEllipsis;
            block.TextAlignment = Microsoft.UI.Xaml.TextAlignment.Center;
            block.TextDecorations = Windows.UI.Text.TextDecorations.Underline;
            block.LineHeight = Line;
            block.LineStackingStrategy = Microsoft.UI.Xaml.LineStackingStrategy.BlockLineHeight;
            block.MaxLines = MostLines;
            block.IsTextSelectionEnabled = true;
            block.FontSize = Size;
            block.FontFamily = new("Arial");
            block.LinkForeground = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.Green);
            block.AllowRemoteImages = true;
            block.AllowRemoteImages = false;
            block.ResourceLimits = ControlResourceLimits.Default;
            block.BBCode = Document;
            block.UpdateLayout();
            var again = block.Inlines.Count;
            block.BBCode = string.Empty;
            seen = $"{shown} {again} {block.Inlines.Count}";
        });

        await Assert.That(seen).IsEqualTo("1 1 0");
    }

    /// <summary>A command link runs the command, and a web link is offered to the handlers first.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Follow_RunsTheCommandOrAsksTheHandlers()
    {
        List<string> heard = [];
        var block = new BBCodeBlock();
        block.Follow(new("cmd:first"));
        block.Command = new Recorder(heard, false);
        block.Follow(new("cmd:refused"));
        block.Command = new Recorder(heard, true);
        block.Follow(new("cmd:second"));
        block.ExternalLinkRequested += (_, args) =>
        {
            heard.Add(args.Uri.Host);
            args.Handled = true;
        };
        block.OpenExternalLinks = false;
        block.Follow(new("https://closed.example"));
        block.OpenExternalLinks = true;
        block.Follow(new("https://open.example"));
        var seen = ($"{string.Join(" ", heard)} {block.CommandParameter}");

        await Assert.That(seen).IsEqualTo("second open.example second");
    }

    /// <summary>A command that records its runs.</summary>
    /// <param name="heard">The record.</param>
    /// <param name="canRun">Whether it can run.</param>
    private sealed class Recorder(List<string> heard, bool canRun) : ICommand
    {
        /// <inheritdoc />
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => canRun;

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Execute(object? parameter) => heard.Add($"{parameter}");
    }
}
