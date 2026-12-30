// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections;
using Avalonia;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.BBCode;
using CrissCross.Reactive.Avalonia.UI.Storage;
using BarControl = CrissCross.Reactive.Avalonia.UI.Controls.AppBar;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.BBCode;
using CrissCross.Avalonia.UI.Storage;
using BarControl = CrissCross.Avalonia.UI.Controls.AppBar;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the absent part tests share.</summary>
internal static class AbsentPartPropertyFixtures
{
    /// <summary>The number of values each property is given.</summary>
    internal const int Samples = 20;

    /// <summary>Opens an application bar, presses the left button on an element, and reads whether the bar stayed open.</summary>
    /// <param name="bar">The bar.</param>
    /// <param name="element">The element pressed.</param>
    /// <returns><see langword="true"/> when the bar is still open.</returns>
    internal static bool StaysOpenWhenPressed(BarControl bar, global::Avalonia.Controls.Control element)
    {
        bar.IsOpen = true;
        using var pointer = new Pointer(Pointer.GetNextFreeId(), PointerType.Mouse, true);
        var properties = new PointerPointProperties(RawInputModifiers.LeftMouseButton, PointerUpdateKind.LeftButtonPressed);
        element.RaiseEvent(new PointerPressedEventArgs(element, pointer, element, default, 0, properties, KeyModifiers.None));
        return bar.IsOpen;
    }

    /// <summary>A message box which counts the buttons it acts on.</summary>
    internal sealed class ClickedBox : MessageBox
    {
        /// <summary>Gets the clicks acted on.</summary>
        internal int Clicks { get; private set; }

        /// <inheritdoc/>
        protected override void OnButtonClick(MessageBoxButton button) => Clicks++;
    }
}
