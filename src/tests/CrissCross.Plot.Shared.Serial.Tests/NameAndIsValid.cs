// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Plot.Shared.Tests;

/// <summary>What <c>FollowsModel</c> and the tests like it compare: name and is valid.</summary>
/// <param name="Name">The name.</param>
/// <param name="IsValid">The is valid.</param>
[System.Diagnostics.DebuggerDisplay("NameAndIsValid: {ToString(),nq}")]
internal readonly record struct NameAndIsValid(int Name, bool IsValid);
