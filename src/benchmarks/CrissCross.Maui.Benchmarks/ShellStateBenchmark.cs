// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using BenchmarkDotNet.Attributes;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Dispatching;
using ReactiveUI;
using ReactiveUI.Binding;
using ReactiveUI.Builder;

namespace CrissCross.Maui.Benchmarks;

/// <summary>Measures a shell moving its page stack forward and back.</summary>
[MemoryDiagnoser]
[System.Diagnostics.DebuggerDisplay("ShellStateBenchmark")]
public class ShellStateBenchmark : IDisposable
{
    /// <summary>The shell.</summary>
    private NavigationShell _shell = null!;

    /// <summary>The first page.</summary>
    private ViewPage _first = null!;

    /// <summary>The second page.</summary>
    private ViewPage _second = null!;

    /// <summary>Shows a shell in a window with one page.</summary>
    [GlobalSetup]
    public void Setup()
    {
        _ = DispatcherProvider.SetCurrent(new ImmediateDispatcher());
        _ = RxAppBuilder.CreateReactiveUIBuilder().WithCoreServices().BuildApp();
        RxSchedulers.MainThreadScheduler = ImmediateScheduler.Instance;
        _first = new() { ViewModel = new PageViewModel() };
        _second = new() { ViewModel = new PageViewModel() };
        _shell = new() { Name = "shell-state-benchmark" };
        _shell.Items.Add(new ShellContent { Content = new ContentPage() });
        _shell.Setup();
        _ = new Window(_shell) { Parent = new Application() };
        ((IPageController)_shell).SendAppearing();
        Show(_first);
    }

    /// <summary>Goes to the second page and back.</summary>
    /// <returns>The page returned to.</returns>
    [Benchmark]
    public IRxObject? ForwardAndBack()
    {
        Show(_second);
        return _shell.NavigateBack();
    }

    /// <summary>Removes the shell.</summary>
    [GlobalCleanup]
    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }

    /// <summary>Removes the shell.</summary>
    /// <param name="disposing">Whether to release managed resources.</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!disposing)
        {
            return;
        }

        _shell.Dispose();
    }

    /// <summary>Shows a page.</summary>
    /// <param name="page">The page.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private void Show(ViewPage page) =>
        _shell.Navigate(new((IRxObject)page.ViewModel!, page, null, null, NavigationType.New));

    /// <summary>A view model.</summary>
    [System.Diagnostics.DebuggerDisplay("PageViewModel")]
    public sealed class PageViewModel : RxObject;

    /// <summary>A page that is a view.</summary>
    [System.Diagnostics.DebuggerDisplay("ViewPage")]
    public sealed class ViewPage : ContentPage, IViewFor
    {
        /// <inheritdoc/>
        public object? ViewModel { get; set; }
    }
}
