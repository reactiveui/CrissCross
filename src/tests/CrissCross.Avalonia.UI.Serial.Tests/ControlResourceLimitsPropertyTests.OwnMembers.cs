// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
#else
using CrissCross.Avalonia.UI;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ControlResourceLimits</c>.</summary>
public sealed partial class ControlResourceLimitsPropertyTests
{
    /// <summary>Checks the settings file limit keeps a positive size and refuses any other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task MaximumSettingsFileBytes_KeepsOnlyPositiveSizes() =>
        await Assert.That(static () => Gen.Long[-Registration.Greatest, Registration.Greatest].Sample(
            static bytes =>
            {
                try
                {
                    var limits = ControlResourceLimits.Default with { MaximumSettingsFileBytes = bytes };
                    return bytes > 0 && limits.MaximumSettingsFileBytes == bytes;
                }
                catch (ArgumentOutOfRangeException)
                {
                    return bytes <= 0;
                }
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
