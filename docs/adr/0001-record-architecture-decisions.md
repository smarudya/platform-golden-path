# ADR-0001: Record architecture decisions

- **Status:** Accepted
- **Date:** 2026-12-10
- **Deciders:** platform team (portfolio owner)

## Context

Services forked from this golden path will make decisions (data store, auth model, tenancy, messaging) that outlive
the people who made them. Without a record, reviewers re-litigate settled choices and new joiners cannot tell
accident from intent.

## Decision

We will keep Architecture Decision Records in `docs/adr/`, numbered sequentially, using
[`0000-template.md`](0000-template.md). An ADR is required for decisions that are costly to reverse:
public API contracts, data stores, identity model, tenancy model, cross-region data flows, and deviations from the
service baseline ([ADR-0002](0002-service-baseline.md)).

## Consequences

- **Positive:** decisions are reviewable in pull requests next to the code; history is preserved via status changes, not edits.
- **Negative:** a small writing cost per significant decision.
- **Follow-ups:** `CODEOWNERS` routes `docs/adr/` changes to the architecture owners.

## Compliance / verification

PR template / review checklist asks "does this change need an ADR?"; `CODEOWNERS` enforces architecture review on `docs/adr/`.
