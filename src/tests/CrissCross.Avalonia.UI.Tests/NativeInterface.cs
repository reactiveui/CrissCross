// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The declaration of a native interface.</summary>
/// <param name="Identifier">The identifier.</param>
/// <param name="Methods">The methods in order.</param>
[System.Diagnostics.DebuggerDisplay("NativeInterface: {Identifier}")]
internal readonly record struct NativeInterface(string Identifier, List<NativeMethod> Methods);
