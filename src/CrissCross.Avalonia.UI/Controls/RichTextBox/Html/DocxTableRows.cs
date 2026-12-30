// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Xml.Linq;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The rows of a Word table that is being read.</summary>
/// <param name="Rows">All the rows.</param>
/// <param name="Covered">The grid positions that merged cells cover.</param>
internal readonly record struct DocxTableRows(List<XElement> Rows, HashSet<TableGridPosition> Covered);
