// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks what follows from a change of size, symbol or command answer.</summary>
public sealed partial class CheckBoxModernPropertyTests
{
    /// <summary>Verifies a click changes the box only when its command allows it, and watchers hear each change.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Click_MovesOnlyWhenTheCommandAllows()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Enum<DisabledState>(), Gen.Bool, Drawn.Of).Sample(
                static (state, allowed) =>
                {
                    var command = new SwitchedCommand { Allowed = allowed };
                    using var box = new ProbeCheckBox { Command = command, DisabledState = state };
                    var heard = 0;
                    using var watcher = box.IsChecked.Subscribe(new ActionObserver<CheckBoxResultEventArgs>(_ => heard++));
                    box.Click();
                    return box.Checked == allowed && heard == (allowed ? 1 : 0) && command.Runs == heard;
                },
                iter: 20,
                threads: 1);
            return true;
        }
    }
}
