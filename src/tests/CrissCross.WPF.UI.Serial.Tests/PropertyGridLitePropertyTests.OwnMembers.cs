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
namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;
#else
namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Change handling of <c>PropertyGridLite</c>.</summary>
public sealed partial class PropertyGridLitePropertyTests
{
    /// <summary>Only a change of the inspector state asks the commands to check again.</summary>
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
                    ProbedGrid grid = new();
                    var raised = 0;
                    grid.CommitCommand.CanExecuteChanged += (_, _) => raised++;
                    grid.Change(state ? PropertyGridLite.InspectorStateProperty : FrameworkElement.WidthProperty);
                    return raised > 0 == state;
                },
                threads: 1,
                iter: 10);
            return true;
        }
    }

    /// <summary>A grid whose change handler the test can call.</summary>
    private sealed class ProbedGrid : PropertyGridLite
    {
        /// <summary>Reports a change of a property.</summary>
        /// <param name="property">The property.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Change(DependencyProperty property) => OnPropertyChanged(new(property, GetValue(property), GetValue(property)));
    }
}
