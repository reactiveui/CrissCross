// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Interactivity;

/// <summary>Which response has the input to itself.</summary>
/// <param name="Primary">The response, or nothing.</param>
internal readonly record struct UserInputState(IUserActionResponse? Primary);
