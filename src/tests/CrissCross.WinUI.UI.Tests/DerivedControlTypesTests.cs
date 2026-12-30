// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Markup;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the record of the subclasses of the library controls.</summary>
public sealed partial class DerivedControlTypesTests
{
    /// <summary>Verifies that a type and each type up to the library type is recorded, and the library type is not.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Add_Subclass_RecordsEachTypeBelowTheLibraryType()
    {
        var types = new DerivedControlTypes(static _ => null);

        types.Add(new Leaf().GetType(), typeof(Button));

        await Assert.That(types.Find(typeof(Leaf))!.UnderlyingType).IsEqualTo(typeof(Leaf));
        await Assert.That(types.Find(typeof(Middle))!.UnderlyingType).IsEqualTo(typeof(Middle));
        await Assert.That(types.Find(typeof(Button))).IsNull();
        await Assert.That(types.Find(typeof(Leaf).FullName!)).IsSameReferenceAs(types.Find(typeof(Leaf)));
    }

    /// <summary>Verifies that adding a type again keeps the information that WinUI may already hold.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Add_Again_KeepsTheSameInformation()
    {
        var types = new DerivedControlTypes(static _ => null);
        types.Add(typeof(Leaf), typeof(Button));
        var first = types.Find(typeof(Leaf));

        types.Add(typeof(Leaf), typeof(Button));

        await Assert.That(types.Find(typeof(Leaf))).IsSameReferenceAs(first);
    }

    /// <summary>Verifies that the base type is looked up when WinUI asks for it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Find_BaseType_AsksForTheNextType()
    {
        List<Type> asked = [];
        var types = new DerivedControlTypes(type =>
        {
            asked.Add(type);
            return null;
        });
        types.Add(typeof(Leaf), typeof(Button));

        await Assert.That(asked).IsEmpty();
        await Assert.That(types.Find(typeof(Leaf))!.BaseType).IsNull();
        await Assert.That(asked).IsEquivalentTo((Type[])[typeof(Middle)]);
    }

    /// <summary>Verifies that the style key is the library type, and that only a subclass is recorded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StyleKey_LibraryControlAndSubclass_ReturnsTheLibraryType()
    {
        var direct = new Button();
        var derived = new DerivedButton();

        await Assert.That(DerivedControlTypes.StyleKey(direct, typeof(Button))).IsEqualTo(typeof(Button));
        await Assert.That(DerivedControlTypes.StyleKey(derived, typeof(Button))).IsEqualTo(typeof(Button));
        await Assert.That(DerivedControlTypes.Shared.Find(typeof(Button))).IsNull();
        await Assert.That(DerivedControlTypes.Shared.Find(typeof(DerivedButton))).IsNotNull();
    }

    /// <summary>Verifies that a subclass is described before any instance of it exists.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Describe_SubclassWithNoInstance_RecordsIt()
    {
        var types = new DerivedControlTypes(static _ => null);

        var described = types.Describe(typeof(Leaf));

        await Assert.That(described!.UnderlyingType).IsEqualTo(typeof(Leaf));
        await Assert.That(types.Find(typeof(Leaf))).IsSameReferenceAs(described);
        await Assert.That(types.Describe(typeof(Leaf))).IsSameReferenceAs(described);
    }

    /// <summary>Verifies that a type with no library control below it is not described.</summary>
    /// <param name="type">A library control, a WinUI control or a type that is no control.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(typeof(Button))]
    [Arguments(typeof(Microsoft.UI.Xaml.Controls.Button))]
    [Arguments(typeof(string))]
    public async Task Describe_OtherType_ReturnsNull(Type type) =>
        await Assert.That(new DerivedControlTypes(static _ => null).Describe(type)).IsNull();

    /// <summary>A subclass with a subclass.</summary>
    private class Middle : Button;

    /// <summary>A subclass of a subclass.</summary>
    private sealed class Leaf : Middle;

    /// <summary>A subclass of a control.</summary>
    private sealed class DerivedButton : Button;
}
