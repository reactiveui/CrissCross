// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>PersonPicture</c>.</summary>
public sealed partial class PersonPictureTests
{
    /// <summary>Verifies PersonPicture initials consume the accent text dynamic resource for high-contrast readability.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task PersonPicture_Initials_UseAccentTextDynamicResource()
    {
        var target = new PersonPicture { DisplayName = "Grace Hopper" };
        var page = new ContentPage { Content = target };
        page.Resources.MergedDictionaries.Add(new CrissCrossMauiHighContrastTheme());
        var grid = (Grid)target.Content!;
        var initials = (Label)grid.Children[0];

        await Assert.That(initials.Text).IsEqualTo("GH");
        await Assert.That(initials.TextColor).IsEqualTo(Colors.Black);
        await Assert.That(SemanticProperties.GetDescription(target)).IsEqualTo("Grace Hopper");
    }
}
