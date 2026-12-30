// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using static CrissCross.Plot.Core.Tests.SettingExpect;
using DataLoggerSource = CrissCross.Plot.DataSources.DataLoggerSource;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the settings of <c>DataLoggerSource</c>.</summary>
public sealed partial class DataLoggerSourcePropertyTests
{
    /// <summary>Checks each setting keeps a generated value and reaches its style, whatever was set before it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Settings_KeepTheirValuesAndReachTheirStyles() =>
        await Assert.That(Holds<DataLoggerSource>(ApplySettings)).IsGreaterThan(0);

    /// <summary>Sets every setting of <c>DataLoggerSource</c> that has a simple type.</summary>
    /// <param name="o">The object to change.</param>
    /// <param name="values">The values to set.</param>
    /// <param name="problems">The problems found so far.</param>
    internal static void ApplySettings(DataLoggerSource o, in SettingValues values, List<string> problems)
    {
        Expect(problems, "DataLoggerSource.XOffset", AsNumber(values), x => o.XOffset = x, () => o.XOffset);
        Expect(problems, "DataLoggerSource.YOffset", AsNumber(values), x => o.YOffset = x, () => o.YOffset);
        Expect(problems, "DataLoggerSource.YScale", AsNumber(values), x => o.YScale = x, () => o.YScale);
        Expect(problems, "DataLoggerSource.HasNewData", values.Flag, x => o.HasNewData = x, () => o.HasNewData);
        Expect(problems, "DataLoggerSource.WasRendered", values.Flag, x => o.WasRendered = x, () => o.WasRendered);
    }
}
