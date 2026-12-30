// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml.Markup;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Markup;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Markup;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the type information of subclasses of the library controls.</summary>
public sealed partial class DerivedControlMetadataProviderTests
{
    /// <summary>Verifies that a subclass of a themed control shows the template and style values of the control.</summary>
    /// <param name="item">The control and the subclass.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(nameof(Subclasses))]
    public async Task GetXamlType_CodeOnlySubclass_ShowsTheLookOfTheControl(SubclassCase item)
    {
        var expected = await ShownLook.Of(item.Direct());
        var actual = await ShownLook.Of(item.Derived());

        await Assert.That(actual).IsEqualTo(expected);
    }

    /// <summary>Verifies that a subclass is described as derived from the control, by type and by name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetXamlType_RecordedSubclass_DerivesFromTheControl()
    {
        var provider = new DerivedControlMetadataProvider();
        var derived = new DerivedButton();

        var byType = provider.GetXamlType(derived.GetType());
        var byName = provider.GetXamlType(derived.GetType().FullName!);

        await Assert.That(byType).IsNotNull();
        await Assert.That(byName).IsSameReferenceAs(byType);
        await Assert.That(byType!.BaseType!.UnderlyingType).IsEqualTo(typeof(Button));
    }

    /// <summary>Verifies that the provider answers for no type but the recorded subclasses.</summary>
    /// <param name="type">A type that is no subclass of a library control.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(typeof(string))]
    [Arguments(typeof(Button))]
    [Arguments(typeof(Microsoft.UI.Xaml.Controls.Button))]
    public async Task GetXamlType_OtherType_ReturnsNull(Type type)
    {
        var provider = new DerivedControlMetadataProvider();

        await Assert.That(provider.GetXamlType(type)).IsNull();
        await Assert.That(provider.GetXamlType(type.FullName!)).IsNull();
    }

    /// <summary>Verifies that both lookups reject null.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetXamlType_Null_Throws()
    {
        var provider = new DerivedControlMetadataProvider();

        await Assert.That(() => provider.GetXamlType((Type)null!)).Throws<ArgumentNullException>();
        await Assert.That(() => provider.GetXamlType((string)null!)).Throws<ArgumentNullException>();
    }

    /// <summary>Verifies that the provider defines no XAML namespace.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetXmlnsDefinitions_ReturnsNone() =>
        await Assert.That(new DerivedControlMetadataProvider().GetXmlnsDefinitions()).IsEmpty();
}
