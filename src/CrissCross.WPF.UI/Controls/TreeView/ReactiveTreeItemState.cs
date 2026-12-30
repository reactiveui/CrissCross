// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using ReactiveList.Reactive.Collections;
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The values that change while the instance is in use.</summary>
/// <param name="Parent">The parent node, or null for a root or a node whose parent has not been linked.</param>
internal readonly record struct ReactiveTreeItemState(
    ReactiveTreeItem? Parent);
