// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Xml.Linq;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The key under which the children of an element are indexed.</summary>
/// <param name="Parent">The parent.</param>
/// <param name="Name">The name of the children.</param>
internal readonly record struct DocxChildKey(XElement Parent, XName Name);
