// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using CsCheck;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Markup;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Markup;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>Design</c>.</summary>
public sealed partial class DesignPropertyTests
{
    /// <summary>Verifies an attached brush reaches the element only while designing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Mirror_CopiesTheBrushOnlyWhileDesigning()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Bool.Sample(
                static designing =>
                {
                    var border = new System.Windows.Controls.Border();
                    Design.Mirror(border, "Background", Brushes.Red, designing);
                    Design.Mirror(null, "Background", Brushes.Red, designing);
                    return ReferenceEquals(border.Background, Brushes.Red) == designing;
                },
                threads: 1);
            return true;
        }
    }
}
