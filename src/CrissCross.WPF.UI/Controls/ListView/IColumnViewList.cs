// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>A list that reports whether it shows its items in columns.</summary>
public interface IColumnViewList : IDisposable
{
    /// <summary>Gets or sets which view the list is showing.</summary>
    ListViewViewState ViewState { get; set; }

    /// <summary>Gets or sets the view of the list.</summary>
    ViewBase View { get; set; }
}
