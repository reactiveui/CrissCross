// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;

#if REACTIVE_SHIM
using CsCheck;
using Photo = System.Windows.Controls.Image;
using Ui = CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CsCheck;
using Photo = System.Windows.Controls.Image;
using Ui = CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>Icons</c>.</summary>
public sealed class IconsPropertyTests
{
    /// <summary>The largest number of values in one sample.</summary>
    internal const int Most = 6;

    /// <summary>Verifies each icon builds the child it draws.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Icons_BuildTheirChild()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.String[Gen.Char.AlphaNumeric, 1, Most].Sample(
                static glyph =>
                {
                    var font = new ProbeFontIcon { Glyph = glyph };
                    var image = new ProbeImageIcon();
                    var source = new ProbeSourceElement { IconSource = new Ui.SymbolIconSource() };
                    var text = font.Build();
                    var picture = image.Build();

                    // An icon source element only describes an icon, so it refuses to draw one itself.
                    var refused = false;
                    try
                    {
                        _ = source.Build();
                    }
                    catch (InvalidOperationException)
                    {
                        refused = true;
                    }

                    return ReferenceEquals(text, font.Text) && ReferenceEquals(picture, image.Picture) && refused;
                },
                iter: 10,
                threads: 1);
            return true;
        }
    }

    /// <summary>A font icon.</summary>
    [DebuggerDisplay("ProbeFontIcon: {Glyph}")]
    private sealed class ProbeFontIcon : Ui.FontIcon
    {
        /// <summary>Gets the text block.</summary>
        internal TextBlock? Text => TextBlock;

        /// <summary>Builds the child.</summary>
        /// <returns>The child.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal UIElement Build() => InitializeChildren();
    }

    /// <summary>An image icon.</summary>
    [DebuggerDisplay("ProbeImageIcon")]
    private sealed class ProbeImageIcon : Ui.ImageIcon
    {
        /// <summary>Gets the image.</summary>
        internal Photo? Picture => Image;

        /// <summary>Builds the child.</summary>
        /// <returns>The child.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal UIElement Build() => InitializeChildren();
    }

    /// <summary>An icon source element.</summary>
    [DebuggerDisplay("ProbeSourceElement")]
    private sealed class ProbeSourceElement : Ui.IconSourceElement
    {
        /// <summary>Builds the child.</summary>
        /// <returns>The child.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal UIElement Build() => InitializeChildren();
    }
}
