// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.XamlTypeInfo;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Runs behavioral checks on the WinUI application thread.</summary>
internal static class WinUiThread
{
    /// <summary>The longest one dispatched check may run.</summary>
    private static readonly TimeSpan TestLimit = TimeSpan.FromMinutes(5);

    /// <summary>The shared application dispatcher startup.</summary>
    private static readonly Lazy<Task<DispatcherQueue>> Queue = new(Start);

    /// <summary>Keeps the dispatcher alive when a tested window closes.</summary>
    private static Window? _lifetimeWindow;

    /// <summary>Starts the application thread, unless it already runs.</summary>
    /// <returns>A task that completes when the application is ready.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Task EnsureStartedAsync() => Queue.Value.WaitAsync(TestLimit);

    /// <summary>Dispatches an asynchronous test to the application thread.</summary>
    /// <param name="action">The test body.</param>
    /// <returns>The completion of the dispatched test.</returns>
    /// <exception cref="InvalidOperationException">The dispatcher rejected the test.</exception>
    internal static async Task Run(Func<Task> action)
    {
        var queue = await Queue.Value.WaitAsync(TestLimit);
        var completed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        if (!queue.TryEnqueue(() => _ = Execute(action, completed)))
        {
            throw new InvalidOperationException("The WinUI dispatcher rejected the test.");
        }

        await completed.Task.WaitAsync(TestLimit);
        GC.KeepAlive(_lifetimeWindow);
    }

    /// <summary>Evaluates an asynchronous property on the application thread.
    /// CsCheck runs asynchronous samples on pool threads, so such a sample has to hop back to the application thread.</summary>
    /// <param name="property">The property.</param>
    /// <returns>Whether the property holds.</returns>
    internal static async Task<bool> Holds(Func<Task<bool>> property)
    {
        var holds = false;
        await Run(async () => holds = await property());
        return holds;
    }

    /// <summary>Completes a test while preserving its errors for the caller.</summary>
    /// <param name="action">The test body.</param>
    /// <param name="completed">The caller's completion source.</param>
    /// <returns>The dispatched operation.</returns>
    private static async Task Execute(Func<Task> action, TaskCompletionSource completed)
    {
        try
        {
            await action();
            completed.SetResult();
        }
        catch (Exception exception)
        {
            completed.SetException(exception);
        }
    }

    /// <summary>Starts an STA application thread.</summary>
    /// <returns>The initialized dispatcher.</returns>
    private static Task<DispatcherQueue> Start()
    {
        var ready = new TaskCompletionSource<DispatcherQueue>(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            try
            {
                WinRT.ComWrappersSupport.InitializeComWrappers();
                Application.Start(arguments =>
                {
                    var queue = DispatcherQueue.GetForCurrentThread();
                    SynchronizationContext.SetSynchronizationContext(new DispatcherQueueSynchronizationContext(queue));
                    _ = new ControlsApplication(() =>
                    {
                        _lifetimeWindow = new();
                        ready.SetResult(queue);
                    });
                });
            }
            catch (Exception exception)
            {
                _ = ready.TrySetException(exception);
            }
        }) { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        return ready.Task;
    }

    /// <summary>
    /// An application with the WinUI control styles, which templated controls such as <see cref="NavigationShell"/>
    /// need. Without the XAML compiler it also supplies the control metadata itself.
    /// </summary>
    /// <param name="launched">Runs once the styles are loaded.</param>
    private sealed class ControlsApplication(Action launched) : Application, IXamlMetadataProvider
    {
        /// <summary>Describes the WinUI control types to the XAML loader.</summary>
        private readonly XamlControlsXamlMetaDataProvider _metadata = new();

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IXamlType GetXamlType(Type type) => Shell(type) ?? _metadata.GetXamlType(type);

        /// <inheritdoc/>
        /// <remarks>
        /// The XAML compiler describes a derived control used in markup. Without that entry the loader takes the shell
        /// for a plain content control and refuses the navigation view's style.
        /// </remarks>
        public IXamlType GetXamlType(string fullName)
        {
            if (fullName == typeof(NavigationShell).FullName)
            {
                return Shell(typeof(NavigationShell))!;
            }

            return fullName == typeof(ReleasingShell).FullName
                ? Shell(typeof(ReleasingShell))!
                : _metadata.GetXamlType(fullName);
        }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public XmlnsDefinition[] GetXmlnsDefinitions() => _metadata.GetXmlnsDefinitions();

        /// <inheritdoc/>
        protected override void OnLaunched(LaunchActivatedEventArgs args)
        {
            Resources.MergedDictionaries.Add(new XamlControlsResources());
            launched();
        }

        /// <summary>Describes a navigation shell, or a control derived from it.</summary>
        /// <param name="type">The type asked about.</param>
        /// <returns>The description, or null for other types.</returns>
        private DerivedControlXamlType? Shell(Type type) =>
            type == typeof(NavigationShell) || type == typeof(ReleasingShell)
                ? new(type, _metadata.GetXamlType(typeof(NavigationView)))
                : null;
    }
}
