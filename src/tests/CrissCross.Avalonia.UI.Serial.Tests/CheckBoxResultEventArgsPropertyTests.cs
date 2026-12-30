// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="CheckBoxResultEventArgs"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class CheckBoxResultEventArgsPropertyTests
{
    /// <summary>Checks the data holds what it was given, through the constructor or the setters.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Values_AreKept()
    {
        Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (clicked, isChecked) =>
            {
                var made = new CheckBoxResultEventArgs(clicked, isChecked);
                var set = new CheckBoxResultEventArgs { UserClicked = clicked, Checked = isChecked };
                return made.UserClicked == clicked && made.Checked == isChecked && set.UserClicked == clicked && set.Checked == isChecked;
            },
            threads: 1);

        await Assert.That(new CheckBoxResultEventArgs().Checked).IsFalse();
    }
}
