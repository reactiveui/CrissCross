// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>A view a surface was asked to show.</summary>
/// <param name="View">The view.</param>
/// <param name="Type">The kind of navigation.</param>
[System.Diagnostics.DebuggerDisplay("ShownView: {Type}")]
internal readonly record struct ShownView(IViewFor View, NavigationType Type);
