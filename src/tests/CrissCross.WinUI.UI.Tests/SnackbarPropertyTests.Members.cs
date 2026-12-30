// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using Snackbar = CrissCross.Reactive.WinUI.UI.Controls.Snackbar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using Snackbar = CrissCross.WinUI.UI.Controls.Snackbar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>Snackbar</c>.</summary>
public sealed partial class SnackbarPropertyTests
{
    /// <summary>Each snackbar keeps its own template command in the dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TemplateButtonCommandProperty_HoldsTheCommandOfEachSnackbar() =>
        await Assert.That(static () => Gen.Int[2, 4].Sample(
                static count =>
                {
                    HashSet<object> commands = [with(ReferenceEqualityComparer.Instance)];
                    for (var index = 0; index < count; index++)
                    {
                        var snackbar = new Snackbar(new());
                        var command = snackbar.GetValue(Snackbar.TemplateButtonCommandProperty);
                        if (!ReferenceEquals(snackbar.TemplateButtonCommand, command) || !commands.Add(command))
                        {
                            return false;
                        }
                    }

                    return true;
                },
                iter: 5,
                threads: 1)).ThrowsNothing();
}
