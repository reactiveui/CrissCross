// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.ObjectModel;
using Microsoft.UI.Xaml.Controls;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="TreeGrid"/> that change.</summary>
internal readonly record struct TreeGridState
{
    /// <summary>Gets the control that shows the headers in the current template.</summary>
    internal ItemsControl? HeadersPart { get; init; }
}
