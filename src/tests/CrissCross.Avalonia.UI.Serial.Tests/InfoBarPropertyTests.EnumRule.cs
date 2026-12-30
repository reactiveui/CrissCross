// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using RichTextBox = CrissCross.Reactive.Avalonia.UI.Controls.RichTextBox;
using TextBlock = CrissCross.Reactive.Avalonia.UI.Controls.TextBlock;
#else
using CrissCross.Avalonia.UI.Controls;
using RichTextBox = CrissCross.Avalonia.UI.Controls.RichTextBox;
using TextBlock = CrissCross.Avalonia.UI.Controls.TextBlock;
#endif
using static CrissCross.Avalonia.UI.Tests.EnumRulePropertyFixtures;
using Border = Avalonia.Controls.Border;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>InfoBar</c>.</summary>
public sealed partial class InfoBarPropertyTests
{
    /// <summary>Checks each severity paints its own colour.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Severity_ChoosesTheColour()
    {
        Gen.Select(Gen.Enum<InfoBarSeverity>(), Gen.Enum<InfoBarSeverity>(), Drawn.Of).Sample(
            static (first, second) =>
                (Painted(new InfoBar { IsOpen = true, Severity = first }) == Painted(new InfoBar { IsOpen = true, Severity = second })) == (first == second)
                && (Painted(new AlarmBanner { IsActive = true, Severity = first }) == Painted(new AlarmBanner { IsActive = true, Severity = second })) == (first == second),
            iter: EnumRulePropertyFixtures.Samples,
            threads: 1);

        Gen.Select(Gen.Enum<InfoBadgeSeverity>(), Gen.Enum<InfoBadgeSeverity>(), Drawn.Of).Sample(
            static (first, second) =>
                first == InfoBadgeSeverity.Attention
                || second == InfoBadgeSeverity.Attention
                || (Painted(new InfoBadge { Severity = first }) == Painted(new InfoBadge { Severity = second })) == (first == second),
            iter: EnumRulePropertyFixtures.Samples,
            threads: 1);

        await Assert.That(new InfoBar().Severity).IsEqualTo(InfoBarSeverity.Informational);
    }
}
