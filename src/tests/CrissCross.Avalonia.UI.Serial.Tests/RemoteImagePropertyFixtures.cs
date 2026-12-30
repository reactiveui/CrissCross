// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the remote image tests share.</summary>
internal static class RemoteImagePropertyFixtures
{
    /// <summary>The number of documents sampled.</summary>
    internal const int Samples = 40;

    /// <summary>The number of addresses to choose from.</summary>
    internal const int Addresses = 4;

    /// <summary>The dots to the inch of the images.</summary>
    internal const double Dots = 96;

    /// <summary>Makes a blank bitmap.</summary>
    /// <param name="width">Its width.</param>
    /// <param name="height">Its height.</param>
    /// <returns>The bitmap.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static WriteableBitmap Bitmap(int width, int height) => new(new(width, height), new(Dots, Dots), PixelFormat.Bgra8888, AlphaFormat.Premul);

    /// <summary>Determines whether a presenter holds a drawn image.</summary>
    /// <param name="presenter">The presenter.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    internal static bool Draws(FormattedTextPresenter presenter)
    {
        foreach (var inline in presenter.Inlines!)
        {
            if (inline is global::Avalonia.Controls.Documents.InlineUIContainer { Child: global::Avalonia.Controls.Image { Source: not null } })
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Shows a series of documents and counts what the loader is asked for.</summary>
    /// <param name="versions">The addresses each version of the document shows.</param>
    /// <param name="fails">Whether the loader finds nothing.</param>
    /// <returns><see langword="true"/> when each address is asked for once while it stays.</returns>
    internal static bool AsksOnce(int[][] versions, bool fails)
    {
        using var bitmap = Bitmap(1, 1);
        List<string> asked = [];
        IImage? Load(Uri address)
        {
            asked.Add(address.AbsoluteUri);
            return fails ? null : bitmap;
        }

        var document = new FlowDocument();
        var presenter = new FormattedTextPresenter { IsRemoteImageLoadingEnabled = true, RemoteImageLoader = Load, Document = document };
        HashSet<int> held = [];
        List<string> expected = [];
        foreach (var version in versions)
        {
            var html = new System.Text.StringBuilder("<p>text</p><table><tr><td>x</td></tr></table>");
            foreach (var number in version)
            {
                _ = html.Append("<p><img src=\"https://example.com/").Append(number).Append(".png\"></p>");
            }

            document.SetText(html.ToString());
            presenter.UpdateInlines();
            presenter.UpdateInlines();
            foreach (var number in version)
            {
                if (held.Add(number))
                {
                    expected.Add($"https://example.com/{number}.png");
                }
            }

            held.IntersectWith(version);
        }

        return asked.SequenceEqual(expected);
    }
}
