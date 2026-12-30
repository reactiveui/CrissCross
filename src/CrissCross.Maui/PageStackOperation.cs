// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Maui;
#else
namespace CrissCross.Maui;
#endif

/// <summary>Identifies how the platform page stack moves to show a view.</summary>
internal enum PageStackOperation
{
    /// <summary>Remove every page above the root page.</summary>
    PopToRoot = 0,

    /// <summary>Remove the top page.</summary>
    Pop = 1,

    /// <summary>Add a page.</summary>
    Push = 2,
}
