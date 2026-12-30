// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The resource keys of the templates of a pane display mode.</summary>
/// <param name="Template">The key of the view template.</param>
/// <param name="ItemTemplate">The key of the item template.</param>
internal readonly record struct NavigationTemplateKeys(string Template, string ItemTemplate);
