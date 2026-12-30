// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using TUnit.Core.Interfaces;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Runs a test that changes the process wide resource limits, and puts them back as they were.</summary>
public sealed class ResourceLimitsExecutor : ITestExecutor
{
    /// <inheritdoc/>
    public async ValueTask ExecuteTest(TestContext context, Func<ValueTask> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        var before = PlotResourceLimits.Default;
        try
        {
            await action();
        }
        finally
        {
            PlotResourceLimits.Default = before;
        }
    }
}
