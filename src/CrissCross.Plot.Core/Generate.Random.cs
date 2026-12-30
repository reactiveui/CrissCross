// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;

namespace CrissCross.Plot;

/// <content>The members that make random data.</content>
public static partial class Generate
{
    /// <summary>Returns a random walk beginning at the supplied offset.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double[] RandomWalk(int count) =>
        RandomWalk(count, 1, 0);

    /// <summary>Returns a random walk beginning at the supplied offset.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="mult">Amplitude or scale applied to generated values.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double[] RandomWalk(int count, double mult) =>
        RandomWalk(count, mult, 0);

    /// <summary>Returns a random walk beginning at the supplied offset.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="mult">Amplitude or scale applied to generated values.</param>
    /// <param name="offset">Value added to each generated sample.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double[] RandomWalk(int count, double mult, double offset) => RandomData.RandomWalk(count, mult, offset);

    /// <summary>Returns random values in the requested range.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static double[] RandomSample(int count) =>
        RandomSample(count, 0, 1);

    /// <summary>Returns random values in the requested range.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="min">Inclusive lower bound or starting value.</param>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static double[] RandomSample(int count, double min) =>
        RandomSample(count, min, 1);

    /// <summary>Returns random values in the requested range.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="min">Inclusive lower bound or starting value.</param>
    /// <param name="max">Exclusive upper bound or ending value, depending on the operation.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double[] RandomSample(int count, double min, double max) =>
        Draw(count, new CoordinateRange(min, max), static range => RandomData.RandomNumber(range.Value1, range.Value2));

    /// <summary>Returns ascending values with random spacing.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static double[] RandomAscending(int count) =>
        RandomAscending(count, 0, 1);

    /// <summary>Returns ascending values with random spacing.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="minDelta">Minimum random increment between values.</param>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static double[] RandomAscending(int count, double minDelta) =>
        RandomAscending(count, minDelta, 1);

    /// <summary>Returns ascending values with random spacing.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="minDelta">Minimum random increment between values.</param>
    /// <param name="maxDelta">Maximum random increment between values.</param>
    /// <returns>The generated array of values.</returns>
    public static double[] RandomAscending(int count, double minDelta, double maxDelta)
    {
        var values = RandomSample(count, minDelta, maxDelta);

        for (int i = 1; i < count; i++)
        {
            values[i] += values[i - 1];
        }

        return values;
    }

    /// <summary>Returns values sampled from the requested normal distribution.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static double[] RandomNormal(int count) =>
        RandomNormal(count, 0, 1);

    /// <summary>Returns values sampled from the requested normal distribution.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="mean">Mean of the normal distribution.</param>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static double[] RandomNormal(int count, double mean) =>
        RandomNormal(count, mean, 1);

    /// <summary>Returns values sampled from the requested normal distribution.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="mean">Mean of the normal distribution.</param>
    /// <param name="stdDev">Standard deviation of the normal distribution.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double[] RandomNormal(int count, double mean, double stdDev) =>
        Draw(count, new Spread(mean, stdDev), static spread => RandomData.RandomNormalNumber(spread.Mean, spread.Deviation));

    /// <summary>Returns a random integer within the requested exclusive upper bound.</summary>
    /// <param name="max">Exclusive upper bound or ending value, depending on the operation.</param>
    /// <returns>The generated integer.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int RandomInteger(int max) => RandomData.RandomInteger(max);

    /// <summary>Returns a random integer within the requested exclusive upper bound.</summary>
    /// <param name="min">Inclusive lower bound or starting value.</param>
    /// <param name="max">Exclusive upper bound or ending value, depending on the operation.</param>
    /// <returns>The generated integer.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int RandomInteger(int min, int max) => RandomData.RandomInteger(min, max);

    /// <summary>Returns random integers within the requested bounds.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="max">Exclusive upper bound or ending value, depending on the operation.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int[] RandomIntegers(int count, int max) =>
        Draw(count, max, RandomData.RandomInteger);

    /// <summary>Returns random integers within the requested bounds.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="min">Inclusive lower bound or starting value.</param>
    /// <param name="max">Exclusive upper bound or ending value, depending on the operation.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static int[] RandomIntegers(int count, int min, int max) =>
        Draw(count, new IndexRange(min, max), static range => RandomData.RandomInteger(range.Min, range.Max));

    /// <summary>Returns a random number within the requested bounds.</summary>
    /// <returns>The generated numeric value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double RandomNumber() => RandomData.RandomNumber(0, 1);

    /// <summary>Returns a random number within the requested bounds.</summary>
    /// <param name="max">Exclusive upper bound or ending value, depending on the operation.</param>
    /// <returns>The generated numeric value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double RandomNumber(double max) => RandomData.RandomNumber(0, max);

    /// <summary>Returns a random number within the requested bounds.</summary>
    /// <param name="min">Inclusive lower bound or starting value.</param>
    /// <param name="max">Exclusive upper bound or ending value, depending on the operation.</param>
    /// <returns>The generated numeric value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double RandomNumber(double min, double max) => RandomData.RandomNumber(min, max);

    /// <summary>Returns a random number from the requested normal distribution.</summary>
    /// <returns>The generated numeric value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double RandomNormalNumber() =>
        RandomNormalNumber(0, 1);

    /// <summary>Returns a random number from the requested normal distribution.</summary>
    /// <param name="mean">Mean of the normal distribution.</param>
    /// <returns>The generated numeric value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double RandomNormalNumber(double mean) =>
        RandomNormalNumber(mean, 1);

    /// <summary>Returns a random number from the requested normal distribution.</summary>
    /// <param name="mean">Mean of the normal distribution.</param>
    /// <param name="stdDev">Standard deviation of the normal distribution.</param>
    /// <returns>The generated numeric value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double RandomNormalNumber(double mean, double stdDev) => RandomData.RandomNormalNumber(mean, stdDev);

    /// <summary>Returns random numbers within the requested bounds.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="max">Exclusive upper bound or ending value, depending on the operation.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double[] RandomNumbers(int count, double max) => Generate.RandomSample(count, 0, max);

    /// <summary>Returns random numbers within the requested bounds.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="min">Inclusive lower bound or starting value.</param>
    /// <param name="max">Exclusive upper bound or ending value, depending on the operation.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static double[] RandomNumbers(int count, double min, double max) => Generate.RandomSample(count, min, max);

    /// <summary>Returns a random uppercase English letter.</summary>
    /// <returns>The generated char value.</returns>
    public static char RandomChar() => (char)('A' + RandomInteger(AlphabetLength));

    /// <summary>Returns a string of random uppercase English letters.</summary>
    /// <param name="length">Number of characters to generate.</param>
    /// <returns>The generated string value.</returns>
    public static string RandomString(int length)
    {
        var chars = new char[length];

        for (int i = 0; i < chars.Length; i++)
        {
            chars[i] = RandomChar();
        }

        return new(chars);
    }

    /// <summary>Returns a random rectangle within the scaled coordinate range.</summary>
    /// <returns>The generated CoordinateRect value.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static CoordinateRect RandomCoordinateRect() =>
        RandomCoordinateRect(1, 1, DefaultWidth, DefaultHeight);

    /// <summary>Returns a random rectangle within the scaled coordinate range.</summary>
    /// <param name="multiplierX">Scale applied to horizontal coordinates.</param>
    /// <returns>The generated CoordinateRect value.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static CoordinateRect RandomCoordinateRect(double multiplierX) =>
        RandomCoordinateRect(multiplierX, 1, DefaultWidth, DefaultHeight);

    /// <summary>Returns a random rectangle within the scaled coordinate range.</summary>
    /// <param name="multiplierX">Scale applied to horizontal coordinates.</param>
    /// <param name="multiplierY">Scale applied to vertical coordinates.</param>
    /// <returns>The generated CoordinateRect value.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static CoordinateRect RandomCoordinateRect(double multiplierX, double multiplierY) =>
        RandomCoordinateRect(multiplierX, multiplierY, DefaultWidth, DefaultHeight);

    /// <summary>Returns a random rectangle within the scaled coordinate range.</summary>
    /// <param name="multiplierX">Scale applied to horizontal coordinates.</param>
    /// <param name="multiplierY">Scale applied to vertical coordinates.</param>
    /// <param name="width">Number of columns or horizontal extent of the generated data.</param>
    /// <returns>The generated CoordinateRect value.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static CoordinateRect RandomCoordinateRect(double multiplierX, double multiplierY, double width) =>
        RandomCoordinateRect(multiplierX, multiplierY, width, DefaultHeight);

    /// <summary>Returns a random rectangle within the scaled coordinate range.</summary>
    /// <param name="multiplierX">Scale applied to horizontal coordinates.</param>
    /// <param name="multiplierY">Scale applied to vertical coordinates.</param>
    /// <param name="width">Number of columns or horizontal extent of the generated data.</param>
    /// <param name="height">Number of rows or vertical extent of the generated data.</param>
    /// <returns>The generated CoordinateRect value.</returns>
    public static CoordinateRect RandomCoordinateRect(double multiplierX, double multiplierY, double width, double height)
    {
        var center = RandomCoordinates(multiplierX, multiplierY);
        width *= RandomNumber(1, RandomScaleUpperBound);
        height *= RandomNumber(1, RandomScaleUpperBound);
        var x1 = center.X - (width / HalvingDivisor * multiplierX);
        var x2 = center.X + (width / HalvingDivisor * multiplierX);
        var y1 = center.Y - (height / HalvingDivisor * multiplierY);
        var y2 = center.Y + (height / HalvingDivisor * multiplierY);
        return new(x1, x2, y1, y2);
    }

    /// <summary>Returns a line between two random coordinates.</summary>
    /// <returns>The generated CoordinateLine value.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static CoordinateLine RandomCoordinateLine() =>
        RandomCoordinateLine(1, 1, 0, 0);

    /// <summary>Returns a line between two random coordinates.</summary>
    /// <param name="multiplierX">Scale applied to horizontal coordinates.</param>
    /// <returns>The generated CoordinateLine value.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static CoordinateLine RandomCoordinateLine(double multiplierX) =>
        RandomCoordinateLine(multiplierX, 1, 0, 0);

    /// <summary>Returns a line between two random coordinates.</summary>
    /// <param name="multiplierX">Scale applied to horizontal coordinates.</param>
    /// <param name="multiplierY">Scale applied to vertical coordinates.</param>
    /// <returns>The generated CoordinateLine value.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static CoordinateLine RandomCoordinateLine(double multiplierX, double multiplierY) =>
        RandomCoordinateLine(multiplierX, multiplierY, 0, 0);

    /// <summary>Returns a line between two random coordinates.</summary>
    /// <param name="multiplierX">Scale applied to horizontal coordinates.</param>
    /// <param name="multiplierY">Scale applied to vertical coordinates.</param>
    /// <param name="offsetX">Offset added to horizontal coordinates.</param>
    /// <returns>The generated CoordinateLine value.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static CoordinateLine RandomCoordinateLine(double multiplierX, double multiplierY, double offsetX) =>
        RandomCoordinateLine(multiplierX, multiplierY, offsetX, 0);

    /// <summary>Returns a line between two random coordinates.</summary>
    /// <param name="multiplierX">Scale applied to horizontal coordinates.</param>
    /// <param name="multiplierY">Scale applied to vertical coordinates.</param>
    /// <param name="offsetX">Offset added to horizontal coordinates.</param>
    /// <param name="offsetY">Offset added to vertical coordinates.</param>
    /// <returns>The generated CoordinateLine value.</returns>
    public static CoordinateLine RandomCoordinateLine(double multiplierX, double multiplierY, double offsetX, double offsetY)
    {
        var pt1 = RandomCoordinates(multiplierX, multiplierY, offsetX, offsetY);
        var pt2 = RandomCoordinates(multiplierX, multiplierY, offsetX, offsetY);
        return new(pt1, pt2);
    }

    /// <summary>Returns one or more randomly generated coordinates.</summary>
    /// <returns>The generated Coordinates value.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static Coordinates RandomCoordinates() =>
        RandomCoordinates(1D, 1, 0, 0);

    /// <summary>Returns one or more randomly generated coordinates.</summary>
    /// <param name="multiplierX">Scale applied to horizontal coordinates.</param>
    /// <returns>The generated Coordinates value.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static Coordinates RandomCoordinates(double multiplierX) =>
        RandomCoordinates(multiplierX, 1, 0, 0);

    /// <summary>Returns one or more randomly generated coordinates.</summary>
    /// <param name="multiplierX">Scale applied to horizontal coordinates.</param>
    /// <param name="multiplierY">Scale applied to vertical coordinates.</param>
    /// <returns>The generated Coordinates value.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static Coordinates RandomCoordinates(double multiplierX, double multiplierY) =>
        RandomCoordinates(multiplierX, multiplierY, 0, 0);

    /// <summary>Returns one or more randomly generated coordinates.</summary>
    /// <param name="multiplierX">Scale applied to horizontal coordinates.</param>
    /// <param name="multiplierY">Scale applied to vertical coordinates.</param>
    /// <param name="offsetX">Offset added to horizontal coordinates.</param>
    /// <returns>The generated Coordinates value.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static Coordinates RandomCoordinates(double multiplierX, double multiplierY, double offsetX) =>
        RandomCoordinates(multiplierX, multiplierY, offsetX, 0);

    /// <summary>Returns one or more randomly generated coordinates.</summary>
    /// <param name="multiplierX">Scale applied to horizontal coordinates.</param>
    /// <param name="multiplierY">Scale applied to vertical coordinates.</param>
    /// <param name="offsetX">Offset added to horizontal coordinates.</param>
    /// <param name="offsetY">Offset added to vertical coordinates.</param>
    /// <returns>The generated Coordinates value.</returns>
    public static Coordinates RandomCoordinates(double multiplierX, double multiplierY, double offsetX, double offsetY)
    {
        var x = (RandomData.RandomNumber() * multiplierX) + offsetX;
        var y = (RandomData.RandomNumber() * multiplierY) + offsetY;
        return new(x, y);
    }

    /// <summary>Returns one or more randomly generated coordinates.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static Coordinates[] RandomCoordinates(int count) =>
        RandomCoordinates(count, 1, 1, 0, 0);

    /// <summary>Returns one or more randomly generated coordinates.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="multiplierX">Scale applied to horizontal coordinates.</param>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static Coordinates[] RandomCoordinates(int count, double multiplierX) =>
        RandomCoordinates(count, multiplierX, 1, 0, 0);

    /// <summary>Returns one or more randomly generated coordinates.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="multiplierX">Scale applied to horizontal coordinates.</param>
    /// <param name="multiplierY">Scale applied to vertical coordinates.</param>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static Coordinates[] RandomCoordinates(int count, double multiplierX, double multiplierY) =>
        RandomCoordinates(count, multiplierX, multiplierY, 0, 0);

    /// <summary>Returns one or more randomly generated coordinates.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="multiplierX">Scale applied to horizontal coordinates.</param>
    /// <param name="multiplierY">Scale applied to vertical coordinates.</param>
    /// <param name="offsetX">Offset added to horizontal coordinates.</param>
    /// <returns>The generated array of values.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    public static Coordinates[] RandomCoordinates(int count, double multiplierX, double multiplierY, double offsetX) =>
        RandomCoordinates(count, multiplierX, multiplierY, offsetX, 0);

    /// <summary>Returns one or more randomly generated coordinates.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="multiplierX">Scale applied to horizontal coordinates.</param>
    /// <param name="multiplierY">Scale applied to vertical coordinates.</param>
    /// <param name="offsetX">Offset added to horizontal coordinates.</param>
    /// <param name="offsetY">Offset added to vertical coordinates.</param>
    /// <returns>The generated array of values.</returns>
    public static Coordinates[] RandomCoordinates(int count, double multiplierX, double multiplierY, double offsetX, double offsetY)
    {
        var cs = new Coordinates[count];

        for (int i = 0; i < count; i++)
        {
            cs[i] = RandomCoordinates(multiplierX, multiplierY, offsetX, offsetY);
        }

        return cs;
    }

    /// <summary>Returns a random coordinate within the supplied axis limits.</summary>
    /// <returns>The generated Coordinates value.</returns>
    public static Coordinates RandomLocation()
    {
        AxisLimits limits = new(0, 1, 0, 1);
        return RandomLocation(limits);
    }

    /// <summary>Returns a random coordinate within the supplied axis limits.</summary>
    /// <param name="limits">Axis limits containing the generated coordinate.</param>
    /// <returns>The generated Coordinates value.</returns>
    public static Coordinates RandomLocation(AxisLimits limits)
    {
        var x = (RandomData.RandomNumber() * limits.HorizontalSpan) + limits.Left;
        var y = (RandomData.RandomNumber() * limits.VerticalSpan) + limits.Bottom;
        return new(x, y);
    }

    /// <summary>Returns random coordinates within the unit range or supplied axis limits.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Coordinates[] RandomLocations(int count) =>
        Draw(count, 0, static _ => RandomCoordinates());

    /// <summary>Returns random coordinates within the unit range or supplied axis limits.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="limits">Axis limits containing the generated coordinate.</param>
    /// <returns>The generated array of values.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Coordinates[] RandomLocations(int count, AxisLimits limits) =>
        Draw(count, limits, RandomLocation);

    /// <summary>Returns a randomly generated OHLC sample, optionally assigned to the supplied date.</summary>
    /// <returns>The generated OHLC value.</returns>
    public static OHLC RandomOHLC()
    {
        var values = RandomData.RandomOHLCs(1);
        return values[0];
    }

    /// <summary>Returns a randomly generated OHLC sample, optionally assigned to the supplied date.</summary>
    /// <param name="date">Date assigned to the generated sample.</param>
    /// <returns>The generated OHLC value.</returns>
    public static OHLC RandomOHLC(DateTimeOffset date) => RandomOHLC() with { DateTime = date };

    /// <summary>Returns randomly generated OHLC samples.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <returns>The generated list of samples.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static List<OHLC> RandomOHLCs(int count) => RandomData.RandomOHLCs(count);

    /// <summary>Returns randomly generated OHLC samples.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="startDate">Date of the first generated sample.</param>
    /// <returns>The generated list of samples.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static List<OHLC> RandomOHLCs(int count, DateTimeOffset startDate) => RandomData.RandomOHLCs(count, startDate);

    /// <summary>Returns a box plot summary of randomly sampled values at the supplied position.</summary>
    /// <param name="position">Horizontal position assigned to the generated box.</param>
    /// <returns>The generated Box value.</returns>
    public static Box RandomBox(double position)
    {
        const int n = 50;
        var mean = RandomData.RandomNumber(BoxDistributionMaximum);
        var stdDev = RandomData.RandomNumber(BoxDistributionMaximum);

        var values = Generate.RandomNormal(n, mean, stdDev);
        Array.Sort(values);
        var min = values[0];
        var q1 = values[n / QuartileDivisor];
        var median = values[n / HalvingDivisor];
        var q3 = values[UpperQuartileMultiplier * n / QuartileDivisor];
        var max = values[n - 1];

        return new Box { Position = position, WhiskerMin = min, BoxMin = q1, BoxMiddle = median, BoxMax = q3, WhiskerMax = max, };
    }

    /// <summary>Returns a randomly selected hue.</summary>
    /// <returns>The generated Color value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Color RandomHue() => Color.RandomHue();

    /// <summary>Returns a randomly generated color, optionally limited by a channel maximum.</summary>
    /// <returns>The generated Color value.</returns>
    public static Color RandomColor()
    {
        var r = RandomData.RandomByte();
        var g = RandomData.RandomByte();
        var b = RandomData.RandomByte();
        return new(r, g, b);
    }

    /// <summary>Returns a randomly generated color, optionally limited by a channel maximum.</summary>
    /// <param name="max">Exclusive upper bound or ending value, depending on the operation.</param>
    /// <returns>The generated Color value.</returns>
    public static Color RandomColor(byte max)
    {
        var r = (byte)RandomData.RandomInteger(max);
        var g = (byte)RandomData.RandomInteger(max);
        var b = (byte)RandomData.RandomInteger(max);
        return new(r, g, b);
    }

    /// <summary>Returns a randomly generated color, optionally limited by a channel maximum.</summary>
    /// <param name="colormap">Colormap used to convert a random value to a color.</param>
    /// <returns>The generated Color value.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Color RandomColor(IColormap colormap) => colormap.GetColor(RandomData.RandomNumber());

    /// <summary>Returns colors sampled from the supplied colormap.</summary>
    /// <param name="count">Number of values to generate.</param>
    /// <param name="colormap">Colormap used to convert a random value to a color.</param>
    /// <returns>The generated array of values.</returns>
    public static Color[] RandomColors(int count, IColormap colormap)
    {
        var samples = RandomSample(count);
        var colors = new Color[count];
        for (int i = 0; i < count; i++)
        {
            colors[i] = colormap.GetColor(samples[i]);
        }

        return colors;
    }

    /// <summary>Returns a randomly selected marker shape.</summary>
    /// <returns>The generated MarkerShape value.</returns>
    public static MarkerShape RandomMarkerShape()
    {
        var markerShapes = GetMarkerShapes();

        var i = RandomInteger(markerShapes.Length);
        return markerShapes[i];
    }

    /// <summary>Returns a randomly selected marker shape that is not line-only.</summary>
    /// <returns>The generated MarkerShape value.</returns>
    public static MarkerShape RandomFilledMarkerShape()
    {
        var allMarkerShapes = GetMarkerShapes();
        List<MarkerShape> filledMarkerShapes = new();
        foreach (var markerShape in allMarkerShapes)
        {
            if (!markerShape.IsLineOnly())
            {
                filledMarkerShapes.Add(markerShape);
            }
        }

        var markerShapes = filledMarkerShapes.ToArray();

        var i = RandomInteger(markerShapes.Length);
        return markerShapes[i];
    }

    /// <summary>Returns a line between two random locations.</summary>
    /// <returns>The generated CoordinateLine value.</returns>
    public static CoordinateLine RandomLine() => new(RandomLocation(), RandomLocation());

    /// <summary>Returns a randomly selected line pattern.</summary>
    /// <returns>The generated LinePattern value.</returns>
    public static LinePattern RandomLinePattern()
    {
        var linePatterns = LinePattern.GetAllPatterns();
        var i = RandomInteger(linePatterns.Length);
        return linePatterns[i];
    }

    /// <summary>Makes a row of values, drawing each in turn.</summary>
    /// <typeparam name="TValue">The kind of value.</typeparam>
    /// <typeparam name="TState">What a draw needs.</typeparam>
    /// <param name="count">The number of values.</param>
    /// <param name="state">The limits or settings each draw reads.</param>
    /// <param name="next">Draws one value.</param>
    /// <returns>The values.</returns>
    internal static TValue[] Draw<TValue, TState>(int count, TState state, Func<TState, TValue> next)
    {
        ArgumentOutOfRangeExceptionHelper.ThrowIfNegative(count);
        var values = new TValue[count];
        for (int i = 0; i < count; i++)
        {
            values[i] = next(state);
        }

        return values;
    }

    /// <summary>The middle and spread of normal values.</summary>
    /// <param name="Mean">The mean.</param>
    /// <param name="Deviation">The standard deviation.</param>
    private readonly record struct Spread(double Mean, double Deviation);
}
