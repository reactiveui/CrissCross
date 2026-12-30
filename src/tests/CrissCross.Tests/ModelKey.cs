// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>The key the registry holds a view model registration under.</summary>
/// <param name="OtherModel">Whether it is the second view model type.</param>
/// <param name="Contract">The contract, or empty when there is none.</param>
[System.Diagnostics.DebuggerDisplay("ModelKey: {OtherModel} {Contract}")]
internal readonly record struct ModelKey(bool OtherModel, string Contract);
