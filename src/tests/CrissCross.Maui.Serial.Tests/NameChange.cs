// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Maui.Tests;

/// <summary>One change to the name of a shell.</summary>
/// <param name="Change">The change.</param>
/// <param name="UseHostName">Whether to rename through the host name.</param>
[System.Diagnostics.DebuggerDisplay("NameChange: {Change}")]
internal readonly record struct NameChange(int Change, bool UseHostName);
