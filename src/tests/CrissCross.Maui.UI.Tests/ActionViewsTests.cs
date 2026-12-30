// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <see cref="ActionViews"/>.</summary>
public sealed class ActionViewsTests
{
    /// <summary>Checks a button carries its text and minimum width.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateButton_CarriesItsTextAndWidth()
    {
        const double Width = 96D;
        var button = ActionViews.CreateButton("Remove", Width);

        await Assert.That(button.Text).IsEqualTo("Remove");
        await Assert.That(button.MinimumWidthRequest).IsEqualTo(Width);
    }

    /// <summary>Checks a root with no parts is empty and keeps its spacing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CreateRoot_WithoutParts_IsEmpty()
    {
        const double Spacing = 8D;
        var root = ActionViews.CreateRoot(Spacing);

        await Assert.That(root.Children.Count).IsEqualTo(0);
        await Assert.That(root.Spacing).IsEqualTo(Spacing);
    }
}
