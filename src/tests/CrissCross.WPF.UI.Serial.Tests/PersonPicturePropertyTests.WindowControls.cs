// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Interop;
using System.Windows.Media;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>PersonPicture</c>.</summary>
public sealed partial class PersonPicturePropertyTests
{
    /// <summary>Verifies a person picture announces itself and can be released.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PersonPicture_DescribesItself()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[-2, 200], Gen.Bool, Gen.String[Gen.Char.AlphaNumeric, 0, 5], Drawn.Of).Sample(
                static (badge, group, name) =>
                {
                    using var picture = new ProbePicture { DisplayName = name, IsGroup = group, BadgeNumber = badge };
                    var peer = picture.Peer();
                    picture.OnApplyTemplate();

                    // A picture with every value left at its default is only named once its template is applied.
                    var announced = System.Windows.Automation.AutomationProperties.GetName(picture);
                    picture.BadgeText = "new";
                    picture.BadgeGlyph = "g";
                    picture.BadgeNumber = 0;
                    picture.BadgeImageSource = new DrawingImage();
                    picture.ProfilePicture = new DrawingImage();
                    var photo = picture.TemplateSettings.ActualImageBrush?.ImageSource;
                    picture.ProfilePicture = null!;
                    return peer.GetClassName() == nameof(PersonPicture)
                        && peer.GetAutomationControlType() == AutomationControlType.Text
                        && !string.IsNullOrEmpty(announced)
                        && photo is not null && picture.TemplateSettings.ActualImageBrush is null;
                },
                iter: 30,
                threads: 1);
            var last = new ProbePicture();
            last.RaiseEvent(new(FrameworkElement.UnloadedEvent));
            last.Release(false);
            last.Dispose();
            return true;
        }
    }

    /// <summary>A person picture that lets the tests reach its protected members.</summary>
    [DebuggerDisplay("ProbePicture: {DisplayName}")]
    private sealed class ProbePicture : PersonPicture
    {
        /// <summary>Creates the automation peer.</summary>
        /// <returns>The peer.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal AutomationPeer Peer() => OnCreateAutomationPeer();

        /// <summary>Releases the picture.</summary>
        /// <param name="disposing">True to release managed resources.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Release(bool disposing) => Dispose(disposing);
    }
}
