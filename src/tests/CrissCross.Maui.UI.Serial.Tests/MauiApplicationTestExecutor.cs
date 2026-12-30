// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls;
using TUnit.Core.Interfaces;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Installs what <see cref="MauiControlTestExecutor"/> installs, and restores the current MAUI application.</summary>
public sealed class MauiApplicationTestExecutor : ITestExecutor
{
    /// <inheritdoc/>
    public ValueTask ExecuteTest(TestContext context, Func<ValueTask> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        return new MauiControlTestExecutor().ExecuteTest(context, async () =>
        {
            var previous = Application.Current;
            try
            {
                await action();
            }
            finally
            {
                Application.Current = previous;
            }
        });
    }
}
