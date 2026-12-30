// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Appearance;
using CrissCross.Reactive.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using ApplicationTheme = CrissCross.Reactive.WinUI.UI.Appearance.ApplicationTheme;
using Grid = CrissCross.Reactive.WinUI.UI.Controls.Grid;
using IViewFor = ReactiveUI.Binding.Reactive.IViewFor;
using SymbolIcon = CrissCross.Reactive.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Appearance;
using CrissCross.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using ApplicationTheme = CrissCross.WinUI.UI.Appearance.ApplicationTheme;
using Grid = CrissCross.WinUI.UI.Controls.Grid;
using IViewFor = ReactiveUI.Binding.IViewFor;
using SymbolIcon = CrissCross.WinUI.UI.Controls.SymbolIcon;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using IViewFor = ReactiveUI.Binding.Reactive.IViewFor;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using IViewFor = ReactiveUI.Binding.IViewFor;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>SymbolGlyph</c>.</summary>
public sealed class SymbolGlyphPropertyTests
{
    /// <summary>Verifies symbol names parse to their symbol and anything else to the default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SymbolGlyph_ParsesNames()
    {
        Gen.Select(Gen.Enum<SymbolRegular>(), Gen.Enum<SymbolFilled>(), Drawn.Of).Sample(static (regular, filled) =>
            SymbolGlyph.Parse(regular.ToString()) == regular && SymbolGlyph.ParseFilled(filled.ToString()) == filled);
        await Assert.That(SymbolGlyph.Parse("not a symbol")).IsEqualTo(SymbolGlyph.DefaultIcon);
        await Assert.That(SymbolGlyph.Parse(string.Empty)).IsEqualTo(SymbolGlyph.DefaultIcon);
        await Assert.That(SymbolGlyph.ParseFilled("not a symbol")).IsEqualTo(SymbolGlyph.DefaultFilledIcon);
        await Assert.That(SymbolGlyph.ParseFilled(string.Empty)).IsEqualTo(SymbolGlyph.DefaultFilledIcon);
    }
}
