// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text.Json.Serialization;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Source generated serialization of the settings types an application might have.</summary>
[JsonSerializable(typeof(JsonFileStorePropertyTests.Pair))]
[JsonSerializable(typeof(JsonFileStorePropertyTests.Recorded))]
[JsonSerializable(typeof(DayOfWeek))]
[JsonSerializable(typeof(int[]))]
[JsonSerializable(typeof(Uri[]))]
[JsonSerializable(typeof(List<int>))]
[JsonSerializable(typeof(List<string>))]
[JsonSerializable(typeof(List<JsonFileStorePropertyTests.Recorded>))]
internal sealed partial class StoreSettingsContext : JsonSerializerContext;
