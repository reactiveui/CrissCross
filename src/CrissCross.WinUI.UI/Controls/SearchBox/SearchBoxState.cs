// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="SearchBox"/> that change.</summary>
internal readonly record struct SearchBoxState
{
    /// <summary>Gets the template part that edits the text.</summary>
    internal Microsoft.UI.Xaml.Controls.TextBox? TextBox { get; init; }

    /// <summary>Gets the template part that clears the text.</summary>
    internal Microsoft.UI.Xaml.Controls.Button? ClearButton { get; init; }
}
