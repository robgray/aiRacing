---
# Scope: docs/** and root README.md (documentation files under the docs/ directory tree and repository entrypoint)
# Note: If repository-level documentation needs specialized rules separate from docs/,
#       create a separate readme.instructions.md file for those surfaces.
applyTo: ["docs/**", "README.md"]
---

# Documentation Standards

Purpose: keep project documentation accurate, scalable, and safe to evolve with AI assistance.

## Core rules

- Treat code and configuration as the source of truth.
- Prefer small, composable docs over one long README.
- Use clear sectioning: Purpose, Scope, Prerequisites, Steps, Validation, Troubleshooting, References.
- Keep commands copy/paste ready and environment-specific when needed.
- Never include secrets, credentials, tenant IDs, or private keys.

## Confidence and uncertainty

- Mark uncertain statements with `[Best guess]`.
- For each `[Best guess]`, include a short "How to verify" note.
- Do not present assumptions as confirmed behavior.

## Recommended structure

- `README.md` - developer-facing introduction and navigation.
- `docs/generated/README.md` - AI-generated onboarding snapshot and expansion plan.
- `docs/architecture/` - system context, components, request flows.
- `docs/development/` - local setup, dependencies, debug workflows.
- `docs/operations/` - runbooks, alerts, dashboards, recovery tasks.
- `docs/testing/` - test strategy, suites, fixtures, local execution.
- `docs/decisions/` - ADRs with one decision per file.

## Writing style

- Use concise, professional Markdown.
- Lead with outcomes and practical steps.
- Keep headings stable so links do not churn.
- Prefer relative links to files in this repository.

## Maintenance workflow

1. Update docs in the same PR as behavior changes.
2. Run at least build + relevant tests before claiming docs are validated.
3. Add a dated note in generated docs when substantial AI updates are made.
4. Promote stable generated content into permanent `docs/` locations over time.

## Definition of done for doc updates

- New developer can build, run, and test from documented steps.
- Architecture and dependency notes match repository reality.
- Unverified items are explicitly labelled `[Best guess]`.
- Future expansion paths include exact target file paths.

