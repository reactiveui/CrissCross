// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the members of <c>AnimationErrorEventArgs</c>.</summary>
public sealed class AnimationErrorEventArgsPropertyTests
{
    /// <summary>Verifies each property reads its argument, and handling is what was last set.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Source_AndHandled_FollowTheArgumentsAndTheLastSetting() =>
        await Assert.That(static () => Gen.Select(
                Gen.Int,
                Gen.Enum<AnimationErrorKind>(),
                Gen.Bool.Array,
                static (source, kind, handled) => new SourceKindAndHandling(source, kind, handled))
            .Sample(static input =>
            {
                object source = input.Source;
                var error = new InvalidOperationException();
                var made = new AnimationErrorEventArgs(source, error, input.Kind);
                var startsUnhandled = !made.Handled;
                var follows = Array.TrueForAll(input.Handled, value =>
                {
                    made.Handled = value;
                    return made.Handled == value;
                });
                return startsUnhandled
                    && follows
                    && ReferenceEquals(made.Source, source)
                    && ReferenceEquals(made.Exception, error)
                    && made.Kind == input.Kind;
            })).ThrowsNothing();

    /// <summary>The arguments and the values of handled that are set in turn.</summary>
    /// <param name="Source">The source.</param>
    /// <param name="Kind">The kind of the error.</param>
    /// <param name="Handled">The values set.</param>
    private readonly record struct SourceKindAndHandling(int Source, AnimationErrorKind Kind, bool[] Handled);
}
