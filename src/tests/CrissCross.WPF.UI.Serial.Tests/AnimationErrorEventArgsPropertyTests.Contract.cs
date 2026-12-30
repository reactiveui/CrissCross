// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Animations;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Converters;
using CrissCross.Reactive.WPF.UI.Designer;
using CrissCross.Reactive.WPF.UI.Hardware;
using CsCheck;
using Button = System.Windows.Controls.Button;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Animations;
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Converters;
using CrissCross.WPF.UI.Designer;
using CrissCross.WPF.UI.Hardware;
using CsCheck;
using Button = System.Windows.Controls.Button;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>AnimationErrorEventArgs</c>.</summary>
public sealed class AnimationErrorEventArgsPropertyTests
{
    /// <summary>Verifies the event data keeps its arguments.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EventData_KeepsItsArguments()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int, Gen.Bool, Gen.Bool, Gen.Enum<ContentDialogResult>(), Gen.Enum<AnimationErrorKind>(), Drawn.Of).Sample(
                static (progress, clicked, result, dialogResult, kind) =>
                {
                    var source = new Button();
                    var routed = Button.ClickEvent;
                    var error = new InvalidOperationException("boom");
                    var download = new DownloadProgressEventArgs(source, progress);
                    var failed = new AnimationErrorEventArgs(source, error, kind);
                    var checkedResult = new CheckBoxResultEventArgs(clicked, result);
                    var click = new ContentDialogButtonClickEventArgs(routed, source) { Button = ContentDialogButton.Close };
                    var closed = new ContentDialogClosedEventArgs(routed, source) { Result = dialogResult };
                    var closing = new ContentDialogClosingEventArgs(routed, source) { Result = dialogResult, Cancel = clicked };
                    return download.Progress == progress && ReferenceEquals(download.Source, source)
                        && ReferenceEquals(failed.Exception, error) && failed.Kind == kind
                        && checkedResult.UserClicked == clicked && checkedResult.Checked == result
                        && click.RoutedEvent == routed && closed.Result == dialogResult
                        && closing.Result == dialogResult && closing.Cancel == clicked;
                },
                iter: 30,
                threads: 1);
            return true;
        }
    }
}
