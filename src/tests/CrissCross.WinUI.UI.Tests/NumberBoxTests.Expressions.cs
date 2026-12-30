// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks typed text against the steps of a number box.</summary>
public sealed partial class NumberBoxTests
{
    /// <summary>The result of the typed calculation.</summary>
    private const double Product = 8D;

    /// <summary>The value that a box starts with.</summary>
    private const double Start = 5D;

    /// <summary>The parameter of the button that steps up.</summary>
    private const string IncrementKey = "increment";

    /// <summary>A step works from a typed calculation, which it commits first.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Step_AfterATypedExpression_CommitsItFirst()
    {
        var box = new NumberBox { Value = 1D, SmallChange = 1D };
        double? value = null;

        await TestWindow.Show(box, () =>
        {
            box.Text = "2 * 4";
            ((ICommand)box.TemplateButtonCommand).Execute(IncrementKey);
            value = box.Value;
        });

        await Assert.That(value).IsEqualTo(Product + 1D);
    }

    /// <summary>Text that is no number is replaced by the value before a step is taken.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Step_AfterInvalidText_StepsFromTheValue()
    {
        var box = new NumberBox { Value = Start, SmallChange = 1D };
        double? value = null;

        await TestWindow.Show(box, () =>
        {
            box.Text = "letters";
            ((ICommand)box.TemplateButtonCommand).Execute(IncrementKey);
            value = box.Value;
        });

        await Assert.That(value).IsEqualTo(Start + 1D);
    }

    /// <summary>Text set before the box has a template becomes its value when the template is applied.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Template_CommitsTheTextSetBeforeIt()
    {
        var box = new NumberBox { Text = "2 * 4" };
        double? value = null;

        await TestWindow.Show(box, () => value = box.Value);

        await Assert.That(value).IsEqualTo(Product);
    }

    /// <summary>A step keeps the digits that the box does not show.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Step_KeepsThePrecisionBeyondTheShownDecimals()
    {
        const double Fine = 1.234D;
        var box = new NumberBox { Value = Fine, MaxDecimalPlaces = 1, SmallChange = 1D };

        ((ICommand)box.TemplateButtonCommand).Execute(IncrementKey);

        await Assert.That(box.Value).IsEqualTo(Fine + 1D);
    }
}
