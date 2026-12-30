// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Core.Tests;

/// <summary>One value of each simple kind, to set on whatever takes it.</summary>
/// <param name="Whole">A whole number, which also picks a member of an enumeration.</param>
/// <param name="Part">A fraction added to make a number that is not whole.</param>
/// <param name="Flag">A yes or no.</param>
/// <param name="Text">A text.</param>
/// <param name="Argb">A color.</param>
internal readonly record struct SettingValues(int Whole, float Part, bool Flag, string Text, uint Argb);
