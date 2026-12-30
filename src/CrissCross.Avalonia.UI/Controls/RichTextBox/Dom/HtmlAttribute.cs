// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>One attribute of an element.</summary>
/// <param name="name">The name.</param>
/// <param name="value">The value.</param>
internal sealed class HtmlAttribute(HtmlName name, string value)
{
    /// <summary>Gets the name.</summary>
    internal string Name => NameValue.Text;

    /// <summary>Gets or sets the shared name.</summary>
    internal HtmlName NameValue { get; set; } = name;

    /// <summary>Gets or sets the value.</summary>
    internal string Value { get; set; } = value;

    /// <summary>Makes another attribute with the same name and value.</summary>
    /// <returns>The copy.</returns>
    internal HtmlAttribute Copy() => new(NameValue, Value);
}
