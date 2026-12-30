// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.ControlRules;

/// <summary>A rating as BBCode shows it.</summary>
/// <param name="Stars">The filled and empty stars with the number.</param>
/// <param name="Description">A sentence that describes the rating.</param>
internal readonly record struct BbCodeRating(string Stars, string Description);
