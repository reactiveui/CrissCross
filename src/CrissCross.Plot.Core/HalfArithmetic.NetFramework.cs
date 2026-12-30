// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if NETFRAMEWORK
namespace CrissCross.Plot;

/// <summary>The .NET Framework has no half type, so it has no half operators.</summary>
[ExcludeFromCodeCoverage]
internal static class HalfArithmetic
{
    /// <summary>Gets no function, as the .NET Framework has no half type.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <returns>Always null.</returns>
    internal static Func<T, T, T>? Add<T>() => null;

    /// <summary>Gets no function, as the .NET Framework has no half type.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <returns>Always null.</returns>
    internal static Func<T, T, T>? Multiply<T>() => null;

    /// <summary>Gets no function, as the .NET Framework has no half type.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <returns>Always null.</returns>
    internal static Func<T, T, T>? Subtract<T>() => null;

    /// <summary>Gets no function, as the .NET Framework has no half type.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <returns>Always null.</returns>
    internal static Func<T, T, bool>? LessThanOrEqual<T>() => null;
}
#endif
