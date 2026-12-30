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

/// <summary>Checks <c>User32</c>.</summary>
public sealed partial class User32PropertyTests
{
    /// <summary>Verifies the structures declared in <c>WinUser.h</c> and <c>windef.h</c>.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UserStructures_MatchTheWindowsHeaders()
    {
        const int natural = sizeof(long);
        await Matches<User32.NativeRectangle>("Left:LONG Top:LONG Right:LONG Bottom:LONG", natural);
        await Matches<User32.NativeMonitorInfo>("Size:DWORD Monitor:RECT Work:RECT Flags:DWORD", natural);
    }

    /// <summary>
    /// Verifies the structures of the undocumented composition calls. No SDK header declares them, so the field lists
    /// are those of the published descriptions of <c>DwmGetColorizationParameters</c> and
    /// <c>SetWindowCompositionAttribute</c>.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UndocumentedStructures_HaveTheExpectedLayout()
    {
        const int natural = sizeof(long);
        await Matches<Dwmapi.ColorizationParameters>(
            "Color:DWORD AfterGlow:DWORD Intensity:DWORD AfterGlowBalance:DWORD BlurBalance:DWORD "
            + "GlassReflectionIntensity:DWORD OpaqueValue:int",
            natural);
        await Matches<User32.AccentPolicy>("State:DWORD Flags:DWORD GradientColor:DWORD AnimationId:DWORD", natural);
        await Matches<User32.CompositionAttributeData>("Attribute:DWORD Data:PTR SizeOfData:int", natural);
    }

    /// <summary>Compares a declaration with the layout the C compiler gives the header's fields.</summary>
    /// <typeparam name="T">The declared structure.</typeparam>
    /// <param name="specification">Space separated <c>field:TYPE</c> or <c>field:TYPE*count</c> entries.</param>
    /// <param name="pack">The largest alignment the header allows a field.</param>
    /// <returns>A task representing the asynchronous assertions.</returns>
    private static async Task Matches<T>(string specification, int pack)
    {
        var offset = 0;
        var widest = 1;
        foreach (var entry in specification.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = entry.Split(':', '*');
            var (size, alignment) = Measure(parts[1]);
            var count = parts.Length > 2 ? int.Parse(parts[2], CultureInfo.InvariantCulture) : 1;
            alignment = Math.Min(alignment, pack);
            widest = Math.Max(widest, alignment);
            offset = Align(offset, alignment);

            await Assert.That((int)Marshal.OffsetOf<T>(FieldName<T>(parts[0]))).IsEqualTo(offset);
            offset += size * count;
        }

        await Assert.That(Marshal.SizeOf<T>()).IsEqualTo(Align(offset, widest));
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

    /// <summary>Rounds an offset up to an alignment.</summary>
    /// <param name="offset">The offset.</param>
    /// <param name="alignment">The alignment.</param>
    /// <returns>The first aligned offset that is not smaller.</returns>
    private static int Align(int offset, int alignment) => (offset + alignment - 1) / alignment * alignment;

    /// <summary>Gives the size and natural alignment of a Windows type.</summary>
    /// <param name="type">The header's name of the type.</param>
    /// <returns>The size and alignment in bytes.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The type is not one the specifications use.</exception>
    private static Drawn<int, int> Measure(string type) =>
        type switch
        {
            "int" or "UINT" or "DWORD" or "LONG" => Drawn.Of(sizeof(int), sizeof(int)),
            "PTR" => Drawn.Of(IntPtr.Size, IntPtr.Size),
            "RECT" => Drawn.Of(sizeof(decimal), sizeof(int)),
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null),
        };
}
