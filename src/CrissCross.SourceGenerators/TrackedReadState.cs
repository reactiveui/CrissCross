// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.SourceGenerators;

/// <summary>What has been found while a type is read.</summary>
/// <param name="ReadId">The expression that reads the identifier, or null when no property is marked as one.</param>
internal readonly record struct TrackedReadState(string? ReadId);
