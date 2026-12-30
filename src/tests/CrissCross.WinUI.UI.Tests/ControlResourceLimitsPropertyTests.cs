// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.Foundation;
using Windows.UI;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI;
using ControlResourceLimits = CrissCross.Reactive.WinUI.UI.ControlResourceLimits;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using ControlResourceLimits = CrissCross.WinUI.UI.ControlResourceLimits;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the settings of <see cref="ControlResourceLimits"/>.</summary>
public sealed partial class ControlResourceLimitsPropertyTests
{
    /// <summary>How far below the lowest accepted limit the refused values reach.</summary>
    private const int RefusedSpan = 1000;

    /// <summary>The lowest valid <c>MaximumImagePixels</c>.</summary>
    private const int MaximumImagePixelsLowest = 1;

    /// <summary>The highest <c>MaximumImagePixels</c> to try.</summary>
    private const int MaximumImagePixelsHighest = 1001;

    /// <summary>The lowest valid <c>MaximumImageBytes</c>.</summary>
    private const int MaximumImageBytesLowest = 1;

    /// <summary>The highest <c>MaximumImageBytes</c> to try.</summary>
    private const int MaximumImageBytesHighest = 1001;

    /// <summary>The lowest valid <c>MaximumDownloadBytes</c>.</summary>
    private const int MaximumDownloadBytesLowest = 1;

    /// <summary>The highest <c>MaximumDownloadBytes</c> to try.</summary>
    private const int MaximumDownloadBytesHighest = 1001;

    /// <summary>The lowest valid <c>MaximumFrameCacheBytes</c>.</summary>
    private const int MaximumFrameCacheBytesLowest = 1;

    /// <summary>The highest <c>MaximumFrameCacheBytes</c> to try.</summary>
    private const int MaximumFrameCacheBytesHighest = 1001;

    /// <summary>The lowest valid <c>MaximumDownloadCacheBytes</c>.</summary>
    private const int MaximumDownloadCacheBytesLowest = 1;

    /// <summary>The highest <c>MaximumDownloadCacheBytes</c> to try.</summary>
    private const int MaximumDownloadCacheBytesHighest = 1001;

    /// <summary>The lowest valid <c>MaximumTagLength</c>.</summary>
    private const int MaximumTagLengthLowest = 1;

    /// <summary>The highest <c>MaximumTagLength</c> to try.</summary>
    private const int MaximumTagLengthHighest = 1001;

    /// <summary>The lowest valid <c>MaximumNestingDepth</c>.</summary>
    private const int MaximumNestingDepthLowest = 1;

    /// <summary>The highest <c>MaximumNestingDepth</c> to try.</summary>
    private const int MaximumNestingDepthHighest = 1001;

    /// <summary>The lowest valid <c>MaximumQueuedMessages</c>.</summary>
    private const int MaximumQueuedMessagesLowest = 1;

    /// <summary>The highest <c>MaximumQueuedMessages</c> to try.</summary>
    private const int MaximumQueuedMessagesHighest = 1001;

    /// <summary>The lowest valid <c>MaximumNavigationHistory</c>.</summary>
    private const int MaximumNavigationHistoryLowest = 1;

    /// <summary>The highest <c>MaximumNavigationHistory</c> to try.</summary>
    private const int MaximumNavigationHistoryHighest = 1001;

    /// <summary>The lowest valid <c>MaximumGaugeTicks</c>.</summary>
    private const int MaximumGaugeTicksLowest = 1;

    /// <summary>The highest <c>MaximumGaugeTicks</c> to try.</summary>
    private const int MaximumGaugeTicksHighest = 1001;

    /// <summary>The lowest valid <c>MaximumSettingsFileBytes</c>.</summary>
    private const int MaximumSettingsFileBytesLowest = 1;

    /// <summary>The highest <c>MaximumSettingsFileBytes</c> to try.</summary>
    private const int MaximumSettingsFileBytesHighest = 1001;

    /// <summary>Checks every setting keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ControlResourceLimits(),
                SettingCheck.With<ControlResourceLimits, long>(
                    nameof(ControlResourceLimits.MaximumImagePixels),
                    ValidValues.Between(MaximumImagePixelsLowest, MaximumImagePixelsHighest).Select(static value => (long)value),
                    static (owner, value) => owner with { MaximumImagePixels = value },
                    static owner => owner.MaximumImagePixels),
                SettingCheck.With<ControlResourceLimits, long>(
                    nameof(ControlResourceLimits.MaximumImageBytes),
                    ValidValues.Between(MaximumImageBytesLowest, MaximumImageBytesHighest).Select(static value => (long)value),
                    static (owner, value) => owner with { MaximumImageBytes = value },
                    static owner => owner.MaximumImageBytes),
                SettingCheck.With<ControlResourceLimits, long>(
                    nameof(ControlResourceLimits.MaximumDownloadBytes),
                    ValidValues.Between(MaximumDownloadBytesLowest, MaximumDownloadBytesHighest).Select(static value => (long)value),
                    static (owner, value) => owner with { MaximumDownloadBytes = value },
                    static owner => owner.MaximumDownloadBytes),
                SettingCheck.With<ControlResourceLimits, long>(
                    nameof(ControlResourceLimits.MaximumFrameCacheBytes),
                    ValidValues.Between(MaximumFrameCacheBytesLowest, MaximumFrameCacheBytesHighest).Select(static value => (long)value),
                    static (owner, value) => owner with { MaximumFrameCacheBytes = value },
                    static owner => owner.MaximumFrameCacheBytes),
                SettingCheck.With<ControlResourceLimits, long>(
                    nameof(ControlResourceLimits.MaximumDownloadCacheBytes),
                    ValidValues.Between(MaximumDownloadCacheBytesLowest, MaximumDownloadCacheBytesHighest).Select(static value => (long)value),
                    static (owner, value) => owner with { MaximumDownloadCacheBytes = value },
                    static owner => owner.MaximumDownloadCacheBytes),
                SettingCheck.With<ControlResourceLimits, int>(
                    nameof(ControlResourceLimits.MaximumTagLength),
                    ValidValues.Between(MaximumTagLengthLowest, MaximumTagLengthHighest),
                    static (owner, value) => owner with { MaximumTagLength = value },
                    static owner => owner.MaximumTagLength),
                SettingCheck.With<ControlResourceLimits, int>(
                    nameof(ControlResourceLimits.MaximumNestingDepth),
                    ValidValues.Between(MaximumNestingDepthLowest, MaximumNestingDepthHighest),
                    static (owner, value) => owner with { MaximumNestingDepth = value },
                    static owner => owner.MaximumNestingDepth),
                SettingCheck.With<ControlResourceLimits, int>(
                    nameof(ControlResourceLimits.MaximumQueuedMessages),
                    ValidValues.Between(MaximumQueuedMessagesLowest, MaximumQueuedMessagesHighest),
                    static (owner, value) => owner with { MaximumQueuedMessages = value },
                    static owner => owner.MaximumQueuedMessages)) > 0)).IsTrue();

    /// <summary>Checks the settings from MaximumNavigationHistory on keeps its value and leaves the others alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Settings_FromMaximumNavigationHistory_KeepTheirValues() =>
        await Assert.That((SettingCheck.Holds(
                static () => new ControlResourceLimits(),
                SettingCheck.With<ControlResourceLimits, int>(
                    nameof(ControlResourceLimits.MaximumNavigationHistory),
                    ValidValues.Between(MaximumNavigationHistoryLowest, MaximumNavigationHistoryHighest),
                    static (owner, value) => owner with { MaximumNavigationHistory = value },
                    static owner => owner.MaximumNavigationHistory),
                SettingCheck.With<ControlResourceLimits, int>(
                    nameof(ControlResourceLimits.MaximumGaugeTicks),
                    ValidValues.Between(MaximumGaugeTicksLowest, MaximumGaugeTicksHighest),
                    static (owner, value) => owner with { MaximumGaugeTicks = value },
                    static owner => owner.MaximumGaugeTicks),
                SettingCheck.With<ControlResourceLimits, long>(
                    nameof(ControlResourceLimits.MaximumSettingsFileBytes),
                    ValidValues.Between(MaximumSettingsFileBytesLowest, MaximumSettingsFileBytesHighest).Select(static value => (long)value),
                    static (owner, value) => owner with { MaximumSettingsFileBytes = value },
                    static owner => owner.MaximumSettingsFileBytes)) > 0)).IsTrue();

    /// <summary>Checks <c>MaximumImagePixels</c> refuses a value outside its range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaximumImagePixels_OutOfRangeIsRefused() =>
        await Assert.That((SettingCheck.Refuses(
                static () => new ControlResourceLimits(),
                ValidValues.Between(MaximumImagePixelsLowest - RefusedSpan, MaximumImagePixelsLowest - 1).Select(static value => (long)value),
                static (owner, value) => _ = owner with { MaximumImagePixels = value }) > 0)).IsTrue();

    /// <summary>Checks <c>MaximumImageBytes</c> refuses a value outside its range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaximumImageBytes_OutOfRangeIsRefused() =>
        await Assert.That((SettingCheck.Refuses(
                static () => new ControlResourceLimits(),
                ValidValues.Between(MaximumImageBytesLowest - RefusedSpan, MaximumImageBytesLowest - 1).Select(static value => (long)value),
                static (owner, value) => _ = owner with { MaximumImageBytes = value }) > 0)).IsTrue();

    /// <summary>Checks <c>MaximumDownloadBytes</c> refuses a value outside its range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaximumDownloadBytes_OutOfRangeIsRefused() =>
        await Assert.That((SettingCheck.Refuses(
                static () => new ControlResourceLimits(),
                ValidValues.Between(MaximumDownloadBytesLowest - RefusedSpan, MaximumDownloadBytesLowest - 1).Select(static value => (long)value),
                static (owner, value) => _ = owner with { MaximumDownloadBytes = value }) > 0)).IsTrue();

    /// <summary>Checks <c>MaximumFrameCacheBytes</c> refuses a value outside its range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaximumFrameCacheBytes_OutOfRangeIsRefused() =>
        await Assert.That((SettingCheck.Refuses(
                static () => new ControlResourceLimits(),
                ValidValues.Between(MaximumFrameCacheBytesLowest - RefusedSpan, MaximumFrameCacheBytesLowest - 1).Select(static value => (long)value),
                static (owner, value) => _ = owner with { MaximumFrameCacheBytes = value }) > 0)).IsTrue();

    /// <summary>Checks <c>MaximumDownloadCacheBytes</c> refuses a value outside its range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaximumDownloadCacheBytes_OutOfRangeIsRefused() =>
        await Assert.That((SettingCheck.Refuses(
                static () => new ControlResourceLimits(),
                ValidValues.Between(MaximumDownloadCacheBytesLowest - RefusedSpan, MaximumDownloadCacheBytesLowest - 1).Select(static value => (long)value),
                static (owner, value) => _ = owner with { MaximumDownloadCacheBytes = value }) > 0)).IsTrue();

    /// <summary>Checks <c>MaximumTagLength</c> refuses a value outside its range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaximumTagLength_OutOfRangeIsRefused() =>
        await Assert.That((SettingCheck.Refuses(
                static () => new ControlResourceLimits(),
                ValidValues.Between(MaximumTagLengthLowest - RefusedSpan, MaximumTagLengthLowest - 1),
                static (owner, value) => _ = owner with { MaximumTagLength = value }) > 0)).IsTrue();

    /// <summary>Checks <c>MaximumNestingDepth</c> refuses a value outside its range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaximumNestingDepth_OutOfRangeIsRefused() =>
        await Assert.That((SettingCheck.Refuses(
                static () => new ControlResourceLimits(),
                ValidValues.Between(MaximumNestingDepthLowest - RefusedSpan, MaximumNestingDepthLowest - 1),
                static (owner, value) => _ = owner with { MaximumNestingDepth = value }) > 0)).IsTrue();

    /// <summary>Checks <c>MaximumQueuedMessages</c> refuses a value outside its range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaximumQueuedMessages_OutOfRangeIsRefused() =>
        await Assert.That((SettingCheck.Refuses(
                static () => new ControlResourceLimits(),
                ValidValues.Between(MaximumQueuedMessagesLowest - RefusedSpan, MaximumQueuedMessagesLowest - 1),
                static (owner, value) => _ = owner with { MaximumQueuedMessages = value }) > 0)).IsTrue();

    /// <summary>Checks <c>MaximumNavigationHistory</c> refuses a value outside its range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaximumNavigationHistory_OutOfRangeIsRefused() =>
        await Assert.That((SettingCheck.Refuses(
                static () => new ControlResourceLimits(),
                ValidValues.Between(MaximumNavigationHistoryLowest - RefusedSpan, MaximumNavigationHistoryLowest - 1),
                static (owner, value) => _ = owner with { MaximumNavigationHistory = value }) > 0)).IsTrue();

    /// <summary>Checks <c>MaximumGaugeTicks</c> refuses a value outside its range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaximumGaugeTicks_OutOfRangeIsRefused() =>
        await Assert.That((SettingCheck.Refuses(
                static () => new ControlResourceLimits(),
                ValidValues.Between(MaximumGaugeTicksLowest - RefusedSpan, MaximumGaugeTicksLowest - 1),
                static (owner, value) => _ = owner with { MaximumGaugeTicks = value }) > 0)).IsTrue();

    /// <summary>Checks <c>MaximumSettingsFileBytes</c> refuses a value outside its range.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MaximumSettingsFileBytes_OutOfRangeIsRefused() =>
        await Assert.That((SettingCheck.Refuses(
                static () => new ControlResourceLimits(),
                ValidValues.Between(MaximumSettingsFileBytesLowest - RefusedSpan, MaximumSettingsFileBytesLowest - 1).Select(static value => (long)value),
                static (owner, value) => _ = owner with { MaximumSettingsFileBytes = value }) > 0)).IsTrue();
}
