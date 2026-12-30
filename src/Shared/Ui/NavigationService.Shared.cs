// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_AVALONIA && REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;

namespace CrissCross.Reactive.Avalonia.UI;
#elif CRISSCROSS_AVALONIA
using CrissCross.Avalonia.UI.Controls;

namespace CrissCross.Avalonia.UI;
#elif CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public partial class NavigationService
{
    /// <summary>The values that change while the instance is in use.</summary>
    private NavigationServiceState _state;

    /// <inheritdoc />
    public void SetNavigationControl(INavigationView navigation)
    {
        _state = _state with { NavigationControl = navigation };

        if (_state.PageService is not null)
        {
            _state.NavigationControl.SetPageService(_state.PageService);

            return;
        }

        _state.NavigationControl.SetServiceProvider(serviceProvider);
    }

    /// <inheritdoc />
    public void SetPageService(IPageService pageService)
    {
        ArgumentExceptionHelper.ThrowIfNull(pageService);
        _state = _state with { PageService = pageService };
        if (_state.NavigationControl is null)
        {
            return;
        }

        _state.NavigationControl.SetPageService(pageService);

        // The control asks a service provider first, and it may have one already.
        _state.NavigationControl.SetServiceProvider(new PageServiceProvider(pageService));
    }

    /// <inheritdoc />
    public bool Navigate(Type pageType)
    {
        ThrowIfNavigationControlIsNull();

        return _state.NavigationControl!.Navigate(pageType);
    }

    /// <inheritdoc />
    public bool Navigate(Type pageType, object? dataContext)
    {
        ThrowIfNavigationControlIsNull();

        return _state.NavigationControl!.Navigate(pageType, dataContext);
    }

    /// <inheritdoc />
    public bool Navigate(string pageIdOrTargetTag)
    {
        ThrowIfNavigationControlIsNull();

        return _state.NavigationControl!.Navigate(pageIdOrTargetTag);
    }

    /// <inheritdoc />
    public bool Navigate(string pageIdOrTargetTag, object? dataContext)
    {
        ThrowIfNavigationControlIsNull();

        return _state.NavigationControl!.Navigate(pageIdOrTargetTag, dataContext);
    }

    /// <inheritdoc />
    public bool GoBack()
    {
        ThrowIfNavigationControlIsNull();

        return _state.NavigationControl!.GoBack();
    }

    /// <inheritdoc />
    public bool GoForward()
    {
        ThrowIfNavigationControlIsNull();

        return _state.NavigationControl!.GoForward();
    }

    /// <inheritdoc />
    public bool NavigateWithHierarchy(Type pageType)
    {
        ThrowIfNavigationControlIsNull();

        return _state.NavigationControl!.NavigateWithHierarchy(pageType);
    }

    /// <inheritdoc />
    public bool NavigateWithHierarchy(Type pageType, object? dataContext)
    {
        ThrowIfNavigationControlIsNull();

        return _state.NavigationControl!.NavigateWithHierarchy(pageType, dataContext);
    }

    /// <summary>Supplies the pages of a page service to a control that asks for a service provider.</summary>
    /// <param name="pageService">The page service.</param>
    private sealed class PageServiceProvider(IPageService pageService) : IServiceProvider
    {
        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public object? GetService(Type serviceType) => pageService.GetPage(serviceType);
    }
}
