// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The rules for drawings and formulas.</summary>
internal sealed partial class HtmlTreeBuilder
{
    /// <summary>The element names of drawings that have capitals in them.</summary>
    private const string SvgElementNames = "altGlyph altGlyphDef altGlyphItem animateColor animateMotion animateTransform clipPath feBlend feColorMatrix "
        + "feComponentTransfer feComposite feConvolveMatrix feDiffuseLighting feDisplacementMap feDistantLight feDropShadow feFlood feFuncA feFuncB feFuncG feFuncR "
        + "feGaussianBlur feImage feMerge feMergeNode feMorphology feOffset fePointLight feSpecularLighting feSpotLight feTile feTurbulence foreignObject glyphRef "
        + "linearGradient radialGradient textPath";

    /// <summary>The attribute names of drawings that have capitals in them.</summary>
    private const string SvgAttributeNames = "attributeName attributeType baseFrequency baseProfile calcMode clipPathUnits diffuseConstant edgeMode filterUnits "
        + "glyphRef gradientTransform gradientUnits kernelMatrix kernelUnitLength keyPoints keySplines keyTimes lengthAdjust limitingConeAngle markerHeight markerUnits "
        + "markerWidth maskContentUnits maskUnits numOctaves pathLength patternContentUnits patternTransform patternUnits pointsAtX pointsAtY pointsAtZ preserveAlpha "
        + "preserveAspectRatio primitiveUnits refX refY repeatCount repeatDur requiredExtensions requiredFeatures specularConstant specularExponent spreadMethod "
        + "startOffset stdDeviation stitchTiles surfaceScale systemLanguage tableValues targetX targetY textLength viewBox viewTarget xChannelSelector yChannelSelector "
        + "zoomAndPan";

    /// <summary>The start tags of HTML that end a drawing or formula, besides the headings.</summary>
    private static readonly HtmlTagSet LeavesForeignContent = new(
        HtmlTag.B,
        HtmlTag.Big,
        HtmlTag.Blockquote,
        HtmlTag.Body,
        HtmlTag.Br,
        HtmlTag.Center,
        HtmlTag.Code,
        HtmlTag.Dd,
        HtmlTag.Div,
        HtmlTag.Dl,
        HtmlTag.Dt,
        HtmlTag.Em,
        HtmlTag.Embed,
        HtmlTag.Head,
        HtmlTag.Hr,
        HtmlTag.I,
        HtmlTag.Img,
        HtmlTag.Li,
        HtmlTag.Listing,
        HtmlTag.Menu,
        HtmlTag.Meta,
        HtmlTag.Nobr,
        HtmlTag.Ol,
        HtmlTag.P,
        HtmlTag.Pre,
        HtmlTag.Ruby,
        HtmlTag.S,
        HtmlTag.Small,
        HtmlTag.Span,
        HtmlTag.Strong,
        HtmlTag.Strike,
        HtmlTag.Sub,
        HtmlTag.Sup,
        HtmlTag.Table,
        HtmlTag.Tt,
        HtmlTag.U,
        HtmlTag.Ul,
        HtmlTag.Var);

    /// <summary>The element names of drawings, by their lower case form.</summary>
    private static readonly Dictionary<string, HtmlName> SvgElements = ByLowerCase(SvgElementNames);

    /// <summary>The attribute names of drawings, by their lower case form.</summary>
    private static readonly Dictionary<string, HtmlName> SvgAttributes = ByLowerCase(SvgAttributeNames);

    /// <summary>Makes a lookup of names by their lower case form.</summary>
    /// <param name="names">The names, separated by spaces.</param>
    /// <returns>The lookup.</returns>
    private static Dictionary<string, HtmlName> ByLowerCase(string names)
    {
        var lookup = new Dictionary<string, HtmlName>(StringComparer.OrdinalIgnoreCase);
        foreach (var name in names.Split(' '))
        {
            lookup.Add(name, HtmlName.Get(name));
        }

        return lookup;
    }

    /// <summary>Gives the attributes of a tag in a drawing or formula the capitals they have there.</summary>
    /// <param name="attributes">The attributes.</param>
    /// <param name="space">The namespace.</param>
    private static void AdjustAttributes(List<HtmlAttribute>? attributes, HtmlNamespaceKind space)
    {
        if (attributes is null)
        {
            return;
        }

        foreach (var attribute in attributes)
        {
            if (space == HtmlNamespaceKind.Svg)
            {
                if (SvgAttributes.TryGetValue(attribute.Name, out var name))
                {
                    attribute.NameValue = name;
                }
            }
            else if (attribute.Name == "definitionurl")
            {
                attribute.NameValue = HtmlName.Get("definitionURL");
            }
        }
    }

    /// <summary>Determines whether a font tag says how to draw text, which only HTML does.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    private static bool HasFontAttribute(HtmlToken token) =>
        token.GetAttribute("color") is not null || token.GetAttribute("face") is not null || token.GetAttribute("size") is not null;

    /// <summary>Determines whether a tag ends a drawing or formula.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="true"/> when it does.</returns>
    private static bool BreaksOut(HtmlToken token)
    {
        var tag = token.Tag;
        if (token.Kind == HtmlTokenKind.EndTag)
        {
            return tag is HtmlTag.Br or HtmlTag.P;
        }

        return tag == HtmlTag.Font ? HasFontAttribute(token) : HtmlElementGroups.IsHeading(tag) || LeavesForeignContent.Contains(tag);
    }

    /// <summary>Puts an element of a drawing or formula, which a slash at the end of the tag closes at once.</summary>
    /// <param name="token">The token.</param>
    /// <param name="space">The namespace.</param>
    private void InsertForeign(HtmlToken token, HtmlNamespaceKind space)
    {
        LimitDepth();
        var name = token.Name;
        if (space == HtmlNamespaceKind.Svg && SvgElements.TryGetValue(name.Text, out var adjusted))
        {
            name = adjusted;
        }

        AdjustAttributes(token.Attributes, space);
        var element = _nodes.Document.CreateElement(name, space, token.TakeAttributes());
        element.SourceIndex = token.SourceIndex;
        InsertNode(element);
        if (token.IsSelfClosing)
        {
            Pop();
        }
    }

    /// <summary>Handles a tag in a drawing or formula.</summary>
    /// <param name="token">The token.</param>
    /// <returns><see langword="false"/> to handle it again.</returns>
    private bool ProcessForeign(HtmlToken token)
    {
        if (BreaksOut(token))
        {
            while (_open.Count > 1 && CurrentNode.Namespace != HtmlNamespaceKind.Html
                && !HtmlElementGroups.IsTextIntegrationPoint(CurrentNode) && !HtmlElementGroups.IsHtmlIntegrationPoint(CurrentNode))
            {
                Pop();
            }

            // A fragment read inside a drawing has nothing to close, and the tag is read by the usual rules.
            while (!ProcessByMode(token, _state.Mode))
            {
                // The token is handled again in the mode the last rule moved to.
            }

            return true;
        }

        if (token.Kind == HtmlTokenKind.StartTag)
        {
            InsertForeign(token, AdjustedCurrentNode.Namespace);
            return true;
        }

        CloseForeign(token);
        return true;
    }

    /// <summary>Handles an end tag in a drawing or formula.</summary>
    /// <param name="token">The token.</param>
    private void CloseForeign(HtmlToken token)
    {
        for (var index = _open.Count - 1; index > 0; index--)
        {
            var node = _open[index];
            if (index < _open.Count - 1 && node.Namespace == HtmlNamespaceKind.Html)
            {
                break;
            }

            if (string.Equals(node.LocalName, token.Name.Text, StringComparison.OrdinalIgnoreCase))
            {
                _open.RemoveRange(index, _open.Count - index);
                return;
            }

            if (_open[index - 1].Namespace == HtmlNamespaceKind.Html)
            {
                break;
            }
        }

        while (!ProcessByMode(token, _state.Mode))
        {
            // The token is handled again in the mode the last rule moved to.
        }
    }
}
