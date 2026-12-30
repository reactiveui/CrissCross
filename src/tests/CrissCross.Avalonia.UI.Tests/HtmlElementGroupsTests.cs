// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="HtmlElementGroups"/>.</summary>
public sealed class HtmlElementGroupsTests
{
    /// <summary>Checks which elements of HTML, drawings and formulas are special, bound a scope or hold HTML.</summary>
    /// <param name="markup">Markup whose innermost element is looked at.</param>
    /// <param name="isSpecial">Whether it is special.</param>
    /// <param name="bounds">Whether it bounds a scope.</param>
    /// <param name="holdsHtml">Whether it holds HTML.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("<div>", true, false, false)]
    [Arguments("<span>", false, false, false)]
    [Arguments("<object>", true, true, false)]
    [Arguments("<svg>", false, false, false)]
    [Arguments("<svg><title>", true, true, true)]
    [Arguments("<svg><foreignObject>", true, true, true)]
    [Arguments("<svg><select>", false, false, false)]
    [Arguments("<svg><g>", false, false, false)]
    [Arguments("<math><mi>", true, true, false)]
    [Arguments("<math><annotation-xml>", true, true, false)]
    [Arguments("<math><annotation-xml encoding=text/plain>", true, true, false)]
    [Arguments("<math><annotation-xml encoding=text/html>", true, true, true)]
    [Arguments("<math><title>", false, false, false)]
    public async Task IsSpecial_FollowsTheStandard(string markup, bool isSpecial, bool bounds, bool holdsHtml)
    {
        var element = HtmlDocumentParser.Parse($"<body>{markup}").Body!.FindAllElements()[^1];

        await Assert.That(HtmlElementGroups.IsSpecial(element)).IsEqualTo(isSpecial);
        await Assert.That(HtmlElementGroups.BoundsScope(element)).IsEqualTo(bounds);
        await Assert.That(HtmlElementGroups.IsHtmlIntegrationPoint(element)).IsEqualTo(holdsHtml);
    }
}
