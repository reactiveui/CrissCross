// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Interop;
using NumberBox = CrissCross.Reactive.WinUI.UI.Controls.NumberBox;
using NumberBoxValidationMode = CrissCross.Reactive.WinUI.UI.Controls.NumberBoxValidationMode;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Interop;
using NumberBox = CrissCross.WinUI.UI.Controls.NumberBox;
using NumberBoxValidationMode = CrissCross.WinUI.UI.Controls.NumberBoxValidationMode;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks stepping and validation of <c>NumberBox</c>.</summary>
public sealed partial class NumberBoxPropertyTests
{
    /// <summary>The large step.</summary>
    internal const int Large = 20;

    /// <summary>Verifies a handler that throws once does not stop later values being kept in range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ValueChanged_HandlerThatThrows_DoesNotStopTheRangeCheck()
    {
        var box = new NumberBox { Maximum = Large };
        var fail = true;
        box.ValueChanged += (_, _) =>
        {
            if (fail)
            {
                throw new InvalidOperationException("The handler failed.");
            }
        };
        var threw = false;
        try
        {
            box.Value = 1;
        }
        catch (System.Reflection.TargetInvocationException exception) when (exception.InnerException is InvalidOperationException)
        {
            // WPF invokes a handler of a custom delegate type by reflection, which wraps what it throws.
            threw = true;
        }
        catch (InvalidOperationException)
        {
            // WinUI raises the event itself, so what a handler throws arrives as it is.
            threw = true;
        }

        fail = false;
        box.Value = Large + Large;
        await Assert.That(threw && box.Value is { } value && DoubleComparison.AreClose(value, Large)).IsTrue();
    }
}
