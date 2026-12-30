// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.InteropServices;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Interop;
#else
using CrissCross.WPF.UI.Interop;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>Dwmapi</c>.</summary>
public sealed partial class DwmapiPropertyTests
{
    /// <summary>Verifies the opaque blend flag is the native four byte boolean, where any set bit means true.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OpaqueBlend_IsTheNativeBoolean()
    {
        Gen.Int.Sample(static native =>
        {
            var opaqueAt = (int)Marshal.OffsetOf<Dwmapi.ColorizationParameters>(FieldName<Dwmapi.ColorizationParameters>("OpaqueValue"));
            var memory = Marshal.AllocHGlobal(Marshal.SizeOf<Dwmapi.ColorizationParameters>());
            try
            {
                Marshal.StructureToPtr(default(Dwmapi.ColorizationParameters), memory, false);
                Marshal.WriteInt32(memory, opaqueAt, native);
                var data = Marshal.PtrToStructure<Dwmapi.ColorizationParameters>(memory);
                var read = data.IsOpaqueBlend == (native != 0);
                data = data with { IsOpaqueBlend = native != 0 };
                Marshal.StructureToPtr(data, memory, false);
                return read && Marshal.ReadInt32(memory, opaqueAt) == (native != 0 ? 1 : 0);
            }
            finally
            {
                Marshal.FreeHGlobal(memory);
            }
        });
        await Task.CompletedTask;
    }

    /// <summary>Gives the name of the field that stores a member.</summary>
    /// <typeparam name="T">The declared structure.</typeparam>
    /// <param name="member">The name of a field or an automatic property.</param>
    /// <returns>The field name, which the compiler chooses for an automatic property.</returns>
    private static string FieldName<T>(string member)
    {
        var backingField = $"<{member}>k__BackingField";
        try
        {
            _ = Marshal.OffsetOf<T>(backingField);
            return backingField;
        }
        catch (ArgumentException)
        {
            return member;
        }
    }
}
