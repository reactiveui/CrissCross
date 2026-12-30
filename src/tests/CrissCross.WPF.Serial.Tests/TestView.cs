// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using ReactiveUI.Binding;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>A view for <see cref="TestViewModel"/>.</summary>
internal sealed class TestView : UserControl, IViewFor<TestViewModel>
{
    /// <inheritdoc/>
    public TestViewModel? ViewModel { get; set; }

    /// <inheritdoc/>
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (TestViewModel?)value;
    }
}
