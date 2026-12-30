// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Markup;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Markup;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>ImageIconExtension</c>.</summary>
public sealed class ImageIconExtensionPropertyTests
{
    /// <summary>The largest generated font size.</summary>
    private const int Largest = 80;

    /// <summary>The default size of an image icon.</summary>
    private const double ImageSize = 16D;

    /// <summary>Verifies the image icon extension builds an icon of the requested size.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ImageIconExtension_ProvidesAnIcon()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[1, Largest], Gen.Int[1, Largest], Drawn.Of).Sample(
                static (width, height) =>
                {
                    var source = new DrawingImage();
                    var extension = new ImageIconExtension(source);
                    var defaults = DoubleComparison.AreClose(extension.Width, ImageSize)
                        && DoubleComparison.AreClose(extension.Height, ImageSize);
                    extension.Width = width;
                    extension.Height = height;
                    var icon = (ImageIcon)extension.ProvideValue(null!);
                    return defaults && ReferenceEquals(extension.Source, source) && ReferenceEquals(icon.Source, source)
                        && DoubleComparison.AreClose(icon.Width, width) && DoubleComparison.AreClose(icon.Height, height);
                },
                iter: 30,
                threads: 1);
            return true;
        }
    }
}
