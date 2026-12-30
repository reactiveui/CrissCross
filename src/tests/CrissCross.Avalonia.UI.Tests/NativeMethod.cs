// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The declaration of a method of a native interface.</summary>
/// <param name="Name">The name.</param>
/// <param name="Arguments">The number of arguments.</param>
/// <param name="Return">The marshalling of the returned value, or nothing.</param>
[System.Diagnostics.DebuggerDisplay("NativeMethod: {Name}")]
internal readonly record struct NativeMethod(string Name, int Arguments, string Return);
