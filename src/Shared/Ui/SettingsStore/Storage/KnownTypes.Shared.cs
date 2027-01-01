// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Concurrent;

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
using Windows.Foundation;
using Windows.UI;

namespace CrissCross.Reactive.WinUI.UI.Storage;
#elif CRISSCROSS_WINUI
using Windows.Foundation;
using Windows.UI;

namespace CrissCross.WinUI.UI.Storage;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Storage;
#else
namespace CrissCross.WPF.UI.Storage;
#endif

/// <content>The members that the WPF and WinUI libraries share.</content>
internal sealed partial class KnownTypes
{
    /// <summary>The parts of a type name that change between builds.</summary>
    private static readonly string[] RemovedParts = [", Version=", ", Culture=", ", PublicKeyToken="];

    /// <summary>The characters that end one of those parts.</summary>
    private static readonly char[] PartEnds = [',', ']'];

    /// <summary>The allowed types by their name without versions.</summary>
    private readonly ConcurrentDictionary<string, Type> _types = new(StringComparer.Ordinal);

    /// <summary>The shortened name of each type, so that a save does not shorten the same name again.</summary>
    private readonly ConcurrentDictionary<Type, string> _names = new();

    /// <summary>Allows a type, and the value type inside it when it is nullable.</summary>
    /// <param name="type">The type.</param>
    internal void Add(Type type)
    {
        var stored = Nullable.GetUnderlyingType(type) ?? type;
        if (!_names.TryGetValue(stored, out var name))
        {
            if (stored.AssemblyQualifiedName is not { } qualified)
            {
                return;
            }

            name = _names.GetOrAdd(stored, Normalize(qualified));
        }

        _types[name] = stored;
    }

    /// <summary>Finds the allowed type a saved name stands for.</summary>
    /// <param name="assemblyQualifiedName">The name read from the file.</param>
    /// <returns>The type, or null when the name is not allowed.</returns>
    internal Type? Find(string assemblyQualifiedName) =>
        _types.TryGetValue(Normalize(assemblyQualifiedName), out var type) ? type : null;

    /// <summary>
    /// Removes what changes between builds and runtimes from a type name: versions, cultures, key tokens and the name of
    /// the core library.
    /// </summary>
    /// <param name="name">The assembly qualified name.</param>
    /// <returns>The shortened name.</returns>
    private static string Normalize(string name)
    {
        var result = name.Replace(", System.Private.CoreLib", string.Empty).Replace(", mscorlib", string.Empty);
        foreach (var part in RemovedParts)
        {
            int start;
            while ((start = result.IndexOf(part, StringComparison.Ordinal)) >= 0)
            {
                var end = result.IndexOfAny(PartEnds, start + part.Length);
                result = end < 0 ? result[..start] : result.Remove(start, end - start);
            }
        }

        return result;
    }

    /// <summary>Allows the values that both UI frameworks can save.</summary>
    private void AddSimpleValues()
    {
        Type[] simple =
        [
            typeof(bool), typeof(byte), typeof(sbyte), typeof(short), typeof(ushort), typeof(int), typeof(uint),
            typeof(long), typeof(ulong), typeof(float), typeof(double), typeof(decimal), typeof(char), typeof(string),
            typeof(DateTime), typeof(DateTimeOffset), typeof(TimeSpan), typeof(Guid), typeof(Uri), typeof(Version),
            typeof(IPAddress),
        ];
        foreach (var type in simple)
        {
            Add(type);
        }
    }
}
