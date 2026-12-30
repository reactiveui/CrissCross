// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Controls;
using ReactiveUI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>What <see cref="TextInputs"/> needs from a text box.</summary>
internal interface ITextInputHost : ITextInput
{
    /// <summary>Gets the text of the box.</summary>
    string Text { get; }

    /// <summary>Gets a value indicating whether the box or a part of it has the keyboard.</summary>
    bool IsKeyboardFocusWithin { get; }

    /// <summary>Sets a property without replacing its binding.</summary>
    /// <param name="dp">The property.</param>
    /// <param name="value">The value.</param>
    void SetCurrentValue(DependencyProperty dp, object value);

    /// <summary>Runs when the placeholder is switched on or off.</summary>
    void PlaceholderEnabledChanged();
}
