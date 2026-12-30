// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Net;
using System.Runtime.CompilerServices;
using CsCheck;
using Microsoft.UI.Xaml;
using Windows.Foundation;
using Windows.UI;
using Size = Windows.Foundation.Size;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Storage;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Storage;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks that every type a new <see cref="JsonFileStore"/> accepts comes back equal through another one.</summary>
public sealed partial class JsonFileStorePropertyTests
{
    /// <summary>The length of an IPv4 address.</summary>
    private const int ShortAddress = 4;

    /// <summary>The length of an IPv6 address.</summary>
    private const int LongAddress = 16;

    /// <summary>The fewest parts of a version.</summary>
    private const int FewestParts = 2;

    /// <summary>The most parts of a version.</summary>
    private const int MostParts = 4;

    /// <summary>The furthest offset from universal time, in minutes.</summary>
    private const int FurthestOffset = 14 * 60;

    /// <summary>Generates numbers, those that JSON cannot hold included.</summary>
    private static readonly Gen<double> Numbers = Gen.OneOf(
        Gen.Double,
        Gen.Const(double.NaN),
        Gen.Const(double.PositiveInfinity),
        Gen.Const(double.NegativeInfinity),
        Gen.Const(0D),
        Gen.Const(double.MaxValue),
        Gen.Const(double.MinValue));

    /// <summary>Generates extents: zero or more, endless, or not a number.</summary>
    private static readonly Gen<double> Extents = Numbers.Select(Math.Abs);

    /// <summary>Generates corner radii, which WinUI allows from zero up to the largest number.</summary>
    private static readonly Gen<double> Radii = Extents.Where(double.IsFinite);

    /// <summary>Generates texts of whole characters.</summary>
    private static readonly Gen<string> WholeTexts = Gen.Char.Where(static c => !char.IsSurrogate(c)).Array[0, 20].Select(static characters => new string(characters));

    /// <summary>Truth values and whole numbers come back equal.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task WholeNumbers_ComeBackEqual() =>
        await Assert.That(static () =>
        {
            Check(Gen.Bool);
            Check(Gen.Byte);
            Check(Gen.SByte);
            Check(Gen.Short);
            Check(Gen.UShort);
            Check(Gen.Int);
            Check(Gen.UInt);
            Check(Gen.Long);
            Check(Gen.ULong);
        }).ThrowsNothing();

    /// <summary>Fractions come back equal, those that are not numbers included.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Fractions_ComeBackEqual() =>
        await Assert.That(static () =>
        {
            Check(Numbers);
            Check(Gen.OneOf(Gen.Float, Gen.Const(float.NaN), Gen.Const(float.NegativeInfinity), Gen.Const(float.MaxValue)));
            Check(Gen.OneOf(Gen.Decimal, Gen.Const(decimal.MinValue), Gen.Const(decimal.MaxValue)));
        }).ThrowsNothing();

    /// <summary>Characters, texts, identifiers, addresses and versions come back equal.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Texts_ComeBackEqual() =>
        await Assert.That(static () =>
        {
            Check(Gen.Char.Where(static c => !char.IsSurrogate(c)));
            Check(WholeTexts);
            Check(Gen.Guid);
            Check(
                Gen.Select(Gen.Int[0, int.MaxValue], Gen.Int[0, int.MaxValue], Gen.Int[0, int.MaxValue], Gen.Int[0, int.MaxValue], Gen.Int[FewestParts, MostParts], Drawn.Of)
                    .Select(static (major, minor, build, revision, parts) => parts switch
                    {
                        FewestParts => new Version(major, minor),
                        FewestParts + 1 => new Version(major, minor, build),
                        _ => new Version(major, minor, build, revision),
                    }));
            Check(Gen.OneOf(Gen.Byte.Array[ShortAddress], Gen.Byte.Array[LongAddress]).Select(static bytes => new IPAddress(bytes)));
            Check(
                Gen.Select(Gen.Char['a', 'z'].Array[1, 10], Gen.Bool, Drawn.Of)
                    .Select(static (name, absolute) => new Uri(absolute ? $"https://{new string(name)}.example/{new string(name)}" : new string(name), UriKind.RelativeOrAbsolute)),
                static (saved, read) => string.Equals(saved.OriginalString, read.OriginalString, StringComparison.Ordinal));
        }).ThrowsNothing();

    /// <summary>Dates, moments and spans of time come back equal, the first and the last included.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Times_ComeBackEqual() =>
        await Assert.That(static () =>
        {
            Check(
                Gen.Select(Gen.OneOf(Gen.DateTime, Gen.Const(DateTime.MinValue), Gen.Const(DateTime.MaxValue)), Gen.Bool, Drawn.Of)
                    .Select(static (date, universal) => DateTime.SpecifyKind(date, universal ? DateTimeKind.Utc : DateTimeKind.Unspecified)),
                static (saved, read) => saved == read && saved.Kind == read.Kind);
            Check(
                Gen.Select(Gen.Long[TimeSpan.TicksPerDay, DateTime.MaxValue.Ticks - TimeSpan.TicksPerDay], Gen.Int[-FurthestOffset, FurthestOffset], Drawn.Of)
                    .Select(static (ticks, minutes) => new DateTimeOffset(ticks, TimeSpan.FromMinutes(minutes))),
                static (saved, read) => saved.EqualsExact(read));
            Check(Gen.OneOf(Gen.Long.Select(static ticks => new TimeSpan(ticks)), Gen.Const(TimeSpan.MinValue), Gen.Const(TimeSpan.MaxValue)));
        }).ThrowsNothing();

    /// <summary>Points, sizes and rectangles come back equal, the empty ones included.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Areas_ComeBackEqual() =>
        await Assert.That(static () =>
        {
            Check(
                Gen.Select(Numbers, Numbers, Drawn.Of).Select(static (x, y) => new Point(x, y)),
                static (saved, read) => Same([saved.X, saved.Y], [read.X, read.Y]));
            Check(
                Gen.OneOf(Gen.Select(Extents, Extents, Drawn.Of).Select(static (width, height) => new Size(width, height)), Gen.Const(Size.Empty)),
                static (saved, read) => Same([saved.Width, saved.Height], [read.Width, read.Height]));
            Check(
                Gen.OneOf(
                    Gen.Select(Numbers, Numbers, Extents, Extents, Drawn.Of).Select(static (x, y, width, height) => new Rect(x, y, width, height)),
                    Gen.Const(Rect.Empty)),
                static (saved, read) => Same([saved.X, saved.Y, saved.Width, saved.Height], [read.X, read.Y, read.Width, read.Height]));
        }).ThrowsNothing();

    /// <summary>Edges, corners, grid lengths, colors and durations come back equal.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Layouts_ComeBackEqual() =>
        await Assert.That(static () =>
        {
            Check(
                Gen.Select(Numbers, Numbers, Numbers, Numbers, Drawn.Of).Select(static (left, top, right, bottom) => new Thickness(left, top, right, bottom)),
                static (saved, read) => Same([saved.Left, saved.Top, saved.Right, saved.Bottom], [read.Left, read.Top, read.Right, read.Bottom]));
            Check(
                Gen.Select(Radii, Radii, Radii, Radii, Drawn.Of).Select(static (a, b, c, d) => new CornerRadius(a, b, c, d)),
                static (saved, read) => Same([saved.TopLeft, saved.TopRight, saved.BottomRight, saved.BottomLeft], [read.TopLeft, read.TopRight, read.BottomRight, read.BottomLeft]));
            Check(
                Gen.OneOf(
                    Gen.Const(GridLength.Auto),
                    Gen.Select(Gen.Double[0D, 1_000_000D], Gen.Bool, Drawn.Of).Select(static (value, star) => new GridLength(value, star ? GridUnitType.Star : GridUnitType.Pixel))),
                static (saved, read) => saved.GridUnitType == read.GridUnitType && Same([saved.Value], [read.Value]));
            Check(Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Gen.Byte, Drawn.Of).Select(Color.FromArgb));
            Check(Gen.OneOf(
                Gen.Const(Duration.Automatic),
                Gen.Const(Duration.Forever),
                Gen.Long[0, long.MaxValue].Select(static ticks => new Duration(new TimeSpan(ticks)))));
        }).ThrowsNothing();

    /// <summary>Files that an earlier version wrote, with the values worked out from others, are read correctly.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task GetData_ReadsValuesThatEarlierFilesHold()
    {
        const int First = 3;
        const int Second = 4;
        const int Width = 5;
        const int Height = 6;
        await Assert.That(ReadSaved<Size>("""{ "Width": 3, "Height": 4, "IsEmpty": false }""")).IsEqualTo(new Size(First, Second));
        await Assert.That(ReadSaved<Rect>("""{ "X": 3, "Y": 4, "Width": 5, "Height": 6, "Left": 3, "Top": 4, "Right": 8, "Bottom": 10, "IsEmpty": false }"""))
            .IsEqualTo(new Rect(First, Second, Width, Height));
        await Assert.That(ReadSaved<GridLength>("""{ "Value": 3, "GridUnitType": 1, "IsAbsolute": true, "IsAuto": false, "IsStar": false }"""))
            .IsEqualTo(new GridLength(First));
        await Assert.That(ReadSaved<Duration>("""{ "HasTimeSpan": true, "TimeSpan": "00:00:05" }""")).IsEqualTo(new Duration(TimeSpan.FromSeconds(Width)));
    }

    /// <summary>Compares the numbers of two values, where not a number equals itself.</summary>
    /// <param name="saved">The numbers that were saved.</param>
    /// <param name="read">The numbers that were read.</param>
    /// <returns>True if each number is the same.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool Same(ReadOnlySpan<double> saved, ReadOnlySpan<double> read) => saved.SequenceEqual(read);

    /// <summary>Writes a settings file by hand and reads its value with a new store.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="json">The saved value.</param>
    /// <returns>The value that was read.</returns>
    private static object? ReadSaved<T>(string json)
    {
        using var folder = new TemporaryFolder();
        _ = Directory.CreateDirectory(folder.Path);
        var type = System.Text.Json.JsonEncodedText.Encode(typeof(T).AssemblyQualifiedName!);
        File.WriteAllText(Path.Combine(folder.Path, $"{Id}.json"), $$"""[ { "Type": "{{type}}", "Name": "{{Name}}", "Value": {{json}} } ]""");
        return new JsonFileStore(folder.Path).GetData(Id)[Name];
    }

    /// <summary>Saves generated values with one store and reads each with a new one, with and without reflection.</summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="values">The values.</param>
    /// <param name="same">Compares the saved and the read value, or null to use their equality.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Check<T>(Gen<T> values, Func<T, T, bool>? same = null)
        where T : notnull =>
        Gen.Select(values, Gen.Bool, Drawn.Of).Sample(
            (value, reflect) =>
            {
                object? saved;
                if (reflect)
                {
                    using var folder = new TemporaryFolder();
                    new JsonFileStore(folder.Path).SetData(Id, new Dictionary<string, object?> { [Name] = value });
                    saved = new JsonFileStore(folder.Path).GetData(Id)[Name];
                }
                else
                {
                    saved = RoundTripWithoutReflection(value);
                }

                return saved is T read && (same?.Invoke(value, read) ?? EqualityComparer<T>.Default.Equals(value, read));
            },
            iter: Cases,
            threads: 1);

    /// <summary>Writes a value and reads it back as an application does that cannot use reflection.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The value that was read.</returns>
    private static object? RoundTripWithoutReflection(object value)
    {
        using var stream = new MemoryStream();
        using (var writer = new System.Text.Json.Utf8JsonWriter(stream))
        {
            JsonFileStore.Serialize(writer, value, value.GetType(), null);
        }

        using var document = System.Text.Json.JsonDocument.Parse(stream.ToArray());
        return JsonFileStore.Deserialize(document.RootElement, value.GetType(), null);
    }
}
