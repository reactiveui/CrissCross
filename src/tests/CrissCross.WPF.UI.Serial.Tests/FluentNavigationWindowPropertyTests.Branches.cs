// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Interop;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Takes both sides of the choices in <c>FluentNavigationWindow</c>.</summary>
public sealed partial class FluentNavigationWindowPropertyTests
{
    /// <summary>A window without a template, or with one that has no frame, carries on, and its handle can be made.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Template_WithoutAFrame_IsAccepted()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            FluentNavigationWindow<BranchModel> window = new() { Template = null };
            try
            {
                window.OnApplyTemplate();
                window.Template = new(typeof(FluentNavigationWindow<BranchModel>)) { VisualTree = new(typeof(System.Windows.Controls.Border)) };
                _ = window.ApplyTemplate();
                window.OnApplyTemplate();
                return new WindowInteropHelper(window).EnsureHandle() != IntPtr.Zero;
            }
            finally
            {
                window.Close();
            }
        }
    }

    /// <summary>A view model for the window.</summary>
    private sealed class BranchModel : RxObject;
}
