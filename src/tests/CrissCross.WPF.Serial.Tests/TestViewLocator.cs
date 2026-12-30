// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using ReactiveUI.Binding;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>Creates a new view for every request and records the contracts asked for.</summary>
internal sealed class TestViewLocator : IViewLocator
{
    /// <summary>Gets the contracts requested, in order.</summary>
    public List<string?> Contracts { get; } = [];

    /// <summary>Gets or sets a value indicating whether to find no view.</summary>
    public bool FindsNothing { get; set; }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IViewFor? ResolveView<TViewModel>(TViewModel viewModel, string? contract = null)
        where TViewModel : class => Resolve(contract);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IViewFor? ResolveView(object? viewModel, string? contract = null) => Resolve(contract);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IViewFor? ResolveViewUnsafe(object? viewModel, string? contract = null) => ResolveView(viewModel, contract);

    /// <summary>Records a request and creates its view.</summary>
    /// <param name="contract">The requested contract.</param>
    /// <returns>A new view, or null.</returns>
    private TestView? Resolve(string? contract)
    {
        Contracts.Add(contract);
        return FindsNothing ? null : new TestView();
    }
}
