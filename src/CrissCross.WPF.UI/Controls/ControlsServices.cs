// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Used to initialize the library controls with static values.</summary>
public static class ControlsServices
{
    /// <summary>The values that change after start up.</summary>
    private static ControlsServicesState _state;

    /// <summary>Gets the ControlsServiceProvider value.</summary>
    internal static IServiceProvider? ControlsServiceProvider
    {
        get => _state.ServiceProvider;
    }

    /// <summary>Accepts a ServiceProvider for configuring dependency injection.</summary>
    /// <param name="serviceProvider">The service provider.</param>
    public static void Initialize(IServiceProvider serviceProvider)
    {
        ArgumentExceptionHelper.ThrowIfNull(serviceProvider);
        _state = _state with { ServiceProvider = serviceProvider };
    }
}
