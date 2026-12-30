// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Maui.Tests;
using CrissCross.TestExecutors;
using Microsoft.Maui.Dispatching;
using TUnit.Core.Executors;
using TUnit.Core.Interfaces;

[assembly: TestExecutor<MauiShellTestExecutor>]

namespace CrissCross.Maui.Tests;

/// <summary>
/// Installs what <see cref="MauiReactiveUiTestExecutor"/> installs, and a MAUI dispatcher provider whose dispatcher
/// runs work at once. The previous provider comes back when the last test that shares it finishes.
/// </summary>
public sealed class MauiShellTestExecutor : ITestExecutor
{
    /// <summary>The dispatcher installation the running tests share.</summary>
    private static readonly SharedInstallation _dispatcher = new(static () =>
    {
        var previous = DispatcherProvider.Current;
        _ = DispatcherProvider.SetCurrent(new MauiShellTestDispatcher());
        return () => DispatcherProvider.SetCurrent(previous);
    });

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public ValueTask ExecuteTest(TestContext context, Func<ValueTask> action) =>
        new MauiReactiveUiTestExecutor().ExecuteTest(context, () => _dispatcher.Run(action));
}
