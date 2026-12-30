// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>A view to create for the handler lifetime property.</summary>
/// <param name="Kept">Whether the test keeps hold of the view.</param>
/// <param name="Kinds">The handlers the view registers, as bit flags.</param>
[System.Diagnostics.DebuggerDisplay("HandlerSpecification: {Kept} {Kinds}")]
internal readonly record struct HandlerSpecification(bool Kept, int Kinds);
