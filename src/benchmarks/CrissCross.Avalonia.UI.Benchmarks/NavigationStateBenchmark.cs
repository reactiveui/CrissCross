// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Avalonia.Threading;
using BenchmarkDotNet.Attributes;
using CrissCross.Avalonia.UI.Controls;
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Benchmarks;

/// <summary>Measures building the navigation view and moving between its pages.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("NavigationStateBenchmark")]
public class NavigationStateBenchmark
{
    /// <summary>The width and height of the windows.</summary>
    private const int Side = 600;

    /// <summary>The tag of the first page.</summary>
    private const string First = "first";

    /// <summary>The tag of the second page.</summary>
    private const string Second = "second";

    /// <summary>The view that is navigated.</summary>
    private NavigationView _view = null!;

    /// <summary>Whether the next call goes to the other page.</summary>
    private bool _odd;

    /// <summary>Shows the view that is navigated.</summary>
    /// <returns>A task that completes when everything is ready.</returns>
    /// <exception cref="InvalidOperationException">The view does not navigate.</exception>
    [GlobalSetup]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task SetupAsync() => HeadlessUi.RunAsync(() =>
    {
        _view = Build();
        _ = Show(_view);
        if (_view.Navigate(First) && _view.Navigate(Second))
        {
            return;
        }

        throw new InvalidOperationException("The view does not navigate.");
    });

    /// <summary>Builds a navigation view on screen once.</summary>
    /// <returns>A task for the work.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task CreateNavigationAsync() => HeadlessUi.RunAsync(static () => Show(Build()).Close());

    /// <summary>Goes to the other page.</summary>
    /// <returns>A task for the work.</returns>
    [Benchmark]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task NavigateAsync() => HeadlessUi.RunAsync(() =>
    {
        _odd = !_odd;
        _ = _view.Navigate(_odd ? First : Second);
        Dispatcher.UIThread.RunJobs();
    });

    /// <summary>Makes a view with two pages.</summary>
    /// <returns>The view.</returns>
    private static NavigationView Build()
    {
        var view = new NavigationView();
        _ = view.MenuItems.Add(new NavigationViewItem { Content = "First", TargetPageTag = First, TargetPageType = typeof(Page), TargetPageFactory = static () => new Page() });
        _ = view.MenuItems.Add(new NavigationViewItem { Content = "Second", TargetPageTag = Second, TargetPageType = typeof(Page), TargetPageFactory = static () => new Page() });
        return view;
    }

    /// <summary>Shows content in a new window and lays it out.</summary>
    /// <param name="content">The content.</param>
    /// <returns>The window.</returns>
    private static Window Show(global::Avalonia.Controls.Control content)
    {
        var window = new Window { Content = content, Width = Side, Height = Side };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        return window;
    }
}
