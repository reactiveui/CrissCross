// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Tests of the plot controls when their template has no drawing element.</summary>
public sealed partial class WpfPlotTests
{
    /// <summary>Verifies the software control with an empty template says it has no drawing element.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WpfPlot_WithAnEmptyTemplate_HasNoDrawingElement()
    {
        WpfPlot plot = new() { Template = new(typeof(WpfPlot)) };
        _ = plot.ApplyTemplate();
        plot.OnApplyTemplate();
        plot.Refresh();

        var refused = Refused(() => _ = ((IWpfPlot)plot).Surface);

        await Assert.That(refused).IsTrue();
    }

    /// <summary>Verifies the OpenGL control with an empty template has no context and no drawing element.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task WpfPlotGL_WithAnEmptyTemplate_HasNoContext()
    {
        WpfPlotGL plot = new() { Template = new(typeof(WpfPlotGL)) };
        _ = plot.ApplyTemplate();
        plot.Refresh();

        var (refused, hasContext) = new WpfPlotGLWithAnEmptyTemplateHasNoContextObservation(Refused(() => _ = ((IWpfPlot)plot).Surface), plot.GRContext is not null);

        using (Assert.Multiple())
        {
            await Assert.That(refused).IsTrue();
            await Assert.That(hasContext).IsFalse();
        }
    }

    /// <summary>Verifies the OpenGL control gives the element it has, and refuses when it has none.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RequireElement_GivesTheElementOrRefuses()
    {
        System.Windows.Controls.Border element = new();

        var (given, refused) = new RequireElementGivesTheElementOrRefusesObservation(
            ReferenceEquals(WpfPlotGL.RequireElement(element), element),
            Refused(static () => _ = WpfPlotGL.RequireElement(null)));

        using (Assert.Multiple())
        {
            await Assert.That(given).IsTrue();
            await Assert.That(refused).IsTrue();
        }
    }

    /// <summary>Says whether reading the drawing element is refused.</summary>
    /// <param name="read">Reads the element.</param>
    /// <returns>True if it was refused.</returns>
    private static bool Refused(Action read)
    {
        try
        {
            read();
            return false;
        }
        catch (InvalidOperationException)
        {
            return true;
        }
    }
}
