// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using BenchmarkDotNet.Attributes;
using CrissCross.Maui.UI.Controls;
using Microsoft.Maui.Dispatching;

namespace CrissCross.Maui.Benchmarks;

/// <summary>Measures changing what the controls that tell the user something show.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("MessageControlBenchmark")]
public class MessageControlBenchmark
{
    /// <summary>A quarter of the way through an operation.</summary>
    private const double Quarter = 0.25;

    /// <summary>The banner.</summary>
    private AlarmBanner _banner = null!;

    /// <summary>The information bar.</summary>
    private InfoBar _infoBar = null!;

    /// <summary>The snackbar.</summary>
    private Snackbar _snackbar = null!;

    /// <summary>The overlay.</summary>
    private BusyOverlay _overlay = null!;

    /// <summary>The empty state.</summary>
    private EmptyState _empty = null!;

    /// <summary>The badge.</summary>
    private InfoBadge _badge = null!;

    /// <summary>The validation summary.</summary>
    private ValidationSummary _summary = null!;

    /// <summary>The first operation.</summary>
    private BusyOperation _loading = null!;

    /// <summary>The second operation.</summary>
    private BusyOperation _saving = null!;

    /// <summary>The first empty state model.</summary>
    private EmptyStateModel _noData = null!;

    /// <summary>The second empty state model.</summary>
    private EmptyStateModel _noResults = null!;

    /// <summary>A summary with messages.</summary>
    private ValidationSummaryState _invalid = null!;

    /// <summary>A summary with other messages than <see cref="_invalid"/>.</summary>
    private ValidationSummaryState _otherInvalid = null!;

    /// <summary>A summary without messages.</summary>
    private ValidationSummaryState _valid = null!;

    /// <summary>Whether the next change uses the second value.</summary>
    private bool _second;

    /// <summary>Builds the controls.</summary>
    [GlobalSetup]
    public void Setup()
    {
        _ = DispatcherProvider.SetCurrent(new ImmediateDispatcher());
        _banner = new() { Message = "Pressure high", IsActive = true };
        _infoBar = new() { Title = "Update", Message = "Ready" };
        _snackbar = new() { Title = "Saved" };
        _overlay = new();
        _empty = new();
        _badge = new();
        _summary = new();
        _loading = new("Loading", "Rows", Quarter);
        _saving = new("Saving", "File", Quarter + Quarter);
        _noData = new("No data", "Nothing yet");
        _noResults = new("No results", "Change the search");
        _invalid = new([new ValidationMessage("name", "Name is required", "name"), new ValidationMessage("size", "Size is too large", "size")]);
        _valid = new([]);
        _otherInvalid = new([new ValidationMessage("name", "Name is taken", "name"), new ValidationMessage("size", "Size is too small", "size")]);
    }

    /// <summary>Changes the alarm message.</summary>
    [Benchmark]
    public void ChangeBanner() => _banner.Message = Next() ? "Level low" : "Pressure high";

    /// <summary>Changes the information bar message.</summary>
    [Benchmark]
    public void ChangeInfoBar() => _infoBar.Message = Next() ? "Installing" : "Ready";

    /// <summary>Shows a new snackbar message.</summary>
    [Benchmark]
    public void ShowSnackbar()
    {
        _snackbar.Message = Next() ? "One file" : "Two files";
        _snackbar.Show();
    }

    /// <summary>Reports progress of another operation.</summary>
    [Benchmark]
    public void ChangeOperation() => _overlay.Operation = Next() ? _saving : _loading;

    /// <summary>Changes the empty state.</summary>
    [Benchmark]
    public void ChangeEmptyState() => _empty.Model = Next() ? _noResults : _noData;

    /// <summary>Changes the badge severity.</summary>
    [Benchmark]
    public void ChangeBadge() => _badge.Severity = Next() ? InfoBadgeSeverity.Error : InfoBadgeSeverity.Success;

    /// <summary>Changes the validation messages.</summary>
    [Benchmark]
    public void ChangeValidation() => _summary.SummaryState = Next() ? _invalid : _valid;

    /// <summary>Replaces one set of messages with another.</summary>
    [Benchmark]
    public void ChangeMessages() => _summary.SummaryState = Next() ? _otherInvalid : _invalid;

    /// <summary>Alternates between the two values, so that every call is a change.</summary>
    /// <returns>Whether to use the second value.</returns>
    private bool Next() => _second = !_second;
}
