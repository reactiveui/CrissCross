// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Windows;
using System.Windows.Markup;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Examples of loading the style of a button from its dictionary.</summary>
public sealed class EmbeddedButtonStyleTests
{
    /// <summary>A name that no style has.</summary>
    private const string Name = "Missing";

    /// <summary>A dictionary that cannot be read gives no style.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Load_WhenTheDictionaryCannotBeRead_GivesNothing()
    {
        await Assert.That(EmbeddedButtonStyle.Load(Name, static _ => throw new IOException())).IsNull();
        await Assert.That(EmbeddedButtonStyle.Load(Name, static _ => throw new XamlParseException())).IsNull();
    }

    /// <summary>The style is found by the short name of its target type.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Find_MatchesTheTargetTypeName()
    {
        Style style = new(typeof(Button));
        ResourceDictionary dictionary = new() { { "text", new Style() }, { typeof(Button), style } };
        await Assert.That(ReferenceEquals(EmbeddedButtonStyle.Find(dictionary, nameof(Button)), style)
            && EmbeddedButtonStyle.Find(dictionary, Name) is null).IsTrue();
    }
}
