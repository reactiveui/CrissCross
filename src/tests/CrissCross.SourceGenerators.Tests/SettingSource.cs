// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.SourceGenerators.Tests;

/// <summary>A setting to write: its type, and the source of its default if it declares one.</summary>
/// <param name="Type">The property type.</param>
/// <param name="Default">The source of the default, or <see langword="null"/>.</param>
internal readonly record struct SettingSource(string Type, string? Default);
