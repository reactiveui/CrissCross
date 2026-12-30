# Contributing to CrissCross

Thank you for helping. Contributions of every size are welcome: bug reports, documentation, features and tests.
CrissCross is part of [ReactiveUI](https://github.com/reactiveui), so the [ReactiveUI contributor guide](https://www.reactiveui.net/contribute/) and [Code of Conduct](https://www.reactiveui.net/code-of-conduct/) apply here.

## Ask a question

Use [GitHub Discussions](https://github.com/reactiveui/CrissCross/discussions).

## Report a bug

1. Check that you use the latest version. The [upgrade guide](docs/migration/v6-to-v7.md) lists changes that can look like bugs.
2. Search the [open issues](https://github.com/reactiveui/CrissCross/issues).
3. Open a [new issue](https://github.com/reactiveui/CrissCross/issues/new/choose) with:
   - the CrissCross packages and version
   - the target framework and operating system
   - the smallest code or steps that show the problem
   - what you expected, and what happened, with the stack trace if there is one

Report a security problem in private. The [security policy](SECURITY.md) says how.

## Ask for a feature

Open an issue or a discussion that says what you want to do and why.
For a large change, agree on the approach there before you write the code.

## Send a pull request

1. Fork the repository and make a branch from `main`.
2. Make one change, with tests. [Building and testing](docs/contributing/building-and-testing.md) has the commands.
3. Update the [documentation](docs/README.md) if users will notice the change.
4. If existing apps must change, add it to the upgrade guide.
5. Write the commit message as a [Conventional Commit](https://www.reactiveui.net/contribute/software-style-guide/commit-message-convention/), for example `fix(wpf): keep the back button in step`.
6. Open the pull request, and fill in the template.

## Coding rules

The build checks most of these:

- Follow the [ReactiveUI C# style guide](https://www.reactiveui.net/contribute/software-style-guide/code-style/).
- Fix what the analyzers find. Do not suppress a finding or relax the `.editorconfig`.
- Test every fix and feature. Give public members a CsCheck property test.
- Document public members with XML comments.
- Write Unicode characters in C# strings as escapes, such as `"\u00B0"`, so that they are easy to search for.
- Keep the core library free of UI framework types, and keep it working with trimming and Native AOT.
- Leave the `https://github.com/reactivemarbles/CrissCross*` XAML namespaces as they are. Apps depend on them.

[AGENTS.md](AGENTS.md) has the full list, with the project layout and the performance rules.

## Documentation

- Write short sentences in plain English.
- Say what CrissCross does and how to use it. Put changes between versions in the upgrade guide only.
- Put each topic in its own folder under `docs`, and add it to the [index](docs/README.md).
- Check that every code sample compiles.
