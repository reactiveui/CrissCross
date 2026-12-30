// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Storage;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Storage;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Storage;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Storage;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>A settings store that keeps values in memory.</summary>
[DebuggerDisplay("MemoryStore: {Writes} writes")]
public sealed class MemoryStore : IStore
{
    /// <summary>Gets the saved values by ID.</summary>
    internal Dictionary<string, IDictionary<string, object?>> Saved { get; } = [with(StringComparer.Ordinal)];

    /// <summary>Gets the number of saves.</summary>
    internal int Writes { get; private set; }

    /// <summary>Gets or sets what the next writes fail with.</summary>
    internal Exception? Failure { get; set; }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<string> ListIds() => Saved.Keys;

    /// <inheritdoc/>
    public void SetData(string id, IDictionary<string, object?> values)
    {
        if (Failure is { } failure)
        {
            throw failure;
        }

        Writes++;
        Saved[id] = new Dictionary<string, object?>(values, StringComparer.Ordinal);
    }

    /// <inheritdoc/>
    public IDictionary<string, object?> GetData(string id) =>
        Saved.TryGetValue(id, out var values) ? values : new Dictionary<string, object?>(StringComparer.Ordinal);

    /// <inheritdoc/>
    public void ClearData(string id) => _ = Saved.Remove(id);

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void ClearAll() => Saved.Clear();
}
