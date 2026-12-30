// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if CRISSCROSS_WINUI && REACTIVE_SHIM

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM

namespace CrissCross.Reactive.WPF.UI.Tests;
#else

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Makes values that a state record can hold. A state only stores them, so none has to work.</summary>
internal static class StateValues
{
    /// <summary>Holds every object made without a constructor until the process ends.</summary>
    private static readonly System.Collections.Concurrent.ConcurrentBag<object> Kept = [];

    /// <summary>Makes two different objects without running their constructors, which may need a window.</summary>
    /// <typeparam name="T">A class that is neither abstract nor an array.</typeparam>
    /// <returns>The two objects.</returns>
    internal static T[] Instances<T>()
        where T : class => [Instance<T>(), Instance<T>()];

    /// <summary>Lists every declared value of an enumeration.</summary>
    /// <typeparam name="T">The enumeration.</typeparam>
    /// <returns>The values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static T[] Each<T>()
        where T : struct, Enum => Enum.GetValues<T>();

    /// <summary>Adds null to the choices of a nullable reference.</summary>
    /// <typeparam name="T">The referenced type.</typeparam>
    /// <param name="values">The other choices.</param>
    /// <returns>Null followed by the choices.</returns>
    internal static T?[] OrNull<T>(T[] values)
        where T : class => [null, .. values];

    /// <summary>Adds null to the choices of a nullable value.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="values">The other choices.</param>
    /// <returns>Null followed by the choices.</returns>
    internal static T?[] OrNone<T>(T[] values)
        where T : struct => [null, .. Array.ConvertAll(values, static value => (T?)value)];

    /// <summary>Makes an object without running a constructor, and keeps it alive so no finalizer sees it.</summary>
    /// <typeparam name="T">The class.</typeparam>
    /// <returns>The object.</returns>
    private static T Instance<T>()
        where T : class
    {
        var instance = (T)RuntimeHelpers.GetUninitializedObject(typeof(T));
        Kept.Add(instance);
        return instance;
    }
}
