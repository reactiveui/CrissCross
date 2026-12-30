// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;

#if REACTIVE_SHIM
using CsCheck;
using Photo = System.Windows.Controls.Image;
using Ui = CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CsCheck;
using Photo = System.Windows.Controls.Image;
using Ui = CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>DataPager</c>.</summary>
public sealed class DataPagerPropertyTests
{
    /// <summary>The largest number of values in one sample.</summary>
    internal const int Most = 6;

    /// <summary>Verifies the property changed hooks pass changes on without altering them.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PropertyChangedHooks_KeepTheValue()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Int[1, Most].Sample(
                static size =>
                {
                    var filter = new ProbeFilter { Width = size };
                    var pager = new ProbePager { Width = size };
                    var properties = new ProbeProperties { Width = size };
                    filter.Change(FrameworkElement.WidthProperty);
                    pager.Change(FrameworkElement.WidthProperty);
                    properties.Change(FrameworkElement.WidthProperty);
                    return DoubleComparison.AreClose(filter.Width, size) && DoubleComparison.AreClose(pager.Width, size)
                        && DoubleComparison.AreClose(properties.Width, size);
                },
                iter: 10,
                threads: 1);
            return true;
        }
    }

    /// <summary>A filter panel.</summary>
    [DebuggerDisplay("ProbeFilter")]
    private sealed class ProbeFilter : Ui.DataFilterPanel
    {
        /// <summary>Reports a property change.</summary>
        /// <param name="property">The property.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Change(DependencyProperty property) =>
            OnPropertyChanged(new(property, GetValue(property), GetValue(property)));
    }

    /// <summary>A pager.</summary>
    [DebuggerDisplay("ProbePager")]
    private sealed class ProbePager : Ui.DataPager
    {
        /// <summary>Reports a property change.</summary>
        /// <param name="property">The property.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Change(DependencyProperty property) =>
            OnPropertyChanged(new(property, GetValue(property), GetValue(property)));
    }

    /// <summary>A property grid.</summary>
    [DebuggerDisplay("ProbeProperties")]
    private sealed class ProbeProperties : Ui.PropertyGridLite
    {
        /// <summary>Reports a property change.</summary>
        /// <param name="property">The property.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Change(DependencyProperty property) =>
            OnPropertyChanged(new(property, GetValue(property), GetValue(property)));
    }
}
