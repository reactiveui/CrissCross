// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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

/// <summary>Checks the <c>dwmapi.dll</c> calls against real Windows.</summary>
public sealed class DwmapiPropertyTests
{
    /// <summary>Verifies an attribute call with any wrong buffer size is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WindowAttributeCalls_WithAWrongSize_ReturnInvalidArgument()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int.Select(static value => (Dwmapi.WindowAttribute)value), Gen.Int.Where(static size => size != sizeof(int)), Drawn.Of).Sample(
                static (attribute, size) =>
                {
                    var signed = 0;
                    var unsigned = 0U;
                    return Dwmapi.DwmSetWindowAttribute(IntPtr.Zero, attribute, ref signed, size) == HRESULT.E_INVALIDARG
                        && Dwmapi.DwmSetWindowAttribute(IntPtr.Zero, attribute, ref unsigned, size) == HRESULT.E_INVALIDARG
                        && Dwmapi.DwmGetWindowAttribute(IntPtr.Zero, attribute, ref signed, size) == HRESULT.E_INVALIDARG;
                },
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies extending the frame of no window reports the failure as an exception.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DwmExtendFrameIntoClientArea_WithoutAWindow_Throws() =>
        await Assert.That(static () =>
        {
            var margins = default(UxTheme.Margins);
            Dwmapi.DwmExtendFrameIntoClientArea(IntPtr.Zero, ref margins);
        }).Throws<Exception>();

    /// <summary>Verifies the entry point exported by ordinal can be called.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DwmGetColorizationParameters_OnWindows_Succeeds() =>
        await Assert.That(static () => Dwmapi.DwmGetColorizationParameters(out _)).ThrowsNothing();

    /// <summary>Verifies the opaque flag keeps each value in a structure of seven four byte fields.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DwmColorizationParameters_OpaqueFlag_IsANativeBool()
    {
        const int fields = 7;

        Gen.Bool.Sample(static value =>
        {
            var parameters = default(Dwmapi.ColorizationParameters) with { IsOpaqueBlend = value };
            return parameters.IsOpaqueBlend == value;
        });

        await Assert.That(Marshal.SizeOf<Dwmapi.ColorizationParameters>()).IsEqualTo(fields * sizeof(int));
    }
}
