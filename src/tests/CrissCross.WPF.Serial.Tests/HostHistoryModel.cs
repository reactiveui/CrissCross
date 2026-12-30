// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>The history, screen and notifications a routed host should have, kept as plain lists.</summary>
internal sealed class HostHistoryModel
{
    /// <summary>Initializes a new instance of the <see cref="HostHistoryModel"/> class.</summary>
    public HostHistoryModel() => CanNavigateBack = false;

    /// <summary>Gets the expected history, newest last.</summary>
    public List<TestViewModel> History { get; } = [];

    /// <summary>Gets the expected view models announced as current.</summary>
    public List<object?> CurrentViewModels { get; } = [];

    /// <summary>Gets the expected back navigation announcements.</summary>
    public List<bool?> BackStates { get; } = [];

    /// <summary>Gets the view model last accepted for display.</summary>
    public TestViewModel? Current { get; private set; }

    /// <summary>Gets the view model the content should show, or null for empty content.</summary>
    public TestViewModel? Shown { get; private set; }

    /// <summary>Gets the view model of the latest request.</summary>
    public TestViewModel? Requested { get; private set; }

    /// <summary>Gets the expected <c>CanNavigateBack</c> value.</summary>
    public bool? CanNavigateBack { get; private set; }

    /// <summary>Gets or sets a value indicating whether back navigation is enabled.</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>Gets a value indicating whether the host's resources are released.</summary>
    public bool Disposed { get; private set; }

    /// <summary>Applies a forward navigation.</summary>
    /// <param name="next">The target.</param>
    /// <param name="reset">Whether the history is cleared first.</param>
    internal void Forward(TestViewModel next, bool reset)
    {
        if (Disposed)
        {
            return;
        }

        if (reset)
        {
            History.Clear();
        }

        History.Add(next);
        Requested = next;
        Arrive(next);
    }

    /// <summary>Applies a back request.</summary>
    /// <returns>The view model the host should return.</returns>
    internal TestViewModel? Back()
    {
        if (Disposed || !Enabled || History.Count < 2)
        {
            PublishBackState();
            return Requested;
        }

        History.RemoveAt(History.Count - 1);
        Requested = History[^1];
        Arrive(History[^1]);
        return Requested;
    }

    /// <summary>Applies a refresh.</summary>
    internal void Refresh()
    {
        if (Disposed)
        {
            return;
        }

        Shown ??= Current;
        if (!Enabled && History.Count > 1)
        {
            History.RemoveRange(0, History.Count - 1);
        }
    }

    /// <summary>Applies content being removed by the caller.</summary>
    internal void Empty() => Shown = null;

    /// <summary>Applies a dispose call. A call that does not release managed resources changes nothing.</summary>
    /// <param name="disposing">Whether managed resources are released.</param>
    internal void Dispose(bool disposing)
    {
        if (!disposing || Disposed)
        {
            return;
        }

        Disposed = true;
        Requested = null;
    }

    /// <summary>Shows a view model and announces it.</summary>
    /// <param name="viewModel">The view model.</param>
    private void Arrive(TestViewModel viewModel)
    {
        Current = viewModel;
        Shown = viewModel;
        PublishBackState();
        CurrentViewModels.Add(viewModel);
    }

    /// <summary>Announces whether an earlier entry exists.</summary>
    private void PublishBackState()
    {
        if (Disposed)
        {
            return;
        }

        CanNavigateBack = History.Count > 1;
        BackStates.Add(CanNavigateBack);
    }
}
