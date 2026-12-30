// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Net;
using System.Text.Json.Serialization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using CrissCross.SettingsStorage;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Storage;
#else
namespace CrissCross.Avalonia.UI.Storage;
#endif

/// <summary>Source generated serialization of the value types <see cref="JsonFileStore"/> always allows, for use without reflection.</summary>
[JsonSourceGenerationOptions(Converters = [typeof(IPAddressJsonConverter)])]
[JsonSerializable(typeof(bool))]
[JsonSerializable(typeof(char))]
[JsonSerializable(typeof(byte))]
[JsonSerializable(typeof(sbyte))]
[JsonSerializable(typeof(short))]
[JsonSerializable(typeof(ushort))]
[JsonSerializable(typeof(int))]
[JsonSerializable(typeof(uint))]
[JsonSerializable(typeof(long))]
[JsonSerializable(typeof(ulong))]
[JsonSerializable(typeof(float))]
[JsonSerializable(typeof(double))]
[JsonSerializable(typeof(decimal))]
[JsonSerializable(typeof(string))]
[JsonSerializable(typeof(DateTime))]
[JsonSerializable(typeof(DateTimeOffset))]
[JsonSerializable(typeof(DateOnly))]
[JsonSerializable(typeof(TimeOnly))]
[JsonSerializable(typeof(TimeSpan))]
[JsonSerializable(typeof(Guid))]
[JsonSerializable(typeof(Uri))]
[JsonSerializable(typeof(Version))]
[JsonSerializable(typeof(IPAddress))]
[JsonSerializable(typeof(Point))]
[JsonSerializable(typeof(Size))]
[JsonSerializable(typeof(Rect))]
[JsonSerializable(typeof(Thickness))]
[JsonSerializable(typeof(PixelPoint))]
[JsonSerializable(typeof(PixelSize))]
[JsonSerializable(typeof(GridLength))]
[JsonSerializable(typeof(WindowState))]
[JsonSerializable(typeof(CornerRadius))]
[JsonSerializable(typeof(Color))]
internal sealed partial class StoredValueContext : JsonSerializerContext;
