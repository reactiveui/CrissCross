// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Collections.Generic;

namespace CrissCross.ControlRules;

/// <summary>Keeps the pages a navigation view has made.</summary>
internal static class NavigationPages
{
    /// <summary>Gets the page of a type, making it when none is kept.</summary>
    /// <param name="pages">The kept pages.</param>
    /// <param name="pageType">The type asked for.</param>
    /// <param name="isKept">Whether this page is kept between visits.</param>
    /// <param name="create">Makes the page. A null result is not kept, so the next visit tries again.</param>
    /// <returns>The page, or null when there is no type or none could be made.</returns>
    internal static object? Remember(Dictionary<Type, object> pages, Type? pageType, bool isKept, Func<object?> create)
    {
        if (pageType is null)
        {
            return null;
        }

        if (!isKept)
        {
            return create();
        }

        if (pages.TryGetValue(pageType, out var kept))
        {
            return kept;
        }

        // The factory may navigate and so change the pages, which rules out holding a reference into them.
        var page = create();
        if (page is not null)
        {
            pages[pageType] = page;
        }

        return page;
    }
}
