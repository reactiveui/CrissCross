// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Xml.Linq;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A section that has been written.</summary>
/// <param name="Id">The identifier in the HTML, or an empty string.</param>
/// <param name="Properties">The section properties.</param>
internal readonly record struct DocxSection(string Id, XElement Properties);
