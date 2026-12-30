// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.ControlRules;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.Maui.UI.Controls;
#else
namespace CrissCross.Maui.UI.Controls;
#endif

/// <summary>How the command buttons follow the command they run.</summary>
internal static class CommandStateButtonOperations
{
    /// <summary>Moves the state on when the command starts or stops.</summary>
    /// <param name="bindable">The button.</param>
    /// <param name="_">Whether the command ran before.</param>
    /// <param name="newValue">Whether the command runs now.</param>
    internal static void IsExecutingChanged(BindableObject bindable, object _, object newValue)
    {
        var button = (ICommandStateButton)bindable;
        button.State = CommandButtonTransitions.Next((bool)newValue, button.State);
    }
}
