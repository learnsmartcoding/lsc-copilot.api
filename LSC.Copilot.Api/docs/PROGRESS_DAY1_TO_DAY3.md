# LSC Copilot – Progress (Day 1 to Day 3)

## Project Overview
LSC Copilot is an AI-assisted recommendation system that helps users discover the most relevant Learn Smart Coding YouTube videos by asking natural language questions.  
Optionally, it can generate a short AI-powered answer grounded in the recommended content.

---

## Tech Stack
### Backend
- .NET 10
- Clean Architecture
  - LSC.Copilot.Api
  - LSC.Copilot.Application
  - LSC.Copilot.Domain
  - LSC.Copilot.Infrastructure
- EF Core (DB-first / scaffolded)
- SQL Server

### Frontend
- Angular 21
- Tailwind CSS
- Standalone components

### AI (Day 3)
- OpenAI Responses API
- Model: configurable (default: gpt-4.1-mini)

---

## Day 1 – Database & Import Pipeline ✅

### What Was Implemented
- SQL Server database already existed
- EF Core entities scaffolded (DB → code)
- Clean separation of Domain and Infrastructure layers
- Admin API endpoints to import YouTube metadata from JSON
- Verified import of **453 videos**

### Key Endpoints
- `POST /api/admin/videos/import-seed`
  - Reads local JSON seed file
  - Upserts videos into database
- `GET /api/admin/stats/videos/count`
  - Verifies number of videos in DB

### Notes
- DB-first approach used
- No migrations required for baseline
- Import operation is idempotent (safe to re-run)

---

## Day 2 – Recommendation Engine & Angular UI ✅

### What Was Implemented
- Video recommendation engine based on:
  - Keyword matching (title + description)
  - Weighted scoring
  - Recency boost
- Public Copilot API endpoint
- Angular UI to ask questions and view results

### Backend
- Endpoint: `POST /api/copilot/query`
- Mode: `recommend_only`
- Returns ranked list of videos with:
  - Title
  - Thumbnail
  - Video URL
  - Why it was recommended
  - Score

### Frontend
- Angular 21 standalone page
- Tailwind-based responsive UI
- Features:
  - Question input
  - Mode & language selection
  - Result cards with thumbnails
  - External YouTube links

---

## Day 3 – AI Answer + Recommendations (OpenAI) ✅

### What Was Implemented
- OpenAI integration using **Responses API**
- New mode: `answer_plus_recommend`
- AI generates a short, grounded answer using:
  - User question
  - Top recommended videos as context
- Same endpoint & UI — no breaking changes

### AI Guardrails
- AI instructed:
  - Not to invent video titles or links
  - To answer only from provided context
  - To be concise (5–10 lines)
- If context is weak, AI responds cautiously

### Configuration
`appsettings.Development.json`
```json
OpenAI: {
  "ApiKey": "...",
  "BaseUrl": "https://api.openai.com",
  "Model": "gpt-4.1-mini"
}
