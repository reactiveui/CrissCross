// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>Generators and run sizes shared by the property tests.</summary>
internal static class TestGenerators
{
    /// <summary>The number of random samples for properties that build forms.</summary>
    internal const long FormIterations = 100;

    /// <summary>The number of random samples for properties that build hosts.</summary>
    internal const long HostIterations = 200;

    /// <summary>Generates host names, including blank ones.</summary>
    internal static readonly Gen<string?> Names = Gen.OneOf(
        Gen.Const((string?)null),
        Gen.OneOf(string.Empty, " ", "\t"),
        Gen.String[Gen.Char.AlphaNumeric, 1, 12].Select(static x => (string?)x));

    /// <summary>Generates optional view contracts.</summary>
    internal static readonly Gen<string?> Contracts = Gen.OneOf(
        Gen.Const((string?)null),
        Gen.String[Gen.Char.AlphaNumeric, 1, 8].Select(static x => (string?)x));
}
