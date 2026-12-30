// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>NumberBox</c>.</summary>
public sealed partial class NumberBoxPropertyTests
{
    /// <summary>Verifies raising the routed event calls the ValueChanged handlers until they are removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ValueChanged_ReachesItsHandlers() =>
        await Assert.That(await UiProperty.Sample(
            static () => new NumberBox(),
            UiValues.Count,
            static (owner, times) =>
            {
                var calls = 0;
                EventHandler<RoutedEventArgs> handler = (_, _) => calls++;
                owner.ValueChanged += handler;
                for (var i = 0; i < times; i++)
                {
                    owner.RaiseEvent(new(NumberBox.ValueChangedEvent));
                }

                owner.ValueChanged -= handler;
                owner.RaiseEvent(new(NumberBox.ValueChangedEvent));
                return calls == times;
            })).IsTrue();

    /// <summary>Verifies only the inline placement shows the step buttons beside the text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SpinButtonPlacementMode_ShowsTheInlineButtons() =>
        await Assert.That(TemplateProbe.Shown(
            new NumberBox(),
            static box =>
            {
                foreach (var mode in Enum.GetValues<NumberBoxSpinButtonPlacementMode>())
                {
                    box.SpinButtonPlacementMode = mode;
                    box.UpdateLayout();
                    var shown = mode == NumberBoxSpinButtonPlacementMode.Inline
                        ? Visibility.Visible
                        : Visibility.Collapsed;
                    if (TemplateProbe.Part<UIElement>(box, "InlineIncrementButton").Visibility != shown
                        || TemplateProbe.Part<UIElement>(box, "InlineDecrementButton").Visibility != shown)
                    {
                        return false;
                    }
                }

                return true;
            })).IsTrue();
}
