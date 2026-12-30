// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>Creates a view for each request and records what it was asked.</summary>
internal sealed class TestLocator : IViewLocator
{
    /// <summary>Gets the view returned by the latest request.</summary>
    internal Control? LastView { get; private set; }

    /// <summary>Gets the contract of the latest request.</summary>
    internal string? Contract { get; private set; }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IViewFor? ResolveView<TViewModel>(TViewModel viewModel, string? contract = null)
        where TViewModel : class => Resolve(viewModel, contract);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IViewFor? ResolveView(object? viewModel, string? contract = null) => Resolve(viewModel, contract);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IViewFor? ResolveViewUnsafe(object? viewModel, string? contract = null) => ResolveView(viewModel, contract);

    /// <summary>Creates the view that matches a view model.</summary>
    /// <param name="viewModel">The model that picks the view type.</param>
    /// <param name="contract">The contract to remember.</param>
    /// <returns>A view for the view model's type, or null for the unresolvable one.</returns>
    private IViewFor? Resolve(object? viewModel, string? contract) =>
        viewModel switch
        {
            UnresolvableViewModel => null,
            SecondViewModel => Create(new TestView<SecondViewModel>(), contract),
            RecordingViewModel => Create(new TestView<RecordingViewModel>(), contract),
            _ => Create(new TestView<FirstViewModel>(), contract),
        };

    /// <summary>Remembers a view and its contract.</summary>
    /// <typeparam name="TView">The view type.</typeparam>
    /// <param name="view">The view.</param>
    /// <param name="requested">The contract that came with the request.</param>
    /// <returns>The same view, so that it can be returned in one step.</returns>
    private TView Create<TView>(TView view, string? requested)
        where TView : Control, IViewFor
    {
        LastView = view;
        Contract = requested;
        return view;
    }
}
