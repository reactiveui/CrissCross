// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Concurrent;
using System.Runtime.CompilerServices;

namespace CrissCross.SourceGenerators.Tests;

/// <summary>Lets code compiled during a test give the test a typed view of itself.</summary>
public static class GeneratedSubjects
{
    /// <summary>The subjects the loaded assemblies have handed over, by assembly name.</summary>
    private static readonly ConcurrentDictionary<string, object> _subjects = new(StringComparer.Ordinal);

    /// <summary>Hands over the subject of a compiled assembly. Its module initializer calls this.</summary>
    /// <param name="assemblyName">The name of the compiled assembly.</param>
    /// <param name="subject">The subject.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Add(string assemblyName, object subject) => _subjects[assemblyName] = subject;

    /// <summary>Takes the subject a compiled assembly handed over.</summary>
    /// <typeparam name="T">The interface the subject implements.</typeparam>
    /// <param name="assemblyName">The name of the compiled assembly.</param>
    /// <returns>The subject.</returns>
    /// <exception cref="InvalidOperationException">The assembly handed nothing over.</exception>
    internal static T Take<T>(string assemblyName) => _subjects.TryRemove(assemblyName, out var subject)
        ? (T)subject
        : throw new InvalidOperationException($"{assemblyName} handed over no subject.");
}
