// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Controls;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>CheckBoxModern</c>.</summary>
public sealed partial class CheckBoxModernPropertyTests
{
    /// <summary>Verifies Command keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Command_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CheckBoxModern(),
            CheckBoxModern.CommandProperty,
            UiValues.Command,
            static (owner, value) => owner.Command = value,
            static owner => owner.Command)).IsTrue();

    /// <summary>Verifies CommandParameter keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CommandParameter_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CheckBoxModern(),
            CheckBoxModern.CommandParameterProperty,
            UiValues.Content,
            static (owner, value) => owner.CommandParameter = value,
            static owner => owner.CommandParameter)).IsTrue();

    /// <summary>Verifies CommandTarget keeps each value and shares it with its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CommandTarget_RoundTripsThroughItsDependencyProperty() =>
        await Assert.That(await UiProperty.RoundTrips(
            static () => new CheckBoxModern(),
            CheckBoxModern.CommandTargetProperty,
            ObjectValues.InputTargets,
            static (owner, value) => owner.CommandTarget = value,
            static owner => owner.CommandTarget)).IsTrue();

    /// <summary>Verifies disabling a loaded box applies its disabled state after a delay.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DisabledState_IsAppliedWhenTheBoxIsDisabled()
    {
        // Says how far the run got, so a failure names the step that did not happen.
        var seen = "the panel did not load";
        _ = await HoldsAsync();

        await Assert.That(seen).IsEqualTo("reports True True, checked True False True, ignored 0");

        async Task<bool> HoldsAsync()
        {
            using var ignoring = new CheckBoxModern { DisabledState = DisabledState.Ignore, Checked = true };
            using var checking = new CheckBoxModern { DisabledState = DisabledState.Checked };
            using var clearing = new CheckBoxModern { DisabledState = DisabledState.UnChecked, Checked = true };
            var panel = new System.Windows.Controls.StackPanel();
            _ = panel.Children.Add(ignoring);
            _ = panel.Children.Add(checking);
            _ = panel.Children.Add(clearing);
            var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
            panel.Loaded += (_, _) => loaded.TrySetResult();
            var window = new System.Windows.Window { Content = panel };
            try
            {
                window.Show();
                if (!await UiWait.Within(loaded.Task))
                {
                    return false;
                }

                await System.Windows.Threading.Dispatcher.Yield(System.Windows.Threading.DispatcherPriority.ApplicationIdle);
                var ignored = 0;
                var checkedReport = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                var clearedReport = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                ignoring.ValueChanged += (_, _) => ignored++;
                checking.ValueChanged += (_, _) => checkedReport.TrySetResult();
                clearing.ValueChanged += (_, _) => clearedReport.TrySetResult();

                // The ignoring box is disabled first, so its delay has passed once the others report.
                ignoring.IsEnabled = false;
                checking.IsEnabled = false;
                clearing.IsEnabled = false;
                var checkedArrived = await UiWait.Within(checkedReport.Task);
                var clearedArrived = await UiWait.Within(clearedReport.Task);
                seen = $"reports {checkedArrived} {clearedArrived}, checked {checking.Checked} {clearing.Checked} {ignoring.Checked}, ignored {ignored}";
                return true;
            }
            finally
            {
                window.Close();
            }
        }
    }
}
