using CK.Core;

namespace CK.Mail.SharedLayout;

/// <summary>
/// The configuration model of the "MailBranding" feature: the branding of the mails of a local party (see
/// <see cref="MailBrandingFeatureDriver"/>). A party that doesn't declare the feature gets these defaults: empty values
/// (no logo, neutral colors, a blank footer) and a dark header band.
/// <code>
/// "Local": {
///   "MailBranding": {
///     "LogoUrl": "/logos/brand-white.png",
///     "BrandName": "Acme",
///     "PrimaryColor": "#009a9c"
///   }
/// }
/// </code>
/// </summary>
[ConfigurationModel]
public sealed class MailBrandingConfiguration : IConfigurationModel
{
    /// <summary>
    /// Gets the URL of the logo displayed in the header: absolute (<c>https://cdn.example/logo.png</c>) or relative to the
    /// client application of the mail (<c>/logos/brand-white.png</c>). Empty: no logo.
    /// </summary>
    public string LogoUrl { get; init; } = string.Empty;

    /// <summary>
    /// Gets the alternate text of the logo and the company name displayed in the footer.
    /// </summary>
    public string BrandName { get; init; } = string.Empty;

    /// <summary>
    /// Gets the primary color (hex, e.g. <c>#009a9c</c>): the background of the call to action button and the color of
    /// the links.
    /// </summary>
    public string PrimaryColor { get; init; } = string.Empty;

    /// <summary>
    /// Gets the color of the call to action button under the mouse (hex).
    /// </summary>
    public string PrimaryColorHover { get; init; } = string.Empty;

    /// <summary>
    /// Gets the background color of the header band (hex). Defaults to <c>#1a1c20</c> (a dark slate): a header with no
    /// configuration is not transparent. A dark color suits a white logo, a light color a dark logo.
    /// </summary>
    public string HeaderBackgroundColor { get; init; } = "#1a1c20";

    /// <summary>
    /// Gets the company address line displayed in the footer.
    /// </summary>
    public string FooterAddress { get; init; } = string.Empty;

    /// <summary>
    /// Gets the company phone number displayed in the footer.
    /// </summary>
    public string FooterPhone { get; init; } = string.Empty;

    /// <summary>
    /// Gets the company e-mail displayed in the footer (a <c>mailto:</c> link).
    /// </summary>
    public string FooterEmail { get; init; } = string.Empty;
}
