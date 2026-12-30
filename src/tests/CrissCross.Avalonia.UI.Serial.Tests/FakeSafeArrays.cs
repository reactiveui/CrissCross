// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>
/// Stands in for the array functions of Windows. It counts what is still allocated and locked, so a test can see a leak.
/// Tests that use it run one at a time, because the library holds one set of functions.
/// </summary>
internal sealed class FakeSafeArrays : IDisposable
{
    /// <summary>The size of the descriptor past the element count.</summary>
    private const int CountSize = 8;

    /// <summary>The arrays that are still allocated, with their number of locks.</summary>
    private readonly Dictionary<nint, int> _live = [];

    /// <summary>The functions to restore.</summary>
    private readonly WindowsSafeArrayCalls _previous = WindowsSafeArrayCalls.Current;

    /// <summary>Initializes a new instance of the <see cref="FakeSafeArrays"/> class and installs it.</summary>
    internal FakeSafeArrays()
    {
        Calls = new(Create, Lock, Unlock, Free);
        WindowsSafeArrayCalls.Current = Calls;
    }

    /// <summary>Gets the functions.</summary>
    internal WindowsSafeArrayCalls Calls { get; }

    /// <summary>Gets the number of arrays not yet freed.</summary>
    internal int Live => _live.Count;

    /// <summary>Gets the number of locks not yet released.</summary>
    internal int Locks
    {
        get
        {
            var locks = 0;
            foreach (var count in _live.Values)
            {
                locks += count;
            }

            return locks;
        }
    }

    /// <summary>Gets or sets a value indicating whether the next unlock fails.</summary>
    internal bool FailNextUnlock { get; set; }

    /// <summary>Gets or sets a value indicating whether the next lock gives no elements, so that filling fails.</summary>
    internal bool EmptyNextLock { get; set; }

    /// <inheritdoc/>
    public void Dispose() => WindowsSafeArrayCalls.Current = _previous;

    /// <summary>Makes an array: a descriptor whose first field points at the elements.</summary>
    /// <param name="variantType">The element type.</param>
    /// <param name="length">The number of elements.</param>
    /// <returns>The array.</returns>
    private nint Create(ushort variantType, int length)
    {
        var elementSize = variantType switch
        {
            WindowsVariant.Int32 => sizeof(int),
            WindowsVariant.Double => sizeof(double),
            _ => IntPtr.Size,
        };
        var bytes = new byte[Math.Max(1, length * elementSize)];
        var data = Marshal.AllocHGlobal(bytes.Length);
        Marshal.Copy(bytes, 0, data, bytes.Length);
        var array = Marshal.AllocHGlobal(WindowsSafeArray.CountOffset + CountSize);
        Marshal.WriteIntPtr(array, data);
        Marshal.WriteInt32(array, WindowsSafeArray.CountOffset, length);
        _live.Add(array, 0);
        return array;
    }

    /// <summary>Locks an array.</summary>
    /// <param name="array">The array.</param>
    /// <returns>Its elements.</returns>
    private nint Lock(nint array)
    {
        _live[array]++;
        if (!EmptyNextLock)
        {
            return Marshal.ReadIntPtr(array);
        }

        EmptyNextLock = false;
        return 0;
    }

    /// <summary>Unlocks an array.</summary>
    /// <param name="array">The array.</param>
    /// <exception cref="InvalidOperationException">The test asked for a failure.</exception>
    private void Unlock(nint array)
    {
        _live[array]--;
        if (!FailNextUnlock)
        {
            return;
        }

        FailNextUnlock = false;
        throw new InvalidOperationException("The unlock failed.");
    }

    /// <summary>Frees an array, releasing its references as Windows does.</summary>
    /// <param name="array">The array.</param>
    /// <param name="variantType">The element type.</param>
    /// <exception cref="InvalidOperationException">The array is still locked.</exception>
    private void Free(nint array, ushort variantType)
    {
        if (_live[array] != 0)
        {
            throw new InvalidOperationException("A locked array cannot be freed.");
        }

        var data = Marshal.ReadIntPtr(array);
        var count = Marshal.ReadInt32(array, WindowsSafeArray.CountOffset);
        for (var i = 0; variantType == WindowsVariant.Unknown && i < count; i++)
        {
            var reference = Marshal.ReadIntPtr(data, i * IntPtr.Size);
            if (reference != 0)
            {
                _ = Marshal.Release(reference);
            }
        }

        _ = _live.Remove(array);
        Marshal.FreeHGlobal(data);
        Marshal.FreeHGlobal(array);
    }
}
