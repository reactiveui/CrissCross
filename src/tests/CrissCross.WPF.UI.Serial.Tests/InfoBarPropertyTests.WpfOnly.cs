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

/// <summary>Checks the members of <c>InfoBar</c>.</summary>
public sealed partial class InfoBarPropertyTests
{
    /// <summary>Verifies the close button closes the bar.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TemplateButtonCommand_ClosesTheBar() =>
        await Assert.That(await UiProperty.Sample(
            static () => new InfoBar(),
            UiValues.Flag,
            static (owner, open) =>
            {
                owner.IsOpen = open;
                ((System.Windows.Input.ICommand)owner.TemplateButtonCommand).Execute(null);
                return !owner.IsOpen;
            })).IsTrue();

    /// <summary>Verifies each severity chooses the bar's symbol and background.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Severity_ChoosesTheSymbolAndBackground() =>
        await Assert.That(TemplateProbe.Shown(
            new InfoBar { IsOpen = true },
            static bar =>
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
                    bar.Severity = severity;
                    bar.UpdateLayout();
                    var border = TemplateProbe.Part<System.Windows.Controls.Border>(bar, "ContentBorder");
                    if (TemplateProbe.Part<SymbolIcon>(bar, nameof(SymbolIcon)).Symbol != symbol
                        || !TemplateProbe.Paints(bar, border.Background, $"InfoBar{severity}SeverityBackgroundBrush"))
                    {
                        return false;
                    }
                }

                return expected.Length == Enum.GetNames<InfoBarSeverity>().Length;
            })).IsTrue();
}
