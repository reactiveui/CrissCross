// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.AutoScalers;

/// <summary>The margins of a scaler and where it finds default axes.</summary>
/// <param name="Left">The left margin, as a fraction of the horizontal data span.</param>
/// <param name="Right">The right margin, as a fraction of the horizontal data span.</param>
/// <param name="Bottom">The bottom margin, as a fraction of the vertical data span.</param>
/// <param name="Top">The top margin, as a fraction of the vertical data span.</param>
/// <param name="DefaultAxes">The axes of the plot the scaler was taken from, or nothing.</param>
internal readonly record struct FractionalAutoScalerState(double Left, double Right, double Bottom, double Top, AxisManager? DefaultAxes);
