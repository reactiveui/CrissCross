// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Text;
using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using CrissCross.Reactive.WinUI.UI.Controls;
using CrissCross.Reactive.WinUI.UI.Extensions;
using CrissCross.Reactive.WinUI.UI.Hardware;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using AutoSuggestBox = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBox;
using AutoSuggestBoxQuerySubmittedEventArgs = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBoxQuerySubmittedEventArgs;
using AutoSuggestBoxSuggestionChosenEventArgs = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBoxSuggestionChosenEventArgs;
using AutoSuggestBoxTextChangedEventArgs = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestBoxTextChangedEventArgs;
using AutoSuggestionBoxTextChangeReason = CrissCross.Reactive.WinUI.UI.Controls.AutoSuggestionBoxTextChangeReason;
using Border = CrissCross.Reactive.WinUI.UI.Controls.Border;
using ContentDialog = CrissCross.Reactive.WinUI.UI.Controls.ContentDialog;
using ContentDialogResult = CrissCross.Reactive.WinUI.UI.Controls.ContentDialogResult;
using Frame = Microsoft.UI.Xaml.Controls.Frame;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI;
using CrissCross.WinUI.UI.Controls;
using CrissCross.WinUI.UI.Extensions;
using CrissCross.WinUI.UI.Hardware;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;
using AutoSuggestBox = CrissCross.WinUI.UI.Controls.AutoSuggestBox;
using AutoSuggestBoxQuerySubmittedEventArgs = CrissCross.WinUI.UI.Controls.AutoSuggestBoxQuerySubmittedEventArgs;
using AutoSuggestBoxSuggestionChosenEventArgs = CrissCross.WinUI.UI.Controls.AutoSuggestBoxSuggestionChosenEventArgs;
using AutoSuggestBoxTextChangedEventArgs = CrissCross.WinUI.UI.Controls.AutoSuggestBoxTextChangedEventArgs;
using AutoSuggestionBoxTextChangeReason = CrissCross.WinUI.UI.Controls.AutoSuggestionBoxTextChangeReason;
using Border = CrissCross.WinUI.UI.Controls.Border;
using ContentDialog = CrissCross.WinUI.UI.Controls.ContentDialog;
using ContentDialogResult = CrissCross.WinUI.UI.Controls.ContentDialogResult;
using Frame = Microsoft.UI.Xaml.Controls.Frame;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using System.Windows.Controls;
using System.Windows.Media;
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Extensions;
using CrissCross.Reactive.WPF.UI.Hardware;
using Frame = System.Windows.Controls.Frame;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using System.Windows.Controls;
using System.Windows.Media;
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Extensions;
using CrissCross.WPF.UI.Hardware;
using Frame = System.Windows.Controls.Frame;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>UriExtensions</c>.</summary>
public sealed class UriExtensionsPropertyTests
{
    /// <summary>Verifies appending and trimming path segments are opposites.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UriExtensions_AppendAndTrim()
    {
        var segment = Gen.String[Gen.Char['a', 'z'], 1, 5];
        Gen.Select(segment, segment, Drawn.Of).Sample(static (first, second) =>
        {
            var root = new Uri("https://host/base");
            var appended = root.Append($"/{first}", second);
            var relative = root.Append(new Uri($"/{first}", UriKind.Relative));
            return appended.AbsoluteUri == $"https://host/base/{first}/{second}"
                && relative.AbsoluteUri == $"https://host/base/{first}"
                && appended.EndsWith(second)
                && appended.TrimLastSegment().AbsoluteUri == $"https://host/base/{first}/"
                && new Uri("https://host").TrimLastSegment().AbsoluteUri == "https://host/";
        });
        await Task.CompletedTask;
    }
}
