// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Net;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Storage;
#else
using CrissCross.WPF.UI.Storage;
#endif
using DataGridLength = System.Windows.Controls.DataGridLength;
using DataGridLengthUnitType = System.Windows.Controls.DataGridLengthUnitType;
using Size = System.Windows.Size;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>JsonFileStore</c>.</summary>
public sealed partial class JsonFileStorePropertyTests
{
    /// <summary>The number of values of each kind tried.</summary>
    private const int Values = 40;

    /// <summary>The largest weight a font may have.</summary>
    private const int HeaviestWeight = 999;

    /// <summary>The stretches a font may have.</summary>
    private const int WidestStretch = 9;

    /// <summary>The name the value is saved under.</summary>
    private const string KeyForJsonFileStoreValue = "value";

    /// <summary>The names of font families.</summary>
    private static readonly string[] Families = ["Arial", "Segoe UI", "Consolas", "Times New Roman"];

    /// <summary>Any double, including the ones that are not numbers.</summary>
    private static readonly Gen<double> Any = Gen.OneOf(
        Gen.Double,
        Gen.Const(double.NaN),
        Gen.Const(double.PositiveInfinity),
        Gen.Const(double.NegativeInfinity));

    /// <summary>Any length, which is not negative.</summary>
    private static readonly Gen<double> Length = Gen.OneOf(Gen.Double[0, 1E9], Gen.Const(double.PositiveInfinity), Gen.Const(0D));

    /// <summary>A number that may be a size in a grid.</summary>
    private static readonly Gen<double> GridValue = Gen.Double[0, 1E6];

    /// <summary>Verifies whole numbers.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WholeNumbers_AreRead()
    {
        Keeps(Gen.Bool);
        Keeps(Gen.Byte);
        Keeps(Gen.SByte);
        Keeps(Gen.Short);
        Keeps(Gen.UShort);
        Keeps(Gen.Int);
        Keeps(Gen.UInt);
        Keeps(Gen.Long);
        Keeps(Gen.ULong);
        await Task.CompletedTask;
    }

    /// <summary>Verifies fractions, including those that are not numbers.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Fractions_AreRead()
    {
        Keeps(Any);
        Keeps(Any.Select(static value => (float)value));
        Keeps(Gen.Decimal);
        await Task.CompletedTask;
    }

    /// <summary>Verifies text, times, identifiers and addresses.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PlainValues_AreRead()
    {
        var letters = Gen.Char.Where(static value => !char.IsSurrogate(value));
        Keeps(letters);
        Keeps(Gen.String[letters]);
        Keeps(Gen.DateTime);
        Keeps(Gen.DateTimeOffset);
        Keeps(Gen.TimeSpan);
        Keeps(Gen.Guid);
        Keeps(Gen.Int[0, HeaviestWeight].Select(static number => new Uri($"https://host/{number}")));
        Keeps(Gen.Int[0, HeaviestWeight].Select(static number => new Uri($"relative/{number}", UriKind.Relative)));
        Keeps(Gen.Select(Gen.Int[0, HeaviestWeight], Gen.Int[0, HeaviestWeight], Drawn.Of).Select(static (major, minor) => new Version(major, minor)));
        Keeps(Gen.UInt.Select(static number => new IPAddress(number)));
        Keeps(Gen.OneOf(Gen.Const(IPAddress.Loopback), Gen.Const(IPAddress.Any), Gen.Const(IPAddress.IPv6Loopback), Gen.Const(IPAddress.Broadcast)));
        Keeps(Gen.Enum<WindowState>());
        await Task.CompletedTask;
    }

    /// <summary>Verifies places, sizes and areas, including the empty ones.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Geometry_IsRead()
    {
        Keeps(Gen.Select(Any, Any, Drawn.Of).Select(static (x, y) => new Point(x, y)));
        Keeps(Gen.Select(Any, Any, Drawn.Of).Select(static (x, y) => new Vector(x, y)));
        Keeps(Gen.OneOf(Gen.Const(Size.Empty), Gen.Select(Length, Length, Drawn.Of).Select(static (width, height) => new Size(width, height))));
        Keeps(Gen.OneOf(Gen.Const(Rect.Empty), Gen.Select(Any, Any, Length, Length, Drawn.Of).Select(static (x, y, width, height) => new Rect(x, y, width, height))));
        Keeps(Gen.Select(Gen.Int, Gen.Int, Gen.Int, Gen.Int, Drawn.Of).Select(static (x, y, width, height) => new Int32Rect(x, y, width, height)));
        Keeps(Gen.Select(Gen.Double, Gen.Double, Gen.Double, Gen.Double, Gen.Double, Gen.Double, Drawn.Of)
            .Select(static (a, b, c, d, e, f) => new Matrix(a, b, c, d, e, f)));
        await Task.CompletedTask;
    }

    /// <summary>Verifies the values that lay out elements.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LayoutValues_AreRead()
    {
        Keeps(Gen.Select(Any, Any, Any, Any, Drawn.Of).Select(static (left, top, right, bottom) => new Thickness(left, top, right, bottom)));
        Keeps(Gen.Select(Any, Any, Any, Any, Drawn.Of).Select(static (a, b, c, d) => new CornerRadius(a, b, c, d)));
        Keeps(Gen.OneOf(
            Gen.Const(GridLength.Auto),
            GridValue.Select(static value => new GridLength(value)),
            GridValue.Select(static value => new GridLength(value, GridUnitType.Star))));
        Keeps(Gen.OneOf(
            Gen.Const(DataGridLength.Auto),
            Gen.Const(DataGridLength.SizeToCells),
            Gen.Const(DataGridLength.SizeToHeader),
            GridValue.Select(static value => new DataGridLength(value)),
            GridValue.Select(static value => new DataGridLength(value, DataGridLengthUnitType.Star)),
            Gen.Select(GridValue, GridValue, GridValue, Drawn.Of).Select(static (value, desired, shown) =>
                new DataGridLength(value, DataGridLengthUnitType.Pixel, desired, shown))));
        Keeps(Gen.OneOf(
            Gen.Const(Duration.Automatic),
            Gen.Const(Duration.Forever),
            Gen.Long[0, int.MaxValue].Select(static ticks => new Duration(TimeSpan.FromTicks(ticks)))));
        Keeps(Gen.OneOf(
            Gen.Const(KeyTime.Uniform),
            Gen.Const(KeyTime.Paced),
            Gen.Double[0, 1].Select(KeyTime.FromPercent),
            Gen.Long[0, int.MaxValue].Select(static ticks => KeyTime.FromTimeSpan(TimeSpan.FromTicks(ticks)))));
        await Task.CompletedTask;
    }

    /// <summary>Verifies colors and fonts.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ColorsAndFonts_AreRead()
    {
        Keeps(Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Gen.Byte, Drawn.Of).Select(Color.FromArgb));
        Keeps(Gen.Select(Gen.Float[0, 1], Gen.Float[0, 1], Gen.Float[0, 1], Gen.Float[0, 1], Drawn.Of).Select(Color.FromScRgb));
        Keeps(Gen.Int[1, HeaviestWeight].Select(FontWeight.FromOpenTypeWeight));
        Keeps(Gen.Int[1, WidestStretch].Select(FontStretch.FromOpenTypeStretch));
        Keeps(Gen.OneOf(Gen.Const(FontStyles.Normal), Gen.Const(FontStyles.Italic), Gen.Const(FontStyles.Oblique)));
        Keeps(Gen.Int[0, Families.Length - 1].Select(static index => new FontFamily(Families[index])));
        await Task.CompletedTask;
    }

    /// <summary>Saves generated values and reads each with a new store.</summary>
    /// <typeparam name="T">The kind of value.</typeparam>
    /// <param name="values">The values.</param>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static void Keeps<T>(Gen<T> values)
        where T : notnull =>
        values.Sample(
            static value =>
            {
                var folder = Path.Combine(Path.GetTempPath(), $"crisscross{Guid.NewGuid():N}");
                try
                {
                    new JsonFileStore(folder).SetData(KeyForJsonFileStoreValue, new Dictionary<string, object?> { [KeyForJsonFileStoreValue] = value });
                    var reader = new JsonFileStore(folder);
                    reader.AllowType(typeof(T));
                    return reader.GetData(KeyForJsonFileStoreValue).TryGetValue(KeyForJsonFileStoreValue, out var read) && read is T typed && EqualityComparer<T>.Default.Equals(typed, value);
                }
                finally
                {
                    if (Directory.Exists(folder))
                    {
                        Directory.Delete(folder, true);
                    }
                }
            },
            iter: Values,
            print: static value => $"{typeof(T).Name} {value}");
}
