// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using System.Runtime.CompilerServices;

namespace CrissCross.Reactive.WinUI.UI.Configuration;
#elif CRISSCROSS_WINUI
using System.Runtime.CompilerServices;

namespace CrissCross.WinUI.UI.Configuration;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Configuration;
#else
namespace CrissCross.WPF.UI.Configuration;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
public sealed partial record PropertyOperationData
{
    /// <summary>What the callbacks may change.</summary>
    private OperationState _state = new(Value, false);

    /// <summary>Gets the value to save or restore.</summary>
    public object? Value
    {
        get => _state.Value;
        init => _state = _state with { Value = value };
    }

    /// <summary>Gets a value indicating whether to cancel this property operation.</summary>
    public bool Cancel
    {
        get => _state.Cancel;
        init => _state = _state with { Cancel = value };
    }

    /// <summary>Replaces the value that the operation saves or restores. Call it from a property callback.</summary>
    /// <param name="value">The replacement value.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ReplaceValue(object? value) => _state = _state with { Value = value };

    /// <summary>Cancels the save or restore of this property. Call it from a property callback.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void CancelOperation() => _state = _state with { Cancel = true };
}
