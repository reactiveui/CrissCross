// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>A scrolling control that can pass wheel input it cannot use to a parent.</summary>
public interface IScrollSpillControl
{
    /// <summary>Gets or sets a value indicating whether blocked inner scrolling is passed to a parent.</summary>
    bool IsScrollSpillEnabled { get; set; }
}
