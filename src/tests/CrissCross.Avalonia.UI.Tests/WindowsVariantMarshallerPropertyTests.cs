// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Property tests for <see cref="WindowsVariantMarshaller"/>.</summary>
public sealed class WindowsVariantMarshallerPropertyTests
{
    /// <summary>Checks any value that is not an array comes back equal.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Values_RoundTrip() =>
        await Assert.That(static () => Gen.OneOf(
            Gen.Bool.Select(static value => (object)value),
            Gen.Int.Select(static value => (object)value),
            Gen.Double.Select(static value => (object)value),
            Gen.String.Select(static value => (object)value))
            .Sample(static value =>
            {
                var variant = WindowsVariantMarshaller.ConvertToUnmanaged(value);
                var read = WindowsVariantMarshaller.ConvertToManaged(variant);
                WindowsVariantMarshaller.Free(variant);
                return value.Equals(read);
            })).ThrowsNothing();
}
