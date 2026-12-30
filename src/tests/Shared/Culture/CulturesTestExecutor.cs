// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using TUnit.Core;
using TUnit.Core.Interfaces;

namespace CrissCross.Testing;

/// <summary>
/// Runs the body of a test once per culture, through the executor the test already had. Each run installs
/// <see cref="CultureInfo.CurrentCulture"/> and <see cref="CultureInfo.CurrentUICulture"/> on the thread the body
/// runs on, and restores them afterwards. The name of each culture is written to the test output, so the last one
/// written is the culture a failed test ran under.
/// </summary>
/// <param name="inner">The executor of the test, or <see langword="null"/> when it has none.</param>
/// <param name="names">The culture names.</param>
internal sealed class CulturesTestExecutor(ITestExecutor? inner, IReadOnlyList<string> names) : ITestExecutor
{
    /// <inheritdoc/>
    public async ValueTask ExecuteTest(TestContext context, Func<ValueTask> action)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(action);
        foreach (var name in names)
        {
            var culture = InNativeCalendar(CultureInfo.GetCultureInfo(name));
            context.Output.WriteLine($"Culture: {(name.Length == 0 ? "invariant" : name)}");
            if (inner is null)
            {
                await RunUnder(culture, action);
            }
            else
            {
                await inner.ExecuteTest(context, () => RunUnder(culture, action));
            }
        }
    }

    /// <summary>
    /// Gives a culture the calendar its country uses where one system makes that the default and another only offers
    /// it, so a test meets the same calendar on every system.
    /// </summary>
    /// <param name="culture">The culture as the system describes it.</param>
    /// <returns>A copy using the calendar of the country, or the culture itself.</returns>
    private static CultureInfo InNativeCalendar(CultureInfo culture)
    {
        foreach (var calendar in culture.OptionalCalendars)
        {
            if ((calendar is not UmAlQuraCalendar || culture.Name != "ar-SA") && (calendar is not ThaiBuddhistCalendar || culture.Name != "th-TH"))
            {
                continue;
            }

            var native = (CultureInfo)culture.Clone();
            native.DateTimeFormat.Calendar = calendar;
            return native;
        }

        return culture;
    }

    /// <summary>Runs an action with a culture installed on the current thread and its asynchronous flow.</summary>
    /// <param name="culture">The culture.</param>
    /// <param name="action">The action.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    private static async ValueTask RunUnder(CultureInfo culture, Func<ValueTask> action)
    {
        var previous = CultureInfo.CurrentCulture;
        var previousUi = CultureInfo.CurrentUICulture;
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;
        try
        {
            await action();
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
            CultureInfo.CurrentUICulture = previousUi;
        }
    }
}
