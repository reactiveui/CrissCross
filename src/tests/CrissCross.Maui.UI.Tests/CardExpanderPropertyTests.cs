// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the card expander shows its header and content.</summary>
public sealed class CardExpanderPropertyTests
{
    /// <summary>The widest generated content padding.</summary>
    private const double MaximumPadding = 40;

    /// <summary>Checks each bindable property and its CLR property see the same value and default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindableProperties_MatchTheirProperties()
    {
        var views = OrNull(Word.Select(static word => (View)new Label { Text = word }));
        var paddings = Gen.Double[0, MaximumPadding].Select(static size => new Thickness(size));
        var checks = BindablePropertyCheck.Holds(views, CardExpander.HeaderProperty, static (CardExpander c) => c.Header, static (c, v) => c.Header = v)
            + BindablePropertyCheck.Holds(views, CardExpander.ExpandedContentProperty, static (CardExpander c) => c.ExpandedContent, static (c, v) => c.ExpandedContent = v)
            + BindablePropertyCheck.Holds(Gen.Bool, CardExpander.IsExpandedProperty, static (CardExpander c) => c.IsExpanded, static (c, v) => c.IsExpanded = v)
            + BindablePropertyCheck.Holds(paddings, CardExpander.ContentPaddingProperty, static (CardExpander c) => c.ContentPadding, static (c, v) => c.ContentPadding = v);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks properties set after construction are shown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Properties_AreShown()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Gen.Double[0, 40], Drawn.Of), static input =>
        {
            var (hasHeader, hasContent, expanded, padding) = input;
            var header = hasHeader ? new Label { Text = "header" } : null;
            var content = hasContent ? new Label { Text = "content" } : null;
            var expander = new CardExpander { Header = header, ExpandedContent = content, IsExpanded = expanded };
            expander.ContentPadding = new(padding);
            var all = Find<ContentView>(expander);
            var hosts = all.GetRange(1, all.Count - 1);
            return ReferenceEquals(expander.Header, header)
                && ReferenceEquals(expander.ExpandedContent, content)
                && expander.IsExpanded == expanded
                && expander.ContentPadding == new Thickness(padding)
                && hosts[1].Padding == new Thickness(padding)
                && ((Label)hosts[0].Content).Text == (hasHeader ? "header" : "Details")
                && hosts[1].IsVisible == (expanded && hasContent);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks tapping the header opens and closes the card.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HeaderTap_TogglesTheContent()
    {
        var expander = new CardExpander();
        var host = Find<ContentView>(expander)[1];
        var tap = (TapGestureRecognizer)host.GestureRecognizers[0];
        tap.Command!.Execute(null);
        var opened = expander.IsExpanded;
        tap.Command!.Execute(null);

        await Assert.That(opened).IsTrue();
        await Assert.That(expander.IsExpanded).IsFalse();
    }
}
