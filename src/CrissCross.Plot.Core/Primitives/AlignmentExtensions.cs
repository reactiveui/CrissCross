// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>Provides extension operations for <see cref="Alignment"/> values.</summary>
public static class AlignmentExtensions
{
    /// <summary>The fraction used for centered alignment.</summary>
    private const float CenterFraction = 0.5F;

    /// <summary>The error message used for unsupported alignment values.</summary>
    private const string UnsupportedAlignmentMessage = "Unsupported alignment.";

    /// <summary>Gets the mutable alignment lookup, indexed by row (upper to lower) then column (left to right).</summary>
    public static RectangularGrid<Alignment> AlignmentMatrix { get; } = new(
    [
        [Alignment.UpperLeft, Alignment.UpperCenter, Alignment.UpperRight],
        [Alignment.MiddleLeft, Alignment.MiddleCenter, Alignment.MiddleRight],
        [Alignment.LowerLeft, Alignment.LowerCenter, Alignment.LowerRight],
    ]);

    /// <summary>Adds edge checks and conversions to <see cref="Alignment"/> values.</summary>
    /// <param name="alignment">The alignment value to examine.</param>
    extension(Alignment alignment)
    {
        /// <summary>Checks whether the alignment is on the upper edge.</summary>
        /// <returns><see langword="true"/> for upper left, upper center and upper right; otherwise, <see langword="false"/>.</returns>
        public bool IsUpperEdge() => alignment is Alignment.UpperLeft or Alignment.UpperCenter or Alignment.UpperRight;

        /// <summary>Checks whether the alignment is on the lower edge.</summary>
        /// <returns><see langword="true"/> for lower left, lower center and lower right; otherwise, <see langword="false"/>.</returns>
        public bool IsLowerEdge() => alignment is Alignment.LowerLeft or Alignment.LowerCenter or Alignment.LowerRight;

        /// <summary>Checks whether the alignment is on the left edge.</summary>
        /// <returns><see langword="true"/> for upper left, middle left and lower left; otherwise, <see langword="false"/>.</returns>
        public bool IsLeftEdge() => alignment is Alignment.UpperLeft or Alignment.MiddleLeft or Alignment.LowerLeft;

        /// <summary>Checks whether the alignment is on the right edge.</summary>
        /// <returns><see langword="true"/> for upper right, middle right and lower right; otherwise, <see langword="false"/>.</returns>
        public bool IsRightEdge() => alignment is Alignment.UpperRight or Alignment.MiddleRight or Alignment.LowerRight;

        /// <summary>Gets the horizontal fraction represented by the alignment.</summary>
        /// <returns>Zero for the left edge, one half for the center, or one for the right edge.</returns>
        /// <exception cref="ArgumentOutOfRangeException">The alignment is not a supported value.</exception>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public float HorizontalFraction() => alignment.EdgeFraction(alignment.IsLeftEdge(), alignment.IsRightEdge());

        /// <summary>Gets the vertical fraction represented by the alignment.</summary>
        /// <returns>One for the upper edge, one half for the middle, or zero for the lower edge.</returns>
        /// <exception cref="ArgumentOutOfRangeException">The alignment is not a supported value.</exception>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public float VerticalFraction() => alignment.EdgeFraction(alignment.IsLowerEdge(), alignment.IsUpperEdge());

        /// <summary>Converts the horizontal part of the alignment to a SkiaSharp text alignment.</summary>
        /// <returns>Left, center or right text alignment. The vertical part is ignored.</returns>
        /// <exception cref="ArgumentOutOfRangeException">The alignment is not a supported value.</exception>
        public SKTextAlign ToSKTextAlign() => alignment switch
        {
            Alignment.UpperLeft or Alignment.MiddleLeft or Alignment.LowerLeft => SKTextAlign.Left,
            Alignment.UpperCenter or Alignment.MiddleCenter or Alignment.LowerCenter => SKTextAlign.Center,
            Alignment.UpperRight or Alignment.MiddleRight or Alignment.LowerRight => SKTextAlign.Right,
            _ => throw new ArgumentOutOfRangeException(nameof(alignment), alignment, UnsupportedAlignmentMessage),
        };

        /// <summary>Gets how far along one direction the alignment sits.</summary>
        /// <param name="isStart">Whether it is on the edge the direction starts at.</param>
        /// <param name="isEnd">Whether it is on the edge the direction ends at.</param>
        /// <returns>Zero at the start, one at the end, and one half between them.</returns>
        /// <exception cref="ArgumentOutOfRangeException">The alignment is not a supported value.</exception>
        internal float EdgeFraction(bool isStart, bool isEnd)
        {
            if (isStart)
            {
                return 0;
            }

            if (isEnd)
            {
                return 1;
            }

            // A value on neither edge is in the middle only when it is one of the nine.
            return alignment is <= Alignment.LowerRight and >= Alignment.UpperLeft
                ? CenterFraction
                : throw new ArgumentOutOfRangeException(nameof(alignment), alignment, UnsupportedAlignmentMessage);
        }
    }
}
