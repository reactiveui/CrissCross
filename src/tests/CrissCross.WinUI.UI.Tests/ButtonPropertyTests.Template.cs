// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>Button</c>.</summary>
public sealed partial class ButtonPropertyTests
{
    /// <summary>Applying a template again keeps what the button was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_KeepsTheContent() =>
        await Assert.That(await UiProperty.Sample(
            static () => new TemplateProbe(),
            Gen.Select(UiValues.Text, Gen.Int[1, 4], Drawn.Of),
            static (button, input) =>
            {
                var (content, times) = input;
                button.Content = content;
                for (var i = 0; i < times; i++)
                {
                    button.Apply();
                }

                return Equals(button.Content, content);
            })).IsTrue();

    /// <summary>Applies the template.</summary>
    private sealed class TemplateProbe : Button
    {
        /// <summary>Applies the template again.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Apply() => OnApplyTemplate();
    }
}
