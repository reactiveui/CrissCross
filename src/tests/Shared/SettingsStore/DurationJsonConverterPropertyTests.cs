// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text.Json;
using CrissCross.SettingsStorage;
using CsCheck;
#if CRISSCROSS_WINUI
using Duration = Microsoft.UI.Xaml.Duration;
#else
using Duration = System.Windows.Duration;
#endif

#if CRISSCROSS_WINUI && REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks how a saved duration is written and read.</summary>
public sealed class DurationJsonConverterPropertyTests
{
    /// <summary>The longest generated time span, in ticks.</summary>
    private const long LongestTicks = 1_000_000_000_000;

    /// <summary>The options that hold the converter.</summary>
    private static readonly JsonSerializerOptions Options = new() { Converters = { new DurationJsonConverter() } };

    /// <summary>Verifies every time span is read back as it was written.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_GivesBackAWrittenTimeSpan()
    {
        Gen.Long[0, LongestTicks].Sample(static ticks =>
        {
            var duration = new Duration(TimeSpan.FromTicks(ticks));
            return JsonSerializer.Deserialize<Duration>(JsonSerializer.Serialize(duration, Options), Options).TimeSpan.Ticks == ticks;
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies a duration with no time span is written as its kind and read back.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_GivesBackAWrittenKind()
    {
        var automatic = JsonSerializer.Serialize(Duration.Automatic, Options);
        var forever = JsonSerializer.Serialize(Duration.Forever, Options);

        await Assert.That(automatic).IsEqualTo("""{"Kind":"Automatic"}""");
        await Assert.That(forever).IsEqualTo("""{"Kind":"Forever"}""");
        await Assert.That(JsonSerializer.Deserialize<Duration>(automatic, Options) == Duration.Automatic).IsTrue();
        await Assert.That(JsonSerializer.Deserialize<Duration>(forever, Options) == Duration.Forever).IsTrue();
    }

    /// <summary>Verifies a property that says nothing about the duration is passed over.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_PassesOverOtherProperties() =>
        await Assert.That(JsonSerializer.Deserialize<Duration>("""{"Other":{"a":[1]},"Kind":"Forever"}""", Options) == Duration.Forever).IsTrue();

    /// <summary>Verifies text that holds no usable duration is refused.</summary>
    /// <param name="json">The saved text.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("1")]
    [Arguments("{}")]
    [Arguments("""{"Kind":"Never"}""")]
    [Arguments("""{"TimeSpan":"soon"}""")]
    [Arguments("""{"TimeSpan":"-00:00:01"}""")]
    public async Task Read_RefusesWhatHoldsNoDuration(string json) =>
        await Assert.That(() => JsonSerializer.Deserialize<Duration>(json, Options)).Throws<JsonException>();

    /// <summary>Verifies an object whose text ends early is refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_RefusesAnObjectThatEndsEarly() =>
        await Assert.That(static () => ReadUnfinished()).Throws<JsonException>();

    /// <summary>Reads an object that stops after its opening brace, with more said to be coming.</summary>
    /// <returns>The duration.</returns>
    private static Duration ReadUnfinished()
    {
        var reader = new Utf8JsonReader("{"u8, false, default);
        _ = reader.Read();
        return new DurationJsonConverter().Read(ref reader, typeof(Duration), Options);
    }
}
