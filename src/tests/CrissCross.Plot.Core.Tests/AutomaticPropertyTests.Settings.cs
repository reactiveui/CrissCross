// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using static CrissCross.Plot.Core.Tests.SettingExpect;
using Automatic = CrissCross.Plot.LayoutEngines.Automatic;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>Automatic</c>.</summary>
public sealed partial class AutomaticPropertyTests
{
    /// <summary>Sets every setting of <c>Automatic</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ApplySettings(Automatic o, in SettingValues values, List<string> problems) =>
        Expect(problems, "Automatic.SizeForAxisPanelsWithoutData", AsSingle(values), x => o.SizeForAxisPanelsWithoutData = x, () => o.SizeForAxisPanelsWithoutData);
}
