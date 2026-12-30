// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>What <c>SettingsButtonIconIsCog</c> and the tests like it compare: icon and name.</summary>
/// <param name="Icon">The icon.</param>
/// <param name="Name">The name.</param>
[System.Diagnostics.DebuggerDisplay("IconAndName: {ToString(),nq}")]
internal readonly record struct IconAndName(string Icon, string? Name);
