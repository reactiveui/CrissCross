// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text.Json.Serialization;
using Windows.Foundation;
using Windows.UI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Storage;
#else
namespace CrissCross.WinUI.UI.Storage;
#endif

/// <summary>Describes the simple values of a settings file, so that they need no reflection.</summary>
[JsonSerializable(typeof(bool))]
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
[JsonSerializable(typeof(char))]
[JsonSerializable(typeof(string))]
[JsonSerializable(typeof(DateTime))]
[JsonSerializable(typeof(DateTimeOffset))]
[JsonSerializable(typeof(TimeSpan))]
[JsonSerializable(typeof(Guid))]
[JsonSerializable(typeof(Uri))]
[JsonSerializable(typeof(Version))]
[JsonSerializable(typeof(IPAddress))]
[JsonSerializable(typeof(Point))]
[JsonSerializable(typeof(Size))]
[JsonSerializable(typeof(Rect))]
[JsonSerializable(typeof(Color))]
[JsonSerializable(typeof(Thickness))]
[JsonSerializable(typeof(CornerRadius))]
[JsonSerializable(typeof(GridLength))]
[JsonSerializable(typeof(Duration))]
internal sealed partial class SimpleValueJsonContext : JsonSerializerContext;
