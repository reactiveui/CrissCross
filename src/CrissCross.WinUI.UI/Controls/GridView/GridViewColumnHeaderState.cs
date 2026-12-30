// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="GridViewColumnHeader"/> that change.</summary>
internal readonly record struct GridViewColumnHeaderState
{
    /// <summary>Gets the resize handle of the current template.</summary>
    internal Thumb? Gripper { get; init; }

    /// <summary>Gets the value of <c>Column</c>.</summary>
    internal GridViewColumn? Column { get; init; }

    /// <summary>Gets the value of <c>IsResizing</c>.</summary>
    internal bool IsResizing { get; init; }
}
