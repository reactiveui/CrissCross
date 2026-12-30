// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows;
using CsCheck;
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

/// <summary>Change handling of <c>DataFilterPanel</c>.</summary>
public sealed partial class DataFilterPanelPropertyTests
{
    /// <summary>Only a change of the filter state asks the commands to check again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnPropertyChanged_RaisesTheCommandsForTheStateOnly()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Bool.Sample(
                static state =>
                {
                    ProbedPanel panel = new();
                    var raised = 0;
                    panel.ApplyCommand.CanExecuteChanged += (_, _) => raised++;
                    panel.Change(state ? DataFilterPanel.FilterStateProperty : FrameworkElement.WidthProperty);
                    return raised > 0 == state;
                },
                threads: 1,
                iter: 10);
            return true;
        }
    }

    /// <summary>A panel whose change handler the test can call.</summary>
    private sealed class ProbedPanel : DataFilterPanel
    {
        /// <summary>Reports a change of a property.</summary>
        /// <param name="property">The property.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Change(DependencyProperty property) => OnPropertyChanged(new(property, GetValue(property), GetValue(property)));
    }
}
