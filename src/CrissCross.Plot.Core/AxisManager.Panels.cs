// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot;

/// <summary>Keeps the list of panels from one drawing to the next.</summary>
public partial class AxisManager
{
    /// <summary>The panels as last asked for. The array is never written again once it is here.</summary>
    private IPanel[] _panels = [];

    /// <summary>Gets everything that takes up space around the data area, without a new array while the panels stay the same.</summary>
    /// <returns>The panels of <see cref="GetPanels"/>. The caller only reads them.</returns>
    internal IPanel[] CurrentPanels()
    {
        if (!AreCurrent(_panels))
        {
            _panels = GetPanels();
        }

        return _panels;
    }

    /// <summary>Checks that panels are at their place in an array.</summary>
    /// <typeparam name="TPanel">The type of the panels.</typeparam>
    /// <param name="wanted">The panels.</param>
    /// <param name="held">The array.</param>
    /// <param name="start">The place of the first one.</param>
    /// <returns><see langword="true"/> if each is there.</returns>
    private static bool AreAt<TPanel>(List<TPanel> wanted, IPanel[] held, int start)
        where TPanel : IPanel
    {
        for (var index = 0; index < wanted.Count; index++)
        {
            if (!ReferenceEquals(wanted[index], held[start + index]))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Checks that an array has the panels of now. The title is always the last one.</summary>
    /// <param name="held">The array.</param>
    /// <returns><see langword="true"/> if nothing was added, removed or replaced.</returns>
    private bool AreCurrent(IPanel[] held) =>
        held.Length == XAxes.Count + YAxes.Count + Panels.Count + 1
        && AreAt(XAxes, held, 0)
        && AreAt(YAxes, held, XAxes.Count)
        && AreAt(Panels, held, XAxes.Count + YAxes.Count);
}
