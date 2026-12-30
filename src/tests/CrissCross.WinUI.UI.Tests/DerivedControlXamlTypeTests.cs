// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the description of a subclass that WinUI reads.</summary>
public sealed class DerivedControlXamlTypeTests
{
    /// <summary>Verifies the facts that describe the subclass.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Properties_DescribeAPlainType()
    {
        var information = new DerivedControlXamlType(typeof(Uri), typeof(object), static _ => null);

        await Assert.That(information.FullName).IsEqualTo(typeof(Uri).FullName);
        await Assert.That(information.UnderlyingType).IsEqualTo(typeof(Uri));
        await Assert.That(information.BaseType).IsNull();
        await Assert.That(information.BoxedType).IsNull();
        await Assert.That(information.ContentProperty).IsNull();
        await Assert.That(information.GetMember("Content")).IsNull();
        await Assert.That(information.ItemType).IsNull();
        await Assert.That(information.KeyType).IsNull();
        await Assert.That(information.IsArray).IsFalse();
        await Assert.That(information.IsBindable).IsFalse();
        await Assert.That(information.IsCollection).IsFalse();
        await Assert.That(information.IsConstructible).IsFalse();
        await Assert.That(information.IsDictionary).IsFalse();
        await Assert.That(information.IsMarkupExtension).IsFalse();
        await Assert.That(information.RunInitializer).ThrowsNothing();
    }

    /// <summary>Verifies that markup cannot make or fill the type from this description.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MarkupOperations_Throw()
    {
        var information = new DerivedControlXamlType(typeof(Uri), typeof(object), static _ => null);

        await Assert.That(information.ActivateInstance).Throws<NotSupportedException>();
        await Assert.That(() => information.AddToMap(new(), new(), new())).Throws<NotSupportedException>();
        await Assert.That(() => information.AddToVector(new(), new())).Throws<NotSupportedException>();
        await Assert.That(() => information.CreateFromString("x")).Throws<NotSupportedException>();
    }
}
