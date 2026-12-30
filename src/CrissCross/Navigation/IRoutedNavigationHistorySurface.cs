// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>A navigation surface that keeps views of its own and needs to know when the history lets one go.</summary>
public interface IRoutedNavigationHistorySurface : IRoutedNavigationSurface
{
    /// <summary>Receives the views that no history entry holds any more, after the history dropped its oldest entries.</summary>
    /// <param name="views">The views, oldest first. For a navigation this is called before the new view is shown.</param>
    void ReleaseViews(IReadOnlyList<IViewFor> views);
}
