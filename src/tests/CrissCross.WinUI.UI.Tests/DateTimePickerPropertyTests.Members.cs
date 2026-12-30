// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using DateTimePicker = CrissCross.Reactive.WinUI.UI.DateTimePicker;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using DateTimePicker = CrissCross.WinUI.UI.DateTimePicker;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>DateTimePicker</c>.</summary>
public sealed partial class DateTimePickerPropertyTests
{
    /// <summary>A new picker reads the time of the system, and keeps the provider it is given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TimeProvider_IsTheSystemOneUntilItIsReplaced() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Bool,
            static (_, replace) =>
            {
                var picker = new DateTimePicker();
                var given = TimeProvider.System;
                var fresh = ReferenceEquals(picker.TimeProvider, given);
                if (replace)
                {
                    picker.TimeProvider = given;
                }

                return fresh && ReferenceEquals(picker.TimeProvider, given);
            })).IsTrue();
}
