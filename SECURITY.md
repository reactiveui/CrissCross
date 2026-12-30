# Security policy

## Supported versions

Security fixes go into the latest version of each CrissCross package.
Update to it before you report a problem, because it may be fixed already.

## Report a vulnerability

Use [private vulnerability reporting](https://github.com/reactiveui/CrissCross/security/advisories/new) on GitHub.
Do not use public issues, discussions or pull requests.

Please include:

- the package and its version
- the target framework and operating system
- the steps, code or file that show the problem
- what an attacker could do with it

We discuss the report and the fix with you in the private advisory.
When the fix is released, we publish the advisory and credit you, unless you ask us not to.

## Protect your app

CrissCross has limits on by default for content that may come from someone else:

- **Size limits.** Documents, pictures, downloads and charts that are too large are refused. [Limits](docs/limits/README.md) lists the defaults. Raise one only for content you trust.
- **Web pictures.** WPF `BBCodeBlock` loads pictures from the web only when you set `AllowRemoteImages`.
- **Links.** The plotting engine opens only `http` and `https` addresses.
- **Settings files.** `JsonFileStore` reads back only simple values, tracked types, and the types you pass to `AllowType`.
