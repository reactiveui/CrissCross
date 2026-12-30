// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Markup;
using Windows.UI.Text;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Extensions;
#else
using CrissCross.WinUI.UI.Extensions;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="TextBlock"/> that change.</summary>
internal readonly record struct TextBlockState
{
    /// <summary>Gets the template part that shows the text.</summary>
    internal ContentPresenter? Host { get; init; }
}
