// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Tests;

/// <summary>One thing to do to a host, with what a navigation would use.</summary>
/// <param name="Step">The step.</param>
/// <param name="Other">Whether a navigation uses the second view model type.</param>
/// <param name="Contract">The contract.</param>
/// <param name="Parameter">The parameter.</param>
[System.Diagnostics.DebuggerDisplay("HostRequest: {Step}")]
internal readonly record struct HostRequest(ViewModelRoutedViewHostModel.Step Step, bool Other, string? Contract, string? Parameter);
