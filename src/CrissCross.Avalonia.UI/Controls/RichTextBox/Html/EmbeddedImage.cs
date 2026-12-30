// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A local image as it is embedded in pasted markup. The default value stands for an image that was not read.</summary>
/// <param name="DataUri">The data URI, or null.</param>
/// <param name="Bytes">The size of the file.</param>
internal readonly record struct EmbeddedImage(string? DataUri, long Bytes);
