// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="RoutedNavigationEngine"/>.</summary>
public sealed class RoutedNavigationEngineTests
{
    /// <summary>The entries the history keeps.</summary>
    private const int Depth = 2;

    /// <summary>Checks the history is still trimmed for a surface that only shows views.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TrimmedHistory_NeedsNoHistorySurface()
    {
        using var host = new EngineHost();
        using var engine = new RoutedNavigationEngine(host, new PlainSurface()) { MaximumHistoryDepth = Depth };
        using var viewModel = new RecordingViewModel("plain");
        using var view = new RecordingView();

        for (var index = 0; index <= Depth; index++)
        {
            engine.RecordForward(viewModel, view);
        }

        await Assert.That(engine.NavigationStack.Count).IsEqualTo(Depth);
    }

    /// <summary>Checks a surface that asks is told of each view the history lets go.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TrimmedHistory_TellsAHistorySurface()
    {
        using var host = new EngineHost();
        var surface = new HistorySurface();
        using var engine = new RoutedNavigationEngine(host, surface) { MaximumHistoryDepth = Depth };
        using var viewModel = new RecordingViewModel("history");

        for (var index = 0; index <= Depth; index++)
        {
            engine.RecordForward(viewModel, new RecordingView());
        }

        await Assert.That(surface.Released).IsEqualTo(1);
    }

    /// <summary>A surface that counts the views it is told of.</summary>
    private sealed class HistorySurface : IRoutedNavigationHistorySurface
    {
        /// <summary>Gets the number of views released.</summary>
        public int Released { get; private set; }

        /// <inheritdoc/>
        public bool HasContent => false;

        /// <inheritdoc/>
        public void Show(IViewFor view, NavigationType navigationType)
        {
        }

        /// <inheritdoc/>
        public void UpdateBackState(bool hasPreviousEntry)
        {
        }

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public IRxObject? ResolveBackViewModel(Type? viewModelType, IRxObject? recorded) => recorded;

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public IViewFor? ResolveBackView(IRxObject viewModel, IViewFor? recorded) => recorded;

        /// <inheritdoc/>
        public void ReleaseViews(IReadOnlyList<IViewFor> views) => Released += views.Count;
    }

    /// <summary>A surface that shows nothing.</summary>
    private sealed class PlainSurface : IRoutedNavigationSurface
    {
        /// <inheritdoc/>
        public bool HasContent => false;

        /// <inheritdoc/>
        public void Show(IViewFor view, NavigationType navigationType)
        {
        }

        /// <inheritdoc/>
        public void UpdateBackState(bool hasPreviousEntry)
        {
        }

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public IRxObject? ResolveBackViewModel(Type? viewModelType, IRxObject? recorded) => recorded;

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public IViewFor? ResolveBackView(IRxObject viewModel, IViewFor? recorded) => recorded;
    }
}
