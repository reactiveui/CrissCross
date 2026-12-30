// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Records lookup requests and answers them from a supplied function.</summary>
/// <param name="resolve">Chooses the view for a view model.</param>
internal sealed class TestLocator(Func<object?, IViewFor?> resolve) : IViewLocator
{
    /// <summary>Gets the supplied contract.</summary>
    public string? Contract { get; private set; }

    /// <inheritdoc/>
    public IViewFor? ResolveView<TViewModel>(TViewModel viewModel, string? contract = null)
        where TViewModel : class
    {
        Contract = contract;
        return resolve(viewModel);
    }

    /// <inheritdoc/>
    public IViewFor? ResolveView(object? viewModel, string? contract = null)
    {
        Contract = contract;
        return resolve(viewModel);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IViewFor? ResolveViewUnsafe(object? viewModel, string? contract = null) => ResolveView(viewModel, contract);
}
