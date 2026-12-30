// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>What <c>SettingsButtonIconIsCog</c> and the tests like it compare: icon, name and has geometry.</summary>
/// <param name="Icon">The icon.</param>
/// <param name="Name">The name.</param>
/// <param name="HasGeometry">The has geometry.</param>
[System.Diagnostics.DebuggerDisplay("IconNameAndHasGeometry: {ToString(),nq}")]
internal readonly record struct IconNameAndHasGeometry(string Icon, string Name, bool HasGeometry);
