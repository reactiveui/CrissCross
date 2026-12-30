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

/// <summary>Checks <c>ListView</c>.</summary>
public sealed partial class ListViewPropertyTests
{
    /// <summary>The largest number of values in one sample.</summary>
    internal const int Most = 6;

    /// <summary>Verifies a disposed list releases once however often it is disposed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ListView_Disposes()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Int[1, Most].Sample(
                static times =>
                {
                    var list = new ProbeList();
                    list.ViewChanged();
                    for (var i = 0; i < times; i++)
                    {
                        list.Dispose();
                        list.Release(false);
                    }

                    return list.Releases == times + times;
                },
                iter: 10,
                threads: 1);
            return true;
        }
    }

    /// <summary>A list counting releases.</summary>
    [DebuggerDisplay("ProbeList")]
    private sealed class ProbeList : Ui.ListView
    {
        /// <summary>Gets the number of releases.</summary>
        internal int Releases { get; private set; }

        /// <summary>Releases the list.</summary>
        /// <param name="disposing">True to release managed resources.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Release(bool disposing) => Dispose(disposing);

        /// <summary>Reports a view state change.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void ViewChanged() => OnViewStateChanged(default);

        /// <inheritdoc/>
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            Releases++;
        }
    }
}
