// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>A registration or lookup drawn for the registry properties.</summary>
/// <param name="OtherModel">Whether to use the second view model type.</param>
/// <param name="OtherView">Whether to use the second view type.</param>
/// <param name="Contract">The contract.</param>
[System.Diagnostics.DebuggerDisplay("RegistrationChoice: {OtherModel} {OtherView} {Contract}")]
internal readonly record struct RegistrationChoice(bool OtherModel, bool OtherView, string? Contract);
