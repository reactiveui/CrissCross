// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using TUnit.Core.Interfaces;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Runs a test that turns right to left text on or off for the process, and puts it back as it was.</summary>
public sealed class RightToLeftExecutor : ITestExecutor
{
    /// <inheritdoc/>
    public async ValueTask ExecuteTest(TestContext context, Func<ValueTask> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        var before = LabelStyle.RTLSupport;
        try
        {
            await action();
        }
        finally
        {
            LabelStyle.RTLSupport = before;
        }
    }
}
