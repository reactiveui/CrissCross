// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Controls;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Applies the template of a control that no window shows.</summary>
/// <remarks>Each control has its own test, so that a run that ends the process can be narrowed to one of them.</remarks>
internal static class TemplateOutsideWindow
{
    /// <summary>Makes a control, applies its template and lets the work that it queued run.</summary>
    /// <param name="create">Makes the control.</param>
    /// <returns>The completion of the test.</returns>
    internal static async Task Apply(Func<Control> create)
    {
        var made = create();
        _ = made.ApplyTemplate();

        // Work that the control queued runs before the test goes on, and an error from it fails the run.
        await Task.Yield();

        await Assert.That(made.GetType()).IsNotNull();
    }
}
