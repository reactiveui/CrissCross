// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text.Json;
using CrissCross.SettingsStorage;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks how a value made of numbers is written and read.</summary>
public sealed class NumbersJsonConverterPropertyTests
{
    /// <summary>The options that hold the converter.</summary>
    private static readonly JsonSerializerOptions Options = new()
    {
        Converters =
        {
            new NumbersJsonConverter<Pair>(
                ["First", "Second"],
                static numbers => numbers[0] < numbers[1] || double.IsNaN(numbers[0]) || double.IsNaN(numbers[1])
                    ? new(numbers[0], numbers[1])
                    : throw new ArgumentException("The first number must be the smaller."),
                static pair => [pair.First, pair.Second]),
        },
    };

    /// <summary>Verifies every pair of numbers, finite or not, is read back as it was written.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_GivesBackWhatWasWritten()
    {
        var numbers = Gen.OneOf(Gen.Double, Gen.Const(double.NaN), Gen.Const(double.PositiveInfinity), Gen.Const(double.NegativeInfinity));
        Gen.Select(numbers, numbers, Drawn.Of)
            .Where(static (first, second) => first < second || double.IsNaN(first) || double.IsNaN(second))
            .Sample(static (first, second) =>
            {
                var read = JsonSerializer.Deserialize<Pair>(JsonSerializer.Serialize(new Pair(first, second), Options), Options);
                return read.First.CompareTo(first) == 0 && read.Second.CompareTo(second) == 0;
            });
        await Task.CompletedTask;
    }

    /// <summary>Verifies a number that JSON cannot hold is written as text.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Write_PutsAnEndlessNumberInText() =>
        await Assert.That(JsonSerializer.Serialize(new Pair(double.NegativeInfinity, 1D), Options)).IsEqualTo("""{"First":"-Infinity","Second":1}""");

    /// <summary>Verifies a property that is not one of the numbers is passed over.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_PassesOverOtherProperties() =>
        await Assert.That(JsonSerializer.Deserialize<Pair>("""{"Area":{"a":[1]},"Second":1,"First":0}""", Options)).IsEqualTo(new(0D, 1D));

    /// <summary>Verifies text that does not make a value is refused.</summary>
    /// <param name="json">The saved text.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("1")]
    [Arguments("{}")]
    [Arguments("""{"First":true}""")]
    [Arguments("""{"First":"1"}""")]
    [Arguments("""{"First":"one"}""")]
    [Arguments("""{"First":2,"Second":1}""")]
    public async Task Read_RefusesWhatMakesNoValue(string json) =>
        await Assert.That(() => JsonSerializer.Deserialize<Pair>(json, Options)).Throws<JsonException>();

    /// <summary>Verifies an object whose text ends early is refused when its numbers so far make no value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_StopsWhereTheTextStops() =>
        await Assert.That(static () => ReadUnfinished()).Throws<JsonException>();

    /// <summary>Reads an object that stops after its opening brace, with more said to be coming.</summary>
    /// <returns>The pair.</returns>
    private static Pair ReadUnfinished()
    {
        var reader = new Utf8JsonReader("{"u8, false, default);
        _ = reader.Read();
        return ((System.Text.Json.Serialization.JsonConverter<Pair>)Options.Converters[0]).Read(ref reader, typeof(Pair), Options);
    }

    /// <summary>A value made of two numbers.</summary>
    /// <param name="First">The smaller number.</param>
    /// <param name="Second">The larger number.</param>
    private readonly record struct Pair(double First, double Second);
}
