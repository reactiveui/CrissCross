// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Resources;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="ResourceAccessor"/> that change.</summary>
internal readonly record struct ResourceAccessorState
{
    /// <summary>Gets the resource lookup created on the first request.</summary>
    internal ResourceManager? ResourceManager { get; init; }
}
