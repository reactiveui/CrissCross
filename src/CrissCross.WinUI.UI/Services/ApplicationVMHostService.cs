// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.Extensions.Hosting;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>Opens the navigation window and displays the initial view for a view model at host startup.</summary>
/// <typeparam name="TWindow">The window type to look for before opening a new window.</typeparam>
/// <typeparam name="TViewModel">The view model type used to select the initial view.</typeparam>
/// <param name="serviceProvider">The provider that supplies the registered navigation window.</param>
/// <remarks>
/// Initializes a new instance of the <see cref="ApplicationVMHostService{TWindow,TViewModel}"/> class.
/// </remarks>
/// <seealso cref="IHostedService" />
[DebuggerDisplay("ApplicationVMHostService: {_state.NavigationWindow}")]
public sealed class ApplicationVMHostService<TWindow, TViewModel>(IServiceProvider serviceProvider) : IHostedService
    where TWindow : Window, INavigationHostWindow
    where TViewModel : class, IRxObject, new()
{
    /// <summary>The values that change.</summary>
    private ApplicationVMHostServiceState _state;

    /// <summary>Opens the initial view if the application does not already have a window of the requested type.</summary>
    /// <param name="cancellationToken">The host startup token. This implementation does not use it.</param>
    /// <returns>A task that completes after checking for the window and requesting navigation if needed.</returns>
    /// <exception cref="InvalidOperationException">No navigation window is registered when one is needed.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task StartAsync(CancellationToken cancellationToken) => HandleActivationAsync();

    /// <summary>Completes shutdown without closing the navigation window.</summary>
    /// <param name="cancellationToken">The host shutdown token. This implementation does not use it.</param>
    /// <returns>A completed task.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    /// <summary>Shows the registered navigation window if needed and requests the initial view by view model type.</summary>
    /// <returns>A task that completes after checking for the window and requesting navigation if needed.</returns>
    /// <exception cref="InvalidOperationException">No navigation window is registered when one is needed.</exception>
    private async Task HandleActivationAsync()
    {
        await Task.CompletedTask;

        if (ApplicationWindowActivation.ResolveMissingWindow<TWindow, INavigationHostWindow>(UiApplication.Current.Windows, serviceProvider) is { } navigationWindow)
        {
            _state = _state with { NavigationWindow = navigationWindow };

            UiApplication.Current.RegisterWindow((Window)navigationWindow);

            // A named window is ready for requests before its first activation.
            if (string.IsNullOrWhiteSpace(navigationWindow.HostName))
            {
                navigationWindow.HostName = typeof(TWindow).Name;
            }

            navigationWindow.Activate();

            navigationWindow.NavigateToView(new NavigationKeyRequest<TViewModel>());
        }

        await Task.CompletedTask;
    }
}
