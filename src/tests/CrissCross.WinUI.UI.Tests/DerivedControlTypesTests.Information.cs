// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using DerivedControlTypes = CrissCross.Reactive.WinUI.UI.DerivedControlTypes;
using DerivedControlXamlType = CrissCross.Reactive.WinUI.UI.DerivedControlXamlType;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using DerivedControlTypes = CrissCross.WinUI.UI.DerivedControlTypes;
using DerivedControlXamlType = CrissCross.WinUI.UI.DerivedControlXamlType;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what the derived control types answer without an application.</summary>
public sealed partial class DerivedControlTypesTests
{
    /// <summary>An application without XAML type information, or none, answers nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FindInProvider_WithoutAProvider_GivesNothing()
    {
        await Assert.That(DerivedControlTypes.FindInProvider(null, typeof(string))).IsNull();
        await Assert.That(DerivedControlTypes.FindInProvider(new(), typeof(string))).IsNull();
    }

    /// <summary>A member is unknown when the base type is unknown.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetMember_WithoutBaseInformation_GivesNothing()
    {
        var information = new DerivedControlXamlType(typeof(string), typeof(object), static _ => null);

        await Assert.That(information.GetMember("Length")).IsNull();
        await Assert.That(information.FullName).IsEqualTo(typeof(string).FullName);
    }

    /// <summary>A member is asked of the base type when it is known.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetMember_WithBaseInformation_AsksTheBase()
    {
        var parent = new DerivedControlXamlType(typeof(object), typeof(object), static _ => null);
        var information = new DerivedControlXamlType(typeof(string), typeof(object), _ => parent);

        await Assert.That(information.BaseType).IsSameReferenceAs(parent);
        await Assert.That(information.GetMember("Length")).IsNull();
    }
}
