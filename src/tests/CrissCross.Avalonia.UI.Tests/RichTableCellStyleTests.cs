// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="RichTableCellStyle"/>.</summary>
public sealed class RichTableCellStyleTests
{
    /// <summary>Checks each declaration changes its own part, in capitals or small letters.</summary>
    /// <param name="style">The style attribute.</param>
    /// <param name="expected">The thickness, color, padding and alignment.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("border:1px solid red", "1,1,1,1|Red||Top")]
    [Arguments("border-left:1px", "1,0,0,0|||Top")]
    [Arguments("border-top:1px", "0,1,0,0|||Top")]
    [Arguments("border-right:1px", "0,0,1,0|||Top")]
    [Arguments("border-bottom:1px", "0,0,0,1|||Top")]
    [Arguments("BORDER-WIDTH:2px", "2,2,2,2|||Top")]
    [Arguments("border-width:1px 2px 3px 4px", "4,1,2,3|||Top")]
    [Arguments("border-style:none", "0,0,0,0|||Top")]
    [Arguments("border-color:red", "|Red||Top")]
    [Arguments("padding:3px", "||3,3,3,3|Top")]
    [Arguments("vertical-align:middle", "|||Center")]
    [Arguments("vertical-align:bottom", "|||Bottom")]
    public async Task Declaration_ChangesItsPart(string style, string expected) => await Assert.That(Describe(style)).IsEqualTo(expected);

    /// <summary>Checks a declaration that says nothing about these parts is left out.</summary>
    /// <param name="style">The style attribute.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("")]
    [Arguments("border-style:solid")]
    [Arguments("border-color:nothing")]
    [Arguments("color:red")]
    [Arguments("position:fixed")]
    [Arguments("direction:rtl")]
    [Arguments("a-name-that-is-longer-than-any-the-editor-knows:1px")]
    public async Task OtherDeclaration_ChangesNothing(string style) => await Assert.That(Describe(style)).IsEqualTo("|||Top");

    /// <summary>Checks a name that differs in one letter from a known name changes nothing.</summary>
    /// <param name="name">The known name.</param>
    /// <param name="value">A value the known name takes.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("border", "1px")]
    [Arguments("border-left", "1px")]
    [Arguments("border-top", "1px")]
    [Arguments("border-right", "1px")]
    [Arguments("border-bottom", "1px")]
    [Arguments("border-width", "1px")]
    [Arguments("border-style", "none")]
    [Arguments("border-color", "red")]
    [Arguments("padding", "1px")]
    [Arguments("vertical-align", "middle")]
    public async Task MisspelledDeclaration_ChangesNothing(string name, string value)
    {
        for (var index = 0; index < name.Length; index++)
        {
            // One letter sorts before some of the letters that tell the names apart, and one sorts after them all.
            foreach (var wrong in "qz")
            {
                await Assert.That(Describe($"{name[..index]}{wrong}{name[(index + 1)..]}:{value}")).IsEqualTo("|||Top");
            }
        }
    }

    /// <summary>Reads a style and writes its parts.</summary>
    /// <param name="style">The style attribute.</param>
    /// <returns>The parts.</returns>
    private static string Describe(string style)
    {
        var document = HtmlDocumentParser.Parse($"<table><tr><td style=\"{style}\">a</td></tr></table>");
        var read = RichTableCellStyle.Read(document.FindFirst(new HtmlMatch("td"))!);
        return string.Create(CultureInfo.InvariantCulture, $"{read.BorderThickness}|{(read.BorderBrush as ISolidColorBrush)?.Color}|{read.Padding}|{read.Alignment}");
    }
}
