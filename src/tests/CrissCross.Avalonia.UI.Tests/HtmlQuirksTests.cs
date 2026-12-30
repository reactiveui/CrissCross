// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="HtmlQuirks"/>.</summary>
public sealed class HtmlQuirksTests
{
    /// <summary>Checks the identifiers of document types.</summary>
    /// <param name="identifiers">The text after the name.</param>
    /// <param name="expected">Whether the document is in quirks mode.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments("", false)]
    [Arguments("bogus", true)]
    [Arguments("PUBLIC", true)]
    [Arguments("PUBLIC x", true)]
    [Arguments("PUBLIC 'x", true)]
    [Arguments("PUBLIC 'x'", false)]
    [Arguments("public \"-//W3C//DTD XHTML 1.0 Strict//EN\" \"http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd\"", false)]
    [Arguments("PUBLIC 'html'", true)]
    [Arguments("PUBLIC '-//W3O//DTD W3 HTML Strict 3.0//EN//'", true)]
    [Arguments("PUBLIC '-/W3C/DTD HTML 4.0 Transitional/EN'", true)]
    [Arguments("PUBLIC '-//IETF//DTD HTML//EN'", true)]
    [Arguments("PUBLIC '-//W3C//DTD HTML 4.01 Transitional//EN'", true)]
    [Arguments("PUBLIC '-//W3C//DTD HTML 4.01 Transitional//EN' 'http://www.w3.org/TR/html4/loose.dtd'", false)]
    [Arguments("SYSTEM 'about:legacy-compat'", false)]
    [Arguments("SYSTEM 'http://www.ibm.com/data/dtd/v11/ibmxhtml1-transitional.dtd'", true)]
    public async Task IsQuirks_ReadsTheIdentifiers(string identifiers, bool expected) =>
        await Assert.That(HtmlQuirks.IsQuirks(identifiers)).IsEqualTo(expected);
}
