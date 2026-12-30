// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The picture carried by an image element.</summary>
/// <param name="Mime">The media type.</param>
/// <param name="Extension">The file extension.</param>
/// <param name="Bytes">The picture.</param>
internal readonly record struct DocxImagePayload(string Mime, string Extension, byte[] Bytes);
