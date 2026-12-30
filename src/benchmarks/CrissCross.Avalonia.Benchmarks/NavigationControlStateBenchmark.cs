// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using Avalonia;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.Headless;
using Avalonia.Themes.Fluent;
using Avalonia.Threading;
using BenchmarkDotNet.Attributes;
using ReactiveUI.Avalonia;
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.Benchmarks;

/// <summary>Measures the content transition and the host name of the navigation controls on the headless platform.</summary>
/// <remarks>The dispatcher belongs to the thread that runs the setup, so run one benchmark of this class in each process.</remarks>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("NavigationControlStateBenchmark")]
public class NavigationControlStateBenchmark : IDisposable
{
    /// <summary>The window that shows the transitioning control.</summary>
    private Window _window = null!;

    /// <summary>The control.</summary>
    private ReactiveTransitioningContentControl _control = null!;

    /// <summary>The navigation window whose host name changes.</summary>
    private NavigationWindow _navigationWindow = null!;

    /// <summary>The window that new user controls join.</summary>
    private Window _userControlWindow = null!;

    /// <summary>The first content.</summary>
    private object _first = null!;

    /// <summary>The second content.</summary>
    private object _second = null!;

    /// <summary>Starts the headless platform and shows the controls.</summary>
    [GlobalSetup]
    public void Setup()
    {
        _ = AppBuilder.Configure<Application>()
            .AfterSetup(static builder => builder.Instance!.Styles.Add(new FluentTheme()))
            .UseHeadless(new())
            .UseReactiveUI(static _ => { })
            .SetupWithoutStarting();
        _first = "first";
        _second = "second";
        _control = new()
        {
            Content = _first,
            Template = new FuncControlTemplate<ReactiveTransitioningContentControl>(static (_, scope) =>
            {
                var primary = new ContentPresenter { Name = "PART_ContentPresenter" };
                var secondary = new ContentPresenter { Name = "PART_ContentPresenter2" };
                scope.Register(primary.Name, primary);
                scope.Register(secondary.Name, secondary);
                return new global::Avalonia.Controls.Panel { Children = { primary, secondary } };
            }),
        };
        _window = new() { Content = _control };
        _window.Show();
        Dispatcher.UIThread.RunJobs();
        _navigationWindow = new();
        _userControlWindow = new();
        _userControlWindow.Show();
        Dispatcher.UIThread.RunJobs();
    }

    /// <summary>Closes the windows.</summary>
    [GlobalCleanup]
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Changes the content twice, which moves between the two presenters and back.</summary>
    /// <returns>The content.</returns>
    [Benchmark]
    public object? ChangeContent()
    {
        _control.Content = _second;
        _control.Content = _first;
        return _control.Content;
    }

    /// <summary>Renames the navigation host of a window twice.</summary>
    /// <returns>The name.</returns>
    [Benchmark]
    public string? RenameHost()
    {
        _navigationWindow.HostName = "benchmark-second";
        _navigationWindow.HostName = "benchmark-first";
        return _navigationWindow.HostName;
    }

    /// <summary>Creates a navigation user control, which builds its frame and registers it as a host.</summary>
    /// <returns>The frame.</returns>
    /// <exception cref="InvalidOperationException">The control did not initialize.</exception>
    [Benchmark]
    public ViewModelRoutedViewHost CreateUserControl()
    {
        // A control initializes when it joins a window.
        var control = new NavigationUserControl { Name = "benchmark-user-control" };
        _userControlWindow.Content = control;
        Dispatcher.UIThread.RunJobs();
        var frame = control.NavigationFrame ?? throw new InvalidOperationException("The control did not initialize.");
        _userControlWindow.Content = null;
        return frame;
    }

    /// <summary>Closes the windows.</summary>
    /// <param name="disposing">Whether to release managed resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
            return;
        }

        _control.Dispose();
        _window.Close();
        _navigationWindow.Close();
        _userControlWindow.Close();
    }
}
