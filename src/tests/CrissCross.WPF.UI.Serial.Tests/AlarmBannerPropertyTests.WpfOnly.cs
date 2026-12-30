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

/// <summary>Checks the members of <c>AlarmBanner</c>.</summary>
public sealed class AlarmBannerPropertyTests
{
    /// <summary>Verifies acknowledging an alarm deactivates the banner.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AcknowledgeCommand_DeactivatesTheBanner() =>
        await Assert.That(await UiProperty.Sample(
            static () => new AlarmBanner(),
            UiValues.Flag,
            static (owner, active) =>
            {
                owner.IsActive = active;
                ((System.Windows.Input.ICommand)owner.AcknowledgeCommand).Execute(null);
                return !owner.IsActive;
            })).IsTrue();

    /// <summary>Verifies closing the banner deactivates it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CloseCommand_DeactivatesTheBanner() =>
        await Assert.That(await UiProperty.Sample(
            static () => new AlarmBanner(),
            UiValues.Flag,
            static (owner, active) =>
            {
                owner.IsActive = active;
                ((System.Windows.Input.ICommand)owner.CloseCommand).Execute(null);
                return !owner.IsActive;
            })).IsTrue();

    /// <summary>Verifies each severity chooses the banner's symbol and background.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Severity_ChoosesTheSymbolAndBackground() =>
        await Assert.That(TemplateProbe.Shown(
            new AlarmBanner { IsActive = true },
            static banner =>
            {
                Drawn<InfoBarSeverity, SymbolRegular>[] expected =
                [
                    Drawn.Of(InfoBarSeverity.Informational, SymbolRegular.Info24),
                    Drawn.Of(InfoBarSeverity.Success, SymbolRegular.CheckmarkCircle24),
                    Drawn.Of(InfoBarSeverity.Warning, SymbolRegular.ErrorCircle24),
                    Drawn.Of(InfoBarSeverity.Error, SymbolRegular.DismissCircle24),
                ];
                foreach (var (severity, symbol) in expected)
                {
                    banner.Severity = severity;
                    banner.UpdateLayout();
                    var border = TemplateProbe.Part<System.Windows.Controls.Border>(banner, "Container");
                    if (TemplateProbe.Part<SymbolIcon>(banner, "Icon").Symbol != symbol
                        || !TemplateProbe.Paints(banner, border.Background, $"InfoBar{severity}SeverityBackgroundBrush"))
                    {
                        return false;
                    }
                }

                return expected.Length == Enum.GetNames<InfoBarSeverity>().Length;
            })).IsTrue();
}
