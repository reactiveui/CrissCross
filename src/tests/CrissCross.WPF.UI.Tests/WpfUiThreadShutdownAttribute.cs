// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using TUnit.Core.Interfaces;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Ends the UI thread of <see cref="WpfUiTestExecutor"/> once the last test of the assembly has run.</summary>
[AttributeUsage(AttributeTargets.Assembly)]
[System.Diagnostics.DebuggerDisplay("WpfUiThreadShutdown")]
public sealed class WpfUiThreadShutdownAttribute : Attribute, ILastTestInAssemblyEventReceiver
{
    /// <inheritdoc/>
    public int Order => 0;

    /// <inheritdoc/>
    public ValueTask OnLastTestInAssembly(AssemblyHookContext context, TestContext testContext) =>
        new(WpfUiTestExecutor.ShutdownAsync());
}
