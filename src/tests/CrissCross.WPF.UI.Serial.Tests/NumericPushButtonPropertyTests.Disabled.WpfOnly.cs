// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks what a loaded button does with its readings and when it is disabled.</summary>
public sealed partial class NumericPushButtonPropertyTests
{
    /// <summary>Verifies a loaded button reports its reading, and disabling it for a while closes its keypad.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Disabled_ForAWhile_ClosesTheKeypad()
    {
        var button = new ProbeButton { Minimum = 0, Maximum = Range, Value = Limit, Command = new RecordingCommand(true) };
        var bare = new ProbeButton { Command = new RecordingCommand(true) };
        button.BeginInit();
        button.EndInit();
        bare.BeginInit();
        bare.EndInit();
        List<double> exact = [];
        List<float> rounded = [];
        using var first = button.ValueDoubleObservable.Subscribe(new ActionObserver<NumberPadReading<double>>(x => exact.Add(x.Value)));
        using var second = button.ValueSingleObservable.Subscribe(new ActionObserver<NumberPadReading<float>>(x => rounded.Add(x.Value)));
        button.RaiseEvent(new(FrameworkElement.LoadedEvent));
        bare.RaiseEvent(new(FrameworkElement.LoadedEvent));

        // Disabled and enabled again before the time is up, and a button that never opened a keypad.
        bare.IsEnabled = false;
        var earlier = Keypads();
        ((ICommand)button.ShowKeypad!).Execute(null);
        var keypad = await OpenedKeypad(earlier);

        button.IsEnabled = true;
        button.IsEnabled = false;
        var closed = await UiWait.Until(keypad, () => keypad.Visibility == Visibility.Collapsed, UIElement.VisibilityProperty);
        button.Dispose();
        bare.Dispose();

        await Assert.That($"{string.Join(',', exact)} {string.Join(',', rounded)} {closed}").IsEqualTo("50 50 True");
    }
}
