// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text.Json.Serialization;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Describes <see cref="SubjectLayout"/> to the serializer without reflection.</summary>
[JsonSerializable(typeof(SubjectLayout))]
internal sealed partial class SubjectJsonContext : JsonSerializerContext;
