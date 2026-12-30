// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>AlarmBanner</c>.</summary>
public sealed partial class AlarmBannerPropertyTests
{
    /// <summary>Checks each command field names the property which holds its command.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task AcknowledgeCommandPropertyAndCloseCommandProperty_NameTheirProperties() =>
        await Assert.That(static () => Gen.Bool.Sample(
            static acknowledges =>
            {
                AlarmBanner banner = new();
                var field = acknowledges ? AlarmBanner.AcknowledgeCommandProperty : AlarmBanner.CloseCommandProperty;
                var expected = acknowledges ? nameof(AlarmBanner.AcknowledgeCommand) : nameof(AlarmBanner.CloseCommand);
                var command = acknowledges ? banner.AcknowledgeCommand : banner.CloseCommand;
                return field.Name == expected && ReferenceEquals(banner.GetValue(field), command);
            },
            iter: Registration.Samples,
            threads: 1)).ThrowsNothing();
}
