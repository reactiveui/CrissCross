// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.LayoutEngines;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>LayoutPanels</c>.</summary>
public sealed partial class LayoutPanelsPropertyTests
{
    /// <summary>Checks a panel lies outside its edge of the data area, its offset away and as thick as its size.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetRect_PutsThePanelBesideTheData()
    {
        var checks = PropertyCheck.Holds(PanelCases(), static input =>
        {
            var data = new PixelRect(Reach, Reach * Three, Reach * Two, Reach);
            var rect = LayoutPanels.GetRect(input.Edge, data, input.Size, input.Offset);
            var vertical = input.Edge is Edge.Left or Edge.Right;
            var gap = input.Edge switch
            {
                Edge.Left => data.Left - rect.Right,
                Edge.Right => rect.Left - data.Right,
                Edge.Bottom => rect.Top - data.Bottom,
                _ => data.Top - rect.Bottom,
            };
            return Exactly.Same(gap, input.Offset)
                && Exactly.Same(vertical ? rect.Width : rect.Height, input.Size)
                && Exactly.Same(vertical ? rect.Height : rect.Width, vertical ? data.Height : data.Width);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Makes panels on any edge.</summary>
    /// <returns>The generator.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static Gen<PanelCase> PanelCases() => Gen.Select(
        Gen.Int[0, (int)Edge.Top],
        Gen.Int[1, Reach],
        Gen.Int[0, Reach],
        static (edge, size, offset) => new PanelCase((Edge)edge, size, offset));

    /// <summary>An edge and the size and offset of a panel.</summary>
    /// <param name="Edge">The edge.</param>
    /// <param name="Size">The size.</param>
    /// <param name="Offset">The offset.</param>
    private readonly record struct PanelCase(Edge Edge, int Size, int Offset);
}
