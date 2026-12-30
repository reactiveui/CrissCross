// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Resolves navigation pages from the application's registered services.</summary>
/// <param name="serviceProvider">The provider to query for each requested page type.</param>
/// <remarks>
/// Initializes a new instance of the <see cref="PageService"/> class.
/// </remarks>
public sealed partial class PageService(IServiceProvider serviceProvider) : IPageService
{
    /// <inheritdoc />
    public T? GetPage<T>(PageNavigationRequest<T> request)
        where T : class => (T?)serviceProvider.GetService(CheckIsFrameworkElement(request.PageType));

    /// <inheritdoc />
    public FrameworkElement? GetPage(Type pageType) =>
        serviceProvider.GetService(CheckIsFrameworkElement(pageType)) as FrameworkElement;

    /// <summary>Verifies that a requested page type is a framework element of the UI framework.</summary>
    /// <param name="pageType">The requested page type.</param>
    /// <returns>The validated page type.</returns>
    /// <exception cref="InvalidOperationException">The type does not derive from <see cref="FrameworkElement"/> and is not that type itself.</exception>
    private static Type CheckIsFrameworkElement(Type pageType)
    {
        if (!typeof(FrameworkElement).IsAssignableFrom(pageType))
        {
            throw new InvalidOperationException(NotAControlMessage);
        }

        return pageType;
    }
}
