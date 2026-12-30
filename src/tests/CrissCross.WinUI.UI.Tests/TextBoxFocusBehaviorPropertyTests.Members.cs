// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using NativeTextBox = Microsoft.UI.Xaml.Controls.TextBox;
using TextBoxFocusBehavior = CrissCross.Reactive.WinUI.UI.Behaviors.TextBoxFocusBehavior;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using NativeTextBox = Microsoft.UI.Xaml.Controls.TextBox;
using TextBoxFocusBehavior = CrissCross.WinUI.UI.Behaviors.TextBoxFocusBehavior;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>TextBoxFocusBehavior</c>.</summary>
public sealed partial class TextBoxFocusBehaviorPropertyTests
{
    /// <summary>The behaviour set on a text box is read back from that box only.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetBehavior_AttachesTheBehaviourToOneTextBox() =>
        await Assert.That(await UiProperty.Sample(
            static () => new NativeTextBox(),
            Gen.Bool,
            static (box, attach) =>
            {
                var behavior = attach ? new TextBoxFocusBehavior() : null;
                TextBoxFocusBehavior.SetBehavior(box, behavior);
                return ReferenceEquals(TextBoxFocusBehavior.GetBehavior(box), behavior)
                    && ReferenceEquals(box.GetValue(TextBoxFocusBehavior.BehaviorProperty), behavior)
                    && TextBoxFocusBehavior.GetBehavior(new()) is null;
            })).IsTrue();
}
