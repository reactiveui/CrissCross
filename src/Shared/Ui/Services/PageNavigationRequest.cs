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

/// <summary>Identifies a typed WPF page navigation target.</summary>
/// <typeparam name="TPage">The page type.</typeparam>
[DebuggerDisplay("PageNavigationRequest: {PageType}")]
public sealed class PageNavigationRequest<TPage>
    where TPage : class
{
    /// <summary>Gets the runtime page type.</summary>
    public Type PageType => typeof(TPage);
}
