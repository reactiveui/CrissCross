// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Samples properties that touch WinUI objects.</summary>
internal static class UiProperty
{
    /// <summary>Checks a property for generated values on the calling thread, which is the application thread.</summary>
    /// <typeparam name="TValue">The value type.</typeparam>
    /// <param name="values">Generates the values.</param>
    /// <param name="holds">Whether the property holds for a value.</param>
    /// <param name="iterations">How many values to draw.</param>
    /// <returns>True once every value holds; a value that does not makes the sampling throw.</returns>
    /// <remarks>An assertion on a delegate runs the delegate on the thread pool, which cannot touch WinUI objects,
    /// so the sampling happens before the assertion.</remarks>
    internal static Task<bool> Holds<TValue>(Gen<TValue> values, Func<TValue, bool> holds, int iterations)
    {
        values.Sample(holds, iter: iterations, threads: 1);
        return Task.FromResult(true);
    }
}
