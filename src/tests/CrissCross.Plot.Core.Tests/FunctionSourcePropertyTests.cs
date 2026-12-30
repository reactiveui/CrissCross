// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>FunctionSource</c>.</summary>
public sealed class FunctionSourcePropertyTests
{
    /// <summary>Checks a function source gives its function and the range it was told.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FunctionSources_GiveTheirFunction()
    {
        var checks = PropertyCheck.Holds(CatalogueCases.Numbers, static input =>
        {
            var (a, b, c, _) = input;
            DataSources.FunctionSource made = new(static x => x);
            made.Function = x => x * a;
            made.RangeX = new(b, b + c);
            var ok = true;
            foreach (var source in new IFunctionSource[] { made })
            {
                ok &= CatalogueCases.Near(source.Get(b), a * b) && CatalogueCases.Near(source.RangeX.Min, b) && CatalogueCases.Near(source.RangeX.Max, b + c);
                ok &= double.IsNaN(source.GetRangeY(source.RangeX).Min) || double.IsInfinity(source.GetRangeY(source.RangeX).Min);
                made.GetRangeYFunc = range => new(range.Min * a, range.Max * a);
                ok &= CatalogueCases.Near(source.GetRangeY(source.RangeX).Max, a * (b + c));
                made.GetRangeYFunc = null;
            }

            return ok;
        });
        await Assert.That(checks).IsGreaterThan(0);
    }
}
