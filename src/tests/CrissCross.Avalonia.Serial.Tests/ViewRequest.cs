// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.Tests;

/// <summary>A navigation that needs a view locator.</summary>
/// <param name="Step">The way of asking.</param>
/// <param name="Contract">The contract.</param>
/// <param name="Parameter">The parameter.</param>
[System.Diagnostics.DebuggerDisplay("ViewRequest: {Step}")]
internal readonly record struct ViewRequest(ViewModelRoutedViewHostModel.Step Step, string? Contract, string? Parameter);
