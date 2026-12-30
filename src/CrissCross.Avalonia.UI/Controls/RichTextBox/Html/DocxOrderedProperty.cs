// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Xml.Linq;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A property element with where the schema puts it.</summary>
/// <param name="Element">The element.</param>
/// <param name="Rank">Its place in the schema.</param>
/// <param name="Index">Its place before sorting.</param>
internal readonly record struct DocxOrderedProperty(XElement Element, int Rank, int Index);
