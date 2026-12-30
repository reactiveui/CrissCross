// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>A view for <see cref="TestNavigationViewModel"/>.</summary>
internal sealed class TestNavigationView : IViewFor<TestNavigationViewModel>
{
    /// <inheritdoc/>
    public TestNavigationViewModel? ViewModel { get; set; }

    /// <inheritdoc/>
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (TestNavigationViewModel?)value;
    }
}
