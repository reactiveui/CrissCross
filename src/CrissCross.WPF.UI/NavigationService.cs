// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>A service that provides methods related to navigation.</summary>
/// <param name="serviceProvider">Service provider providing page instances.</param>
/// <remarks>
/// Initializes a new instance of the <see cref="NavigationService"/> class.
/// </remarks>
[DebuggerDisplay("{ToString(),nq}")]
public partial class NavigationService(IServiceProvider serviceProvider) : INavigationService
{
    /// <summary>The values that change while the instance is in use.</summary>
    /// <summary>The parameter name reported when no navigation control is set.</summary>
    private const string NavigationControlParameter = "_navigationControl";

    /// <summary>The parameter name reported when no page service is set.</summary>
    private const string PageServiceParameter = "_pageService";

    /// <inheritdoc />
    public INavigationView GetNavigationControl() =>
        _state.NavigationControl ?? throw new ArgumentNullException(NavigationControlParameter);

    /// <summary>Throws if navigation control is null.</summary>
    /// <exception cref="ArgumentNullException">Navigation control.</exception>
    protected void ThrowIfNavigationControlIsNull()
    {
        if (_state.NavigationControl is not null)
        {
            return;
        }

        throw new ArgumentNullException(NavigationControlParameter);
    }

    /// <summary>Throws if page service is null.</summary>
    /// <exception cref="ArgumentNullException">_pageService.</exception>
    protected void ThrowIfPageServiceIsNull()
    {
        if (_state.PageService is not null)
        {
            return;
        }

        throw new ArgumentNullException(PageServiceParameter);
    }
}
