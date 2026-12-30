// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Core.Benchmarks;

/// <summary>A view with nothing to draw.</summary>
[System.Diagnostics.DebuggerDisplay("PageView: {ViewModel}")]
public sealed class PageView : IViewFor<PageViewModel>
{
    /// <inheritdoc/>
    public PageViewModel? ViewModel { get; set; }

    /// <inheritdoc/>
    object? IViewFor.ViewModel
    {
        get => ViewModel;
        set => ViewModel = (PageViewModel?)value;
    }
}
