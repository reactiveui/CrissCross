// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the style that a subclass takes from a library control with an implicit style only.</summary>
public sealed class DerivedControlStylesTests
{
    /// <summary>Verifies that only a type that derives from the library type is a subclass.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsSubclass_TellsASubclassFromTheControl()
    {
        await Assert.That(DerivedControlStyles.IsSubclass(typeof(ToolBar), typeof(ToolBar))).IsFalse();
        await Assert.That(DerivedControlStyles.IsSubclass(typeof(DerivedToolBar), typeof(ToolBar))).IsTrue();
        await Assert.That(DerivedControlTypes.Shared.Find(typeof(DerivedToolBar))).IsNotNull();
    }

    /// <summary>Verifies that an element without a style takes the style of the library control.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Apply_ElementWithoutStyle_SetsTheLibraryStyle()
    {
        var derived = new DerivedToolBar();

        DerivedControlStyles.Apply(derived, typeof(ToolBar));

        await Assert.That(derived.Style).IsSameReferenceAs((Style)Application.Current.Resources[typeof(ToolBar)]);
    }

    /// <summary>Verifies that a style of the user is kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Apply_ElementWithStyle_KeepsIt()
    {
        var own = new Style(typeof(Microsoft.UI.Xaml.Controls.CommandBar));
        var derived = new DerivedToolBar { Style = own };

        DerivedControlStyles.Apply(derived, typeof(ToolBar));

        await Assert.That(derived.Style).IsSameReferenceAs(own);
    }

    /// <summary>Verifies that a shown subclass keeps an implicit style that the user wrote for it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Loading_ImplicitStyleOfTheSubclass_IsKept()
    {
        const double Height = 123D;

        // The style names the type before its first instance, as a style built at start up does.
        var own = new Style(typeof(StyledToolBar));
        own.Setters.Add(new Setter(FrameworkElement.MinHeightProperty, Height));
        var derived = new StyledToolBar();
        derived.Resources[typeof(StyledToolBar)] = own;
        var shown = 0D;

        await TestWindow.Show(derived, () => shown = derived.MinHeight);

        await Assert.That(shown).IsEqualTo(Height);
    }

    /// <summary>A subclass that no markup names.</summary>
    private sealed class DerivedToolBar : ToolBar;

    /// <summary>A subclass that only one test creates, after it names the type in a style.</summary>
    private sealed class StyledToolBar : ToolBar;
}
