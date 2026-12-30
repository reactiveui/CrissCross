// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI.Builder;
using Splat;
using Splat.Builder;
using TUnit.Core.Interfaces;

namespace CrissCross.WPF.Examples.Tests;

/// <summary>
/// Runs a test on the WPF UI thread with a locator of its own that holds the WPF services, as an example has when it
/// starts. The registrations an example adds are dropped with the locator.
/// </summary>
public sealed class ExampleTestExecutor : ITestExecutor
{
    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public ValueTask ExecuteTest(TestContext context, Func<ValueTask> action) =>
        new WpfUiTestExecutor().ExecuteTest(context, async () =>
        {
            using var resolver = new ModernDependencyResolver();
            using var scope = resolver.WithResolver();

            // The builder runs once per process until its state is reset, and each locator needs its own services.
            AppBuilder.ResetBuilderStateForTests();
            _ = resolver.CreateReactiveUIBuilder().WithWpf().BuildApp();
            await action();
        });
}
