// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Markup;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Markup;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the provider of type information for subclasses.</summary>
public sealed class DerivedControlMetadataProviderPropertyTests
{
    /// <summary>Verifies that no name that was never recorded gets type information.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetXamlType_UnrecordedName_ReturnsNull()
    {
        var provider = new DerivedControlMetadataProvider();
        var passed = 0;
        Gen.String.Sample(
            name =>
            {
                passed++;
                return provider.GetXamlType($"Unrecorded.{name}") is null;
            },
            threads: 1);

        await Assert.That(passed).IsGreaterThan(0);
    }

    /// <summary>Verifies that the lookup by name and the lookup by type agree for any number of providers.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetXamlType_AnyProvider_AgreesByTypeAndName()
    {
        var type = new ProbeButton().GetType();
        var passed = 0;
        Gen.Int[1, 8].Sample(
            count =>
            {
                passed++;
                var provider = new DerivedControlMetadataProvider();
                var expected = provider.GetXamlType(type);
                for (var index = 0; index < count; index++)
                {
                    if (!ReferenceEquals(provider.GetXamlType(type.FullName!), expected))
                    {
                        return false;
                    }
                }

                return expected is not null && provider.GetXmlnsDefinitions().Length == 0;
            },
            threads: 1);

        await Assert.That(passed).IsGreaterThan(0);
    }

    /// <summary>A subclass for this property.</summary>
    private sealed class ProbeButton : Button;
}
