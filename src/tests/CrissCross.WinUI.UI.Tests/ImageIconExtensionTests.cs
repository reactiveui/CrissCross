// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Markup;
using ImageIcon = Microsoft.UI.Xaml.Controls.ImageIcon;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Markup;
using ImageIcon = Microsoft.UI.Xaml.Controls.ImageIcon;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>ImageIconExtension</c>.</summary>
public sealed class ImageIconExtensionTests
{
    /// <summary>The extension makes the icon that markup asks for.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task MarkupExtensions_ProvideTheirValue()
    {
        const double size = 24D;
        var image = (ImageIcon)new Images(null!) { Width = size }.Make();
        var bare = (ImageIcon)new Images().Make();
        var seen = ($"{image.Width} {bare.Height}");

        await Assert.That(seen).IsEqualTo("24 16");
    }

    /// <summary>An image icon extension that the test can call.</summary>
    private sealed class Images : ImageIconExtension
    {
        /// <summary>Initializes a new instance of the <see cref="Images"/> class.</summary>
        internal Images()
        {
        }

        /// <summary>Initializes a new instance of the <see cref="Images"/> class.</summary>
        /// <param name="source">The image.</param>
        internal Images(Microsoft.UI.Xaml.Media.ImageSource source)
            : base(source)
        {
        }

        /// <summary>Makes the value.</summary>
        /// <returns>The value.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal object Make() => ProvideValue();
    }
}
