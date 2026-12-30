// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the card is a border that holds its content.</summary>
public sealed class CardPropertyTests
{
    /// <summary>Checks the card keeps its content.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Content_IsKept()
    {
        var checks = PropertyCheck.Holds(Word, static word =>
        {
            var content = new Label { Text = word };
            var card = new Card { Content = content };
            return ReferenceEquals(card.Content, content) && Find<Label>(card)[0].Text == word;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
