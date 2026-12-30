// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>Card</c>.</summary>
public sealed class CardTests
{
    /// <summary>Verifies that card controls retain the native MAUI content and command composition model.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task CardControls_ExposeComposableNativeSurfaces()
    {
        var content = new Label { Text = "Details" };
        var card = new Card { Content = content };
        var action = new CardAction { IsChevronVisible = false, Text = "Open" };
        var expander = new CardExpander { Header = new Label { Text = "More" }, ExpandedContent = content, IsExpanded = true };

        await Assert.That(card.Content).IsEqualTo(content);
        await Assert.That(action.IsChevronVisible).IsFalse();
        await Assert.That(expander.IsExpanded).IsTrue();
        await Assert.That(expander.Header).IsNotNull();
        await Assert.That(expander.ExpandedContent).IsEqualTo(content);
    }
}
