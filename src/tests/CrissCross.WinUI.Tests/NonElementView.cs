// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>A view that WinUI cannot display.</summary>
[ExcludeFromViewRegistration]
internal sealed class NonElementView : IViewFor<TestViewModel>
{
    /// <inheritdoc/>
    public TestViewModel? ViewModel { get; set; }

    /// <summary>Creates a view. The tests that run in parallel only name the type.</summary>
    /// <returns>The view.</returns>
    internal static NonElementView Create() => new();

    /// <inheritdoc/>
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (TestViewModel?)value;
    }
}
