// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the info badge description follows its severity and text.</summary>
public sealed class InfoBadgePropertyTests
{
    /// <summary>Checks the bindable property and its CLR property see the same value and default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindableProperties_MatchTheirProperties()
    {
        var checks = BindablePropertyCheck.Holds(Gen.Enum<InfoBadgeSeverity>(), InfoBadge.SeverityProperty, static (InfoBadge c) => c.Severity, static (c, v) => c.Severity = v);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks changes in either order are described.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SeverityAndText_AreDescribedInAnyOrder()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Enum<InfoBadgeSeverity>(), Text, Gen.Bool, Drawn.Of), static input =>
        {
            var (severity, text, severityFirst) = input;
            var badge = new InfoBadge();
            if (severityFirst)
            {
                badge.Severity = severity;
                badge.Text = text;
            }
            else
            {
                badge.Text = text;
                badge.Severity = severity;
            }

            return badge.Severity == severity && SemanticProperties.GetDescription(badge) == $"{severity}: {badge.Text}";
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a change of text refreshes the description.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnPropertyChanged_DescribesNewText()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Word, Word, Drawn.Of), static input =>
        {
            var (first, second) = input;
            var badge = new InfoBadge { Text = first };
            badge.Text = second;
            return SemanticProperties.GetDescription(badge) == $"{badge.Severity}: {second}";
        });

        await Assert.That(checks).IsGreaterThan(0);
    }
}
