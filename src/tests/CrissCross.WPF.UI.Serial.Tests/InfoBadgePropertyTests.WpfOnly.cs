// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>InfoBadge</c>.</summary>
public sealed class InfoBadgePropertyTests
{
    /// <summary>Verifies each severity paints the badge with its own brush.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Severity_PaintsTheBadge() =>
        await Assert.That(TemplateProbe.Shown(
            new InfoBadge(),
            static badge =>
            {
                foreach (var severity in Enum.GetValues<InfoBadgeSeverity>())
                {
                    badge.Severity = severity;
                    badge.UpdateLayout();
                    var border = TemplateProbe.Part<System.Windows.Controls.Border>(badge, "ContentBorder");
                    if (!TemplateProbe.Paints(badge, border.Background, $"InfoBadge{severity}SeverityBackgroundBrush"))
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();
}
