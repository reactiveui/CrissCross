// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;

namespace CrissCross.WPF.WebView2.Test;

/// <summary>Shows sample links and opens the selected link inside a WebView2 control.</summary>
[System.Diagnostics.DebuggerDisplay("MainWindow: {_clickedXTimes}")]
public partial class MainWindow : Window
{
    /// <summary>Counts how many sample navigation buttons have been clicked.</summary>
    private int _clickedXTimes;

    /// <summary>Initializes a new instance of the <see cref="MainWindow"/> class.</summary>
    public MainWindow() => InitializeComponent();

    /// <summary>Handles the Windows 10 end of support sample link click.</summary>
    /// <param name="sender">The event source.</param>
    /// <param name="e">The event data.</param>
    private void Windows10EndOfSupport_Click(object sender, RoutedEventArgs e)
    {
        Greeting.Text = $"Hello CrissCross {_clickedXTimes}";
        _clickedXTimes++;
        WebView2Wpf.Source = new(
            "https://support.microsoft.com/en-us/windows/deployment/updates-lifecycle/"
                + "windows-10-support-has-ended-on-october-14-2025");
    }

    /// <summary>Handles the Windows 11 requirements sample link click.</summary>
    /// <param name="sender">The event source.</param>
    /// <param name="e">The event data.</param>
    private void Windows11Specifications_Click(object sender, RoutedEventArgs e)
    {
        Greeting.Text = $"Hello CrissCross {_clickedXTimes}";
        _clickedXTimes++;
        WebView2Wpf.Source = new("https://www.microsoft.com/en-us/windows/windows-11-specifications");
    }

    /// <summary>Handles the Windows 10 sample link click.</summary>
    /// <param name="sender">The event source.</param>
    /// <param name="e">The event data.</param>
    private void Windows10_Click(object sender, RoutedEventArgs e)
    {
        Greeting.Text = $"Hello CrissCross {_clickedXTimes}";
        _clickedXTimes++;
        WebView2Wpf.Source = new("https://www.microsoft.com/en-gb/software-download/windows10");
    }

    /// <summary>Handles the ReactiveUI sample link click.</summary>
    /// <param name="sender">The event source.</param>
    /// <param name="e">The event data.</param>
    private void ReactiveUI_Click(object sender, RoutedEventArgs e)
    {
        Greeting.Text = $"Hello CrissCross {_clickedXTimes}";
        _clickedXTimes++;
        WebView2Wpf.Source = new("https://www.reactiveui.net/");
    }
}
