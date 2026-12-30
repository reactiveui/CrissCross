// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Microsoft.UI.Xaml.Input;
using Windows.UI.Text;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="AccessText"/> that change.</summary>
internal readonly record struct AccessTextState
{
    /// <summary>Gets the run with the access key.</summary>
    internal Run? KeyRun { get; init; }

    /// <summary>Gets the control that has the access key.</summary>
    internal Control? KeyOwner { get; init; }

    /// <summary>Gets the access key that this text gave to the control around it.</summary>
    internal string Key { get; init; }
}
