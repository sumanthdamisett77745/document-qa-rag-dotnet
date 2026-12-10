# 2. LLM provider and vector store

- **Status:** Accepted
- **Date:** 2026-12-10

## Context

The application answers questions about a set of documents using retrieval-augmented generation (RAG):

1. Documents are split into chunks, and each chunk is converted into an embedding vector.
2. At question time, the question is embedded and the most similar chunks are retrieved.
3. The retrieved chunks are sent to a large language model (LLM) with the question, and the model writes an answer that cites its sources.

This needs two external services: an **LLM provider** (for chat completions and embeddings) and a **vector store** (to store embeddings and run similarity search).

Requirements:

- Runs locally for development with minimal setup and cost.
- Core logic is unit-testable without network calls.
- A credible path to a hosted deployment.
- Easy to swap providers later without rewriting the application.

## Decision

### LLM provider: Azure OpenAI, behind interfaces

We use **Azure OpenAI** for both chat completions and embeddings. Application code depends only on two small interfaces, one for chat and one for embeddings, never on the Azure SDK directly. The Azure-backed implementations are registered through dependency injection, and configuration (endpoint, deployment names, API key) comes from environment variables.

Alternatives considered:

| Option | Why not chosen (for now) |
|---|---|
| OpenAI API directly | Similar models and API shape; Azure OpenAI was preferred for its enterprise hosting, regional data residency, and integration with Azure identity. Swapping is a new implementation of the same interfaces. |
| Local models (for example via Ollama) | No API cost and fully offline, but answer quality and embedding quality vary widely and local setup is heavier. A good candidate for a future alternative implementation. |

### Vector store: PostgreSQL with pgvector

We store document chunks, their metadata (source file, chunk index), and their embeddings in **PostgreSQL with the pgvector extension**. Locally it runs as a container via `docker compose`.

Alternatives considered:

| Option | Why not chosen (for now) |
|---|---|
| Azure AI Search | Managed and feature-rich (hybrid search, semantic ranking), but has no free local equivalent and ties development to a cloud resource. |
| Dedicated vector databases (for example Qdrant) | Purpose-built and fast, but adds a second datastore to operate when Postgres can hold both the text and the vectors. |
| In-memory store | Simplest possible, but data is lost on restart and it does not reflect a realistic deployment. Still useful as a test fake. |

## Consequences

**Positive**

- Unit tests use fake implementations of the chat and embedding interfaces, so they are fast, free, and deterministic.
- One familiar database holds chunks, metadata, and vectors, queryable with plain SQL.
- The local setup (`docker compose up`) mirrors a hosted setup, since managed PostgreSQL services commonly support pgvector.
- Changing the LLM provider means adding one implementation and changing DI registration, not touching business logic.

**Negative**

- A portable interface exposes only the common subset of provider features; provider-specific capabilities need extra work to surface.
- Running the full app requires an Azure OpenAI resource and API key. Tests and CI do not.
- pgvector is not a specialized search engine: at large scale it needs index tuning, and features like hybrid keyword-plus-vector search must be built ourselves.
- The embedding model's vector dimension is fixed in the database schema, so changing embedding models requires re-ingesting documents.
