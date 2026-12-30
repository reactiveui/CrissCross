// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
#if REACTIVE_SHIM
using ModelMemberConverter = CrissCross.Reactive.WinUI.UI.Converters.ModelMemberConverter;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ModelMemberConverter = CrissCross.WinUI.UI.Converters.ModelMemberConverter;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>ModelMemberConverter</c>.</summary>
public sealed partial class ModelMemberConverterPropertyTests
{
    /// <summary>A known member of a model is read from it, and anything else is unset.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Convert_ReadsTheNamedMember() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ModelMemberConverter(),
            Gen.Select(Gen.String[Gen.Char.AlphaNumeric, 1, 8], Gen.Bool, Drawn.Of),
            static (converter, input) =>
            {
                var (name, known) = input;
                var model = new FilterDescriptor("key", name, FilterEditorKind.Text);
                var read = converter.Convert(model, typeof(object), known ? "DisplayName" : "Missing", string.Empty);
                return known ? Equals(read, name) : ReferenceEquals(read, DependencyProperty.UnsetValue);
            })).IsTrue();
}
