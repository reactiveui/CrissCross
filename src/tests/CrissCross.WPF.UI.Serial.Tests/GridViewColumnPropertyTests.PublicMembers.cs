// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using GridViewColumn =
#if REACTIVELIST_REACTIVE
    CrissCross.Reactive.WPF.UI.Controls.GridViewColumn;
#else
    CrissCross.WPF.UI.Controls.GridViewColumn;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;
#else
namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Protected member properties of <c>GridViewColumn</c>.</summary>
public sealed class GridViewColumnPropertyTests
{
    /// <summary>Each width limit reports its changes to the matching hook.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WidthLimits_ReachTheirHooks()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[1, 500], Gen.Int[501, 1000], Drawn.Of).Sample(
                static (narrowest, widest) =>
                {
                    Probed column = new() { MaxWidth = widest, MinWidth = narrowest };
                    return column.Heard.SequenceEqual([widest, narrowest]);
                },
                threads: 1,
                iter: 30);
            return true;
        }
    }

    /// <summary>A column that records what its hooks hear.</summary>
    private sealed class Probed : GridViewColumn
    {
        /// <summary>Gets the values the hooks heard, in order.</summary>
        internal List<double> Heard { get; } = [];

        /// <inheritdoc />
        protected override void OnMinWidthChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnMinWidthChanged(e);
            Heard.Add((double)e.NewValue);
        }

        /// <inheritdoc />
        protected override void OnMaxWidthChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnMaxWidthChanged(e);
            Heard.Add((double)e.NewValue);
        }
    }
}
