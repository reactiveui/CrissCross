// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>A view locator that answers each kind of lookup with a set view and records the contracts.</summary>
/// <param name="typed">The view for a lookup by static type.</param>
/// <param name="runtime">The view for a lookup by object.</param>
internal sealed class ScriptedViewLocator(IViewFor? typed, IViewFor? runtime) : IViewLocator
{
    /// <summary>Gets the contracts asked for, in order.</summary>
    public List<string?> Contracts { get; } = [];

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    IViewFor? IViewLocator.ResolveView<TViewModel>(TViewModel viewModel, string? contract)
        where TViewModel : class => Answer(typed, contract);

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    IViewFor? IViewLocator.ResolveView(object? viewModel, string? contract) => Answer(runtime, contract);

    /// <inheritdoc/>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    IViewFor? IViewLocator.ResolveViewUnsafe(object? viewModel, string? contract) => ((IViewLocator)this).ResolveView(viewModel, contract);

    /// <summary>Records the contract and gives the view.</summary>
    /// <param name="view">The view to answer with.</param>
    /// <param name="contract">The contract.</param>
    /// <returns>The same view.</returns>
    private IViewFor? Answer(IViewFor? view, string? contract)
    {
        Contracts.Add(contract);
        return view;
    }
}
