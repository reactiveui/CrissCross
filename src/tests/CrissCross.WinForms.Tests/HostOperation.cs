// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>One host operation.</summary>
/// <param name="Step">What to do.</param>
/// <param name="Page">The view model type a navigation targets.</param>
/// <param name="Enabled">The new enablement.</param>
internal sealed record HostOperation(HostStep Step, HostPage Page, bool? Enabled)
{
    /// <summary>Generates operations, mostly navigations.</summary>
    internal static readonly Gen<HostOperation> Generator = Gen.Select(
        Weighted.Choose(
            Weighted.Of(12, Gen.Int[(int)HostStep.Resolved, (int)HostStep.RuntimeReset].Select(static x => (HostStep)x)),
            Weighted.Of(8, Gen.Const(HostStep.Back)),
            Weighted.Of(2, Gen.Const(HostStep.Clear)),
            Weighted.Of(4, Gen.Const(HostStep.Refresh)),
            Weighted.Of(4, Gen.Const(HostStep.Empty)),
            Weighted.Of(4, Gen.Const(HostStep.Enable)),
            Weighted.Of(2, Gen.Const(HostStep.ToggleLocator)),
            Weighted.Of(3, Gen.Const(HostStep.ToggleService)),
            Weighted.Of(1, Gen.Const(HostStep.Dispose))),
        Gen.Enum<HostPage>(),
        Gen.Bool.Nullable(),
        static (step, page, enabled) => new HostOperation(step, page, enabled));
}
