// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI;
#else
namespace CrissCross.Avalonia.UI;
#endif

/// <summary>A service that provides methods related to navigation.</summary>
/// <param name="serviceProvider">Service provider providing page instances.</param>
/// <remarks>
/// Initializes a new instance of the <see cref="NavigationService"/> class.
/// </remarks>
[System.Diagnostics.DebuggerDisplay("NavigationService: {_state.NavigationControl}")]
public partial class NavigationService(IServiceProvider serviceProvider) : INavigationService
{
    /// <summary>The name an exception gives for a missing navigation control.</summary>
    private const string NavigationControlName = "_navigationControl";

    /// <inheritdoc />
    public INavigationView GetNavigationControl() =>
        _state.NavigationControl ?? throw new ArgumentNullException(NavigationControlName);

    /// <summary>Throws if navigation control is null.</summary>
    /// <exception cref="ArgumentNullException">Navigation control.</exception>
    protected void ThrowIfNavigationControlIsNull()
    {
        if (_state.NavigationControl is not null)
        {
            return;
        }

        throw new ArgumentNullException(NavigationControlName);
    }

    /// <summary>Throws if page service is null.</summary>
    /// <exception cref="ArgumentNullException">_pageService.</exception>
    protected void ThrowIfPageServiceIsNull()
    {
        if (_state.PageService is not null)
        {
            return;
        }

        throw new ArgumentNullException("_pageService");
    }
}
