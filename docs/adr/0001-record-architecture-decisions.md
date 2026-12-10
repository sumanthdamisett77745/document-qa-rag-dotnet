# 1. Record architecture decisions

- **Status:** Accepted
- **Date:** 2026-12-10

## Context

This project makes choices that are hard to reverse or easy to forget the reasons for: which LLM provider to use, where to store vectors, how to chunk documents. Readers of the code (including future me) need to know not just *what* was chosen but *why*, and which alternatives were rejected.

## Decision

We record significant architecture decisions as Architecture Decision Records (ADRs), following the format described by Michael Nygard.

- Each ADR lives in `docs/adr/` as `NNNN-short-title.md`, numbered sequentially.
- Each ADR has the sections **Status**, **Context**, **Decision**, and **Consequences**.
- ADRs are immutable once accepted. If a decision changes, a new ADR supersedes the old one, and the old one's status is updated to "Superseded by ADR NNNN".
- A decision is "significant" if it affects the structure of the system, an external dependency, or a quality attribute such as cost, latency, or testability.

## Consequences

- The reasoning behind key choices is versioned alongside the code and reviewed in the same pull requests.
- Writing an ADR adds a small amount of effort to each significant change.
- The history of superseded ADRs shows how the design evolved.
