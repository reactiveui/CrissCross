// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SampleData</c>.</summary>
public sealed class SampleDataPropertyTests
{
    /// <summary>Checks the data that comes with the library and the random data makers.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShippedAndRandomData_HaveTheAskedSizes()
    {
        var checks = PropertyCheck.Holds(Gen.Int[1, SharedLibraryContractCases.Most], static count =>
        {
            using var picture = SampleImages.ScottPlotLogo(count, count);
            var mona = SampleData.MonaLisa();
            DataGenerators.RandomWalker walker = new(count);
            DataGenerators.RandomWalker same = new(count);
            DataGenerators.RandomWalker2D flat = new(count);
            DataGenerators.RandomWalker2D flatSame = new(count);
            DataGenerators.FinancialDataGenerator financial = new(count);
            return SampleData.FirstHundredPrimes.Count == SharedLibraryContractCases.Side && SampleData.Faithful.Length > 0 && mona.ColumnCount > 0 && mona.RowCount > 0
                && SampleData.DunningKrugerCurve(count) >= 0 && SampleData.MaleHeights(count).Length == count && SampleData.FemaleHeights(count).Length == count
                && walker.Next().CompareTo(same.Next()) == 0 && flat.Next().Equals(flatSame.Next()) && financial.RandomWalk(count).Length == count
                && financial.GetType().Name.Length > 0 && picture.Width == count;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
