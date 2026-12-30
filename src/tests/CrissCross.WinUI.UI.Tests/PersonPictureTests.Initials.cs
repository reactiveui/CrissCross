// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Button = Microsoft.UI.Xaml.Controls.Button;
using InfoBar = CrissCross.Reactive.WinUI.UI.Controls.InfoBar;
using NumberBox = CrissCross.Reactive.WinUI.UI.Controls.NumberBox;
using PersonPicture = CrissCross.Reactive.WinUI.UI.Controls.PersonPicture;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using Button = Microsoft.UI.Xaml.Controls.Button;
using InfoBar = CrissCross.WinUI.UI.Controls.InfoBar;
using NumberBox = CrissCross.WinUI.UI.Controls.NumberBox;
using PersonPicture = CrissCross.WinUI.UI.Controls.PersonPicture;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>PersonPicture</c>.</summary>
public sealed partial class PersonPictureTests
{
    /// <summary>Set initials win over the display name, which is used again when they are removed.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task PersonPicture_SetInitials_WinOverTheName()
    {
        var shown = string.Empty;
        using var picture = new Controls.PersonPicture { DisplayName = "Ada Lovelace", Initials = "X" };
        picture.DisplayName = "Grace Hopper";
        var set = picture.TemplateSettings.ActualInitials;
        picture.Initials = string.Empty;
        shown = $"{set} {picture.TemplateSettings.ActualInitials}";

        await Assert.That(shown).IsEqualTo("X GH");
    }
}
