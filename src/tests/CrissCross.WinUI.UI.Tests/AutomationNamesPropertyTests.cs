// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks properties of the names that a screen reader says.</summary>
public sealed class AutomationNamesPropertyTests
{
    /// <summary>The result is the first name that is not empty, in the order of the control, its owner and the header.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task OfHeaderedControl_IsTheFirstNameThatIsNotEmpty()
    {
        var owner = new Grid();
        var name = Gen.OneOf(Gen.Const(string.Empty), Gen.Const("first"), Gen.Const("second"));
        await Assert.That(() => Gen.Select(name, name, name, Drawn.Of).Sample(
                (own, assigned, header) =>
                {
                    AutomationProperties.SetName(owner, assigned);
                    var expected = own.Length > 0 ? own : assigned;
                    expected = expected.Length > 0 ? expected : header;
                    return AutomationNames.OfHeaderedControl(own, owner, header) == expected;
                },
                iter: 50,
                threads: 1)).ThrowsNothing();
    }
}
