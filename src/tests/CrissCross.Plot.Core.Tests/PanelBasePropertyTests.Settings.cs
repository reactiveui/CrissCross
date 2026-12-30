// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.AxisAndPanelCases;
using static CrissCross.Plot.Core.Tests.SettingExpect;
using PanelBase = CrissCross.Plot.Panels.PanelBase;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>PanelBase</c>.</summary>
public sealed class PanelBasePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<PanelBase>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Checks a panel sits beside its edge of the data area, at its offset.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Panels_SitBesideTheirEdge()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Enum<Edge>(), Gen.Int[0, AxisAndPanelCases.Maximum], Gen.Int[0, AxisAndPanelCases.Maximum], Drawn.Of), static input =>
        {
            var (edge, size, offset) = input;
            var data = new PixelRect(AxisAndPanelCases.Maximum, AxisAndPanelCases.Width, AxisAndPanelCases.Height, AxisAndPanelCases.Maximum);
            var panel = new EdgePanel { Edge = edge };
            using var paint = Paint.NewDisposablePaint();
            var rect = panel.GetPanelRect(data, size, offset, paint);
            var horizontal = edge is Edge.Top or Edge.Bottom;
            var beside = edge switch
            {
                Edge.Left => Exactly.Same(rect.Right, data.Left - offset) && Exactly.Same(rect.Width, size),
                Edge.Right => Exactly.Same(rect.Left, data.Right + offset) && Exactly.Same(rect.Width, size),
                Edge.Bottom => Exactly.Same(rect.Top, data.Bottom + offset) && Exactly.Same(rect.Height, size),
                _ => Exactly.Same(rect.Bottom, data.Top - offset) && Exactly.Same(rect.Height, size),
            };
            panel.LockSize(size);
            var locked = Exactly.Same(panel.MinimumSize, size) && Exactly.Same(panel.MaximumSize, size);
            panel.ResetSize();
            return beside && locked && panel.IsHorizontal() == horizontal && panel.IsVertical() == !horizontal
                && Exactly.Same(panel.MinimumSize, 0) && Exactly.Same(panel.MaximumSize, float.MaxValue);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Sets every setting of <c>PanelBase</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(PanelBase o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "PanelBase.IsVisible", values.Flag, x => o.IsVisible = x, () => o.IsVisible);
        Expect(problems, "PanelBase.ShowDebugInformation", values.Flag, x => o.ShowDebugInformation = x, () => o.ShowDebugInformation);
        Expect(problems, "PanelBase.MinimumSize", AsSingle(values), x => o.MinimumSize = x, () => o.MinimumSize);
        Expect(problems, "PanelBase.MaximumSize", AsSingle(values), x => o.MaximumSize = x, () => o.MaximumSize);
    }
}
