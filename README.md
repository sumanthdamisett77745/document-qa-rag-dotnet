# Project Name

One sentence: what it does and who it is for.

![CI](https://github.com/sumanthdamisett77745/REPO-NAME/actions/workflows/ci.yml/badge.svg)

## Demo
_Add a screenshot or short GIF here._

## The problem
Two or three sentences on the pain point and why existing options fall short.

## Features
- Feature one
- Feature two
- Feature three

## Architecture
_Add a diagram (Mermaid works directly in GitHub):_

```mermaid
flowchart LR
  User --> Web[ASP.NET Core API]
  Web --> Search[(Vector index)]
  Web --> LLM[LLM API]
```

## Quick start
```bash
git clone https://github.com/sumanthdamisett77745/REPO-NAME.git
cd REPO-NAME
cp .env.example .env   # add your keys
docker compose up
```
Open http://localhost:8080.

## Tests and evals
```bash
dotnet test
```
Latest eval score: _X% correct answers with correct citations on N test questions._

## Design decisions
See [docs/adr](docs/adr) for the reasoning behind key choices, such as the vector store, chunking strategy, and model.

## Cost and performance
_Average latency, tokens per request, and estimated cost per 1,000 requests._

## Roadmap
- [ ] Next improvement
- [ ] Another improvement

## License
MIT
