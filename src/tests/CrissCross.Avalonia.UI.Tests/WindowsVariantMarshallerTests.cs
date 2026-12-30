// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="WindowsVariantMarshaller"/>.</summary>
public sealed class WindowsVariantMarshallerTests
{
    /// <summary>Checks no value crosses as an empty variant and back as none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Nothing_CrossesAsEmpty()
    {
        var variant = WindowsVariantMarshaller.ConvertToUnmanaged(null);
        var read = WindowsVariantMarshaller.ConvertToManaged(variant);
        WindowsVariantMarshaller.Free(variant);

        await Assert.That(variant.Type).IsEqualTo(WindowsVariant.Empty);
        await Assert.That(read).IsNull();
    }
}
