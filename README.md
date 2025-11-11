# TEG Event Browser (DDD .NET 8 API + React TS + Bootstrap)

Browse events by venue with a resilient, cached backend and a lightweight React + TypeScript frontend (no bundler).


![Application Screenshot](./output.png)


## Contents
- Architecture
- Backend (API)
- Frontend (React + TS + Bootstrap)
- Resilience & Offline Handling
- Security & Production Notes
- Troubleshooting
- Future Enhancements

## Architecture
**Goal:** Display events by venue; allow sync with unreliable upstream data.  
**Key principle:** Domain-Driven Design (DDD) + cached read models for fast responses.

### Overview
- **Backend (.NET 8)**  
  - Layers: Domain → Application → Infrastructure → API.  
  - EF Core with in-memory database (SQLite optional).  
  - AutoMapper for DTO projection.  
  - Caching via `IMemoryCache` and optional response caching middleware.  
  - Sync mechanism for unreliable external JSON.

- **Frontend (React + TS + Bootstrap)**  
  - No bundler: pure TypeScript → ESM build.  
  - Auto-syncs on load + manual “Sync now”.  
  - Responsive Bootstrap UI with event cards and offcanvas details.  
  - Import map for React and ReactDOM (loaded from CDN).

## Backend (API)
### Sync & caching strategy
#### 🔁 Sync workflow
- Fetch JSON from event-data.schema.json
- Validate schema and map to domain entities.
- Upsert into local DB (insert, update, skip, deactivate).
- Return `SyncResultDto` with counts and timestamps.

## Frontend
### Setup
```bash
npm install
npm run build
npm run serve
```

### API Base
```html
<script>window.API_BASE = 'https://localhost:7203';</script>
```

## Future Enhancements
- Data Caching (Advanced)
  - Distributed cache (Redis)
  - Persistent caching (SQLite/PostgreSQL)
  - HTTP caching with ETag/Cache-Control
  - Cache invalidation triggers on sync
  
	- Calendar View & Filtering
	- Background Sync Scheduler
	- UI Enhancements (Toasts, Skeleton Loaders)
	- Observability (Metrics, Logs)

- Application-level caching (`IMemoryCache`)
- Response caching middleware (ETag/Cache-Control)
- Optional Redis/SQLite cache
- Automatic cache invalidation after sync