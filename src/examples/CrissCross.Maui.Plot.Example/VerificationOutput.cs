// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Plot.Example;

/// <summary>Where a verification run saves its output, or why its arguments are wrong.</summary>
/// <param name="Directory">The requested output directory, if one was asked for.</param>
/// <param name="Error">The argument error, if there is one.</param>
internal readonly record struct VerificationOutput(string? Directory, string? Error);
