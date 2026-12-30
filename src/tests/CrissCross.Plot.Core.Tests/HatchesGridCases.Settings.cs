// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using static CrissCross.Plot.Core.Tests.SettingExpect;
using HatchesGrid = CrissCross.Plot.Hatches.Grid;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>HatchesGrid</c>.</summary>
internal static class HatchesGridCases
{
    /// <summary>Sets every setting of <c>HatchesGrid</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ApplySettings(HatchesGrid o, in SettingValues values, List<string> problems) =>
        Expect(problems, "Grid.Rotate", values.Flag, x => o.Rotate = x, () => o.Rotate);
}
