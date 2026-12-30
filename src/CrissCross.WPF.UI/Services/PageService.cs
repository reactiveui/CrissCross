// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <content>The part of the page service that is specific to WPF.</content>
[DebuggerDisplay("{ToString(),nq}")]
public sealed partial class PageService
{
    /// <summary>The message for a page type that is not a control.</summary>
    private const string NotAControlMessage = "The page should be a WPF control.";
}
