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

/// <summary>Property tests for <see cref="WindowsSafeArrayMarshaller{T}"/>.</summary>
public sealed class WindowsSafeArrayMarshallerPropertyTests
{
    /// <summary>The longest array of a sample.</summary>
    private const int LongestArray = 4096;

    /// <summary>Checks numbers come back through the marshaller, and freeing them leaves nothing behind.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Numbers_RoundTrip()
    {
        using var arrays = new FakeSafeArrays();

        await Assert.That(() => Gen.Int.Array[0, LongestArray].Sample(
            numbers =>
            {
                var array = WindowsSafeArrayMarshaller<int>.ConvertToUnmanaged(numbers);
                var read = WindowsSafeArrayMarshaller<int>.ConvertToManaged(array);
                WindowsSafeArrayMarshaller<int>.Free(array);
                return read.AsSpan().SequenceEqual(numbers) && arrays.Live == 0 && arrays.Locks == 0;
            },
            threads: 1)).ThrowsNothing();
    }
}
