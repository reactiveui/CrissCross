// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>A view that turns off the content transition.</summary>
[ViewContract("still")]
internal partial class StillTestView : TestView, INavigationAnimationPreference
{
    /// <inheritdoc/>
    public bool AnimatesNavigation => false;
}
