// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Interop;
using CrissCross.Reactive.WPF.UI.TaskBar;
using CrissCross.Reactive.WPF.UI.UIExtensions;
using ContextStyles = CrissCross.Reactive.WPF.UI.Styles.Controls.ContextMenu;
using MenuStyles = CrissCross.Reactive.WPF.UI.Styles.Controls.Menu;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Interop;
using CrissCross.WPF.UI.TaskBar;
using CrissCross.WPF.UI.UIExtensions;
using ContextStyles = CrissCross.WPF.UI.Styles.Controls.ContextMenu;
using MenuStyles = CrissCross.WPF.UI.Styles.Controls.Menu;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>PreviewColorSlider</c>.</summary>
public sealed partial class PreviewColorSliderPropertyTests
{
    /// <summary>Verifies a new color state redraws a preview slider.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PreviewColorSlider_RedrawsOnANewState()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Int[0, 5].Sample(
                static times =>
                {
                    var slider = new ProbePreview();
                    var start = slider.Draws;
                    for (var i = 0; i < times; i++)
                    {
                        ProbePreview.Changed(slider);
                    }

                    return slider.Draws == start + times
                        && ProbePreview.CurrentColorStateProperty.OwnerType == typeof(PreviewColorSlider)
                        && ProbePreview.SmallChangeBindableProperty.PropertyType == typeof(double);
                },
                iter: 10,
                threads: 1);
            return true;
        }
    }

    /// <summary>A preview slider that counts its redraws.</summary>
    [DebuggerDisplay("ProbePreview: {Value}")]
    private sealed class ProbePreview : PreviewColorSlider
    {
        /// <summary>Gets the number of redraws.</summary>
        internal int Draws { get; private set; }

        /// <summary>Reports a new color state.</summary>
        /// <param name="slider">The slider.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal static void Changed(ProbePreview slider) => ColorStateChangedCallback(slider, default);

        /// <inheritdoc/>
        protected override void GenerateBackground() => Draws++;
    }
}
