// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive;
#else
namespace CrissCross;
#endif

/// <summary>Lets a view say whether a navigation host animates it into view. A view without it is animated.</summary>
public interface INavigationAnimationPreference
{
    /// <summary>Gets a value indicating whether the host shows the view with a transition.</summary>
    bool AnimatesNavigation { get; }
}
