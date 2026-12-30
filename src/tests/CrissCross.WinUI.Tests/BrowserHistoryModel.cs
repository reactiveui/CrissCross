// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.Tests;
#else
namespace CrissCross.WinUI.Tests;
#endif

/// <summary>Drives a browser while keeping a plain list of the pages it should hold.</summary>
internal sealed class BrowserHistoryModel
{
    /// <summary>The pages visited, oldest first.</summary>
    private readonly List<int> _pages = [];

    /// <summary>The browser under test.</summary>
    private readonly NavigationWebView _browser;

    /// <summary>The position of the current page, or -1 before the first load.</summary>
    private int _current = -1;

    /// <summary>Initializes a new instance of the <see cref="BrowserHistoryModel"/> class.</summary>
    /// <param name="browser">The browser.</param>
    private BrowserHistoryModel(NavigationWebView browser) => _browser = browser;

    /// <summary>Gets a value indicating whether there is an earlier page.</summary>
    private bool HasPrevious => _current > 0;

    /// <summary>Gets a value indicating whether there is a later page.</summary>
    private bool HasNext => _current >= 0 && _current < _pages.Count - 1;

    /// <summary>Runs a sequence, comparing the browser with the list after each step.</summary>
    /// <param name="browser">A browser with the pages attached and no history.</param>
    /// <param name="steps">The operations, and which other page to load.</param>
    /// <returns>Whether the browser agreed. A state that never agrees fails with a time-out.</returns>
    internal static async Task<bool> Matches(NavigationWebView browser, BrowserMove[] steps)
    {
        var model = new BrowserHistoryModel(browser);
        foreach (var (step, page) in steps)
        {
            await model.Apply(step, page);
            await NativeWait.Until(model.Agrees);
        }

        return true;
    }

    /// <summary>Compares the browser with the list.</summary>
    /// <returns>Whether they agree.</returns>
    private bool Agrees() =>
        _browser.CanGoBack == HasPrevious
        && _browser.CanGoForward == HasNext
        && (_current < 0 || _browser.Source == BrowserPages.Address(_pages[_current]));

    /// <summary>Applies one operation to the browser and the list.</summary>
    /// <param name="step">The operation.</param>
    /// <param name="page">Which other page to load.</param>
    /// <returns>The asynchronous operation.</returns>
    private async Task Apply(BrowserStep step, int page)
    {
        switch (step)
        {
            case BrowserStep.Load:
            {
                await Load(page);
                break;
            }

            case BrowserStep.Back when HasPrevious:
            {
                await BrowserPages.Navigate(_browser, _browser.GoBack);
                _current--;
                break;
            }

            case BrowserStep.Back:
            {
                _browser.GoBack();
                break;
            }

            case BrowserStep.Forward when HasNext:
            {
                await BrowserPages.Navigate(_browser, _browser.GoForward);
                _current++;
                break;
            }

            case BrowserStep.Forward:
            {
                _browser.GoForward();
                break;
            }

            default:
            {
                if (_current >= 0)
                {
                    await BrowserPages.Navigate(_browser, _browser.Reload);
                }

                break;
            }
        }
    }

    /// <summary>Sets the address to a page other than the current one, which drops any later pages.</summary>
    /// <param name="page">Which other page.</param>
    /// <returns>The asynchronous navigation.</returns>
    private async Task Load(int page)
    {
        var target = _current < 0 ? page : (_pages[_current] + 1 + page) % BrowserPages.Count;
        await BrowserPages.Navigate(_browser, () => _browser.Source = BrowserPages.Address(target));
        _pages.RemoveRange(_current + 1, _pages.Count - _current - 1);
        _pages.Add(target);
        _current++;
    }
}
