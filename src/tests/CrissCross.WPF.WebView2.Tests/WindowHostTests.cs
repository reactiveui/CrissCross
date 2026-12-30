// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>Tests where the public <see cref="WindowHost{T}"/> type is found.</summary>
public sealed class WindowHostTests
{
    /// <summary>Verifies apps that look for the window host in the browser assembly are sent to the WPF assembly.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WindowHost_LookedUpInTheWebViewAssembly_IsForwardedToTheWpfAssembly()
    {
        var host = typeof(WindowHost<>);
        var webView = typeof(WebView2Wpf).Assembly;

        await Assert.That(host.Assembly).IsEqualTo(typeof(NavigationWebView).Assembly);
        await Assert.That(webView.GetForwardedTypes()).Contains(host);
        await Assert.That(webView.GetType(host.FullName!)).IsEqualTo(host);
    }

    /// <summary>Verifies no public type is defined by both assemblies.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PublicTypes_OfTheWebViewAssembly_AreNotAlsoDefinedByTheWpfAssembly()
    {
        // A type that both assemblies defined would be ambiguous here, so this would not compile.
        Type[] browserTypes = [typeof(WebView2Wpf)];

        foreach (var type in browserTypes)
        {
            await Assert.That(type.Assembly).IsNotEqualTo(typeof(NavigationWebView).Assembly);
        }
    }
}
