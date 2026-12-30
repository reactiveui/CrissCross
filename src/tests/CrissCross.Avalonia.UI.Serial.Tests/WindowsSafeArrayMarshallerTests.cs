// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="WindowsSafeArrayMarshaller{T}"/>.</summary>
public sealed class WindowsSafeArrayMarshallerTests
{
    /// <summary>Checks no array is the zero pointer, and an array is freed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MissingArrays_AreTheZeroPointer()
    {
        using var arrays = new FakeSafeArrays();

        await Assert.That(WindowsSafeArrayMarshaller<int>.ConvertToUnmanaged(null)).IsEqualTo(0);
        await Assert.That(WindowsSafeArrayMarshaller<double>.ConvertToManaged(0)).IsEmpty();
        WindowsSafeArrayMarshaller<int>.Free(0);
        var array = WindowsSafeArrayMarshaller<double>.ConvertToUnmanaged([1]);
        WindowsSafeArrayMarshaller<double>.Free(array);
        await Assert.That(arrays.Live).IsEqualTo(0);
    }
}
