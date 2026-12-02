# CK.Mail.SharedLayout

The e-mails of an application share one layout: a header with the logo, the body, a footer with the company
information. The layout is branded per local party: the root and each tenant domain send their mails with their own
logo, colors and footer ("MailBranding" is a feature of the local parties only, `LocalOnly = true`: a remote never has it).

## The layout

[`MailSharedLayoutPackage`](MailSharedLayoutPackage.cs) declares the Fluid templates of
this assembly: `_DefaultMailLayout` (`Res/Templates/_DefaultMailLayout.{en,fr}.liquid`). A mailer renders its body
template, then `_DefaultMailLayout` with:

- `bodyHtml`: the rendered body;
- `clientUrl`: the URL of the client application of the mail;
- `logoUrl`: the URL of the logo (or `cid:...` for an inline logo);
- `branding`: the [`IMailBranding`](IMailBranding.cs) values (`{{ branding.primaryColor }}`...). The mailers also give
  it to the body render, so a call to action button can use the brand colors.

The mailers of CK.UserManagement.UserInvitation (`UserManagementMailer`) and CK.UserProfile.UserPassword.Lost
(`PasswordLostMailer`) use it.

## The "MailBranding" feature

The opt-in "MailBranding" party feature ([`MailBrandingFeatureDriver`](MailBrandingFeatureDriver.cs)) is the branding
of a local party. Its model is [`MailBrandingConfiguration`](MailBrandingConfiguration.cs): `LogoUrl`, `BrandName`,
`PrimaryColor`, `PrimaryColorHover`, `HeaderBackgroundColor` (`#1a1c20` by default), `FooterAddress`, `FooterPhone`
and `FooterEmail`. A party that doesn't declare the feature has these defaults: empty values (the layout shows no
logo, neutral colors and a blank footer) and a dark header band.

```jsonc
"AppIdentity": {
  "FullName": "Acme/$Auth",
  // The same colors for every local party.
  "Defaults": { "MailBranding": { "PrimaryColor": "#009a9c", "PrimaryColorHover": "#007f81" } },
  "Local": {
    "MailBranding": { "BrandName": "Acme", "LogoUrl": "/logos/acme-white.png" }
  },
  "Tenants": {
    // A tenant domain with its own name and logo.
    "Contoso": { "DomainName": "Contoso", "Local": { "MailBranding": { "BrandName": "Contoso", "LogoUrl": "/logos/contoso.png" } } }
  }
}
```

The model is read along the levels: a `"Defaults"` gives its values to every local party below it, a party overrides
them in its own `"Local"`. The feature is a local one: the remotes are ignored. A relative `LogoUrl` is relative to the
client application of the mail.

## The branding provider

The mailers ask the [`IMailBrandingProvider`](IMailBrandingProvider.cs) singleton for the branding of the local party
that sends the mail (`IMailBrandingProvider.GetBranding( party )`, the party of the `CurrentLocalParty`). The
[`DefaultMailBrandingProvider`](DefaultMailBrandingProvider.cs) gives its "MailBranding" model and no inline logo.

A product replaces the provider (`[ReplaceAutoService]`) to ship a built-in logo and its own branding:
`IMailBrandingProvider.OpenLogo` returns the logo, sent as an inline attachment (its `LogoContentId` and
`LogoContentType`): the layout's `logoUrl` is then `cid:<LogoContentId>`, which avoids the blocking of remote images by
some mail clients.
