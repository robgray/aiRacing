# `build-release.yml`
This workflow builds and tests the solution and packages its libraries using NUKE.
Every branch push produces validated NuGet artifacts. Only a tag named `MAJOR.MINOR.PATCH`
(for example, `1.1.0`) publishes packages to the VALD GitHub NuGet feed.
NUKE verifies that the tag matches the version calculated by GitVersion before publishing.

The workflow installs the SDK from `global.json`, checks out full Git history for
GitVersion, and preserves `.nupkg` and `.snupkg` files in the `nuget-packages` artifact.
Release runs also restore all published packages into a fresh .NET 10 consumer,
build it, and verify that each VALD package was downloaded from the GitHub feed.

GitHub Packages does not provide a NuGet symbol server. Only `.nupkg` files are
pushed, with automatic symbol publishing disabled; download `.snupkg` files from
the workflow artifact for debugging. See the
[GitHub symbol-package discussion](https://github.com/orgs/community/discussions/38678).

## Configuration
Repository restores use NuGet.org only, so automated dependency submission can
restore projects without private-feed credentials. The release workflow creates
a temporary NuGet configuration with the automatically provided `GITHUB_TOKEN`
only for its published-package consumption check. No manual configuration of
secrets or variables is required.

The job requires `contents: read` and `packages: write`. The feed is
`https://nuget.pkg.github.com/vald-green/index.json`.
For consumption outside this repository's workflow, use a GitHub personal access
token (classic) with `read:packages` and access to the packages (including any
required organization SSO authorization). Configure the feed in the consumer's
own NuGet configuration.

# `sync-shared-instructions.yml`
When files in `.github/instructions` change on `main` (or on manual dispatch), this
workflow opens a pull request in every Eir API repository that mirrors those files
into `.github/instructions/shared`, creating the folder if needed. Target repositories
are non-archived `vald-green` repositories whose name starts with `vald-api` and whose
`RepositoryOwner` custom property is `Eir`; this repository is excluded.

Each target gets one PR from the `chore/sync-shared-instructions` branch. Later runs
force-push that branch and update the open PR; if a target is already up to date, any
open sync PR is closed. The `shared` folder is fully managed: files removed here are
removed there, and manual edits in target repositories are overwritten.

## Configuration
Requires the `VALD_SHARED_INSTRUCTIONS_SYNC_TOKEN` secret (repository or organization).
A fine-grained token for `vald-green` needs organization **Custom properties: read** and,
on all target repositories, **Contents: read and write**, **Pull requests: read and write**
and **Metadata: read**. Authorize it for SSO if required.

