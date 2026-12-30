// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Input;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// The box a <see cref="RichTextBox"/> takes typing in, which keeps its caret and selection while focus is elsewhere. It looks like a
/// <see cref="TextBox"/>, which moves its caret to the end of the text each time it gets focus.
/// </summary>
internal sealed class RichTextEditingBox : global::Avalonia.Controls.TextBox
{
    /// <summary>Initializes a new instance of the <see cref="RichTextEditingBox"/> class.</summary>
    public RichTextEditingBox() => ClearSelectionOnLostFocus = false;

    /// <inheritdoc/>
    protected override Type StyleKeyOverride => typeof(TextBox);

    /// <inheritdoc/>
    protected override void OnGotFocus(FocusChangedEventArgs e)
    {
        // A box of one line selects all its text when tabbed into, so it is not told the Tab key brought focus.
        base.OnGotFocus(
            e is { NavigationMethod: NavigationMethod.Tab }
                ? new FocusChangedEventArgs(GotFocusEvent) { Source = e.Source, KeyModifiers = e.KeyModifiers }
                : e);
    }
}
