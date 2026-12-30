// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using static CrissCross.Plot.Core.Tests.SettingExpect;
using StripeDirection = CrissCross.Plot.Hatches.StripeDirection;
using Striped = CrissCross.Plot.Hatches.Striped;

namespace CrissCross.Plot.Core.Tests;

/// <summary>More checks of <c>Striped</c>.</summary>
public sealed partial class StripedPropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<Striped>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>Striped</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static void ApplySettings(Striped o, in SettingValues values, List<string> problems) =>
        Expect(problems, "Striped.StripeDirection", Member<StripeDirection>(values), x => o.StripeDirection = x, () => o.StripeDirection);
}
