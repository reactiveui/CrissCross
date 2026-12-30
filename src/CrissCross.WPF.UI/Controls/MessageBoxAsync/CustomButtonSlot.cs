// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>One of the places a message box has for a custom button.</summary>
/// <param name="Command">The command the button runs.</param>
/// <param name="Assign">Keeps the button made for this place.</param>
internal readonly record struct CustomButtonSlot(ICommand? Command, Action<Button> Assign);
