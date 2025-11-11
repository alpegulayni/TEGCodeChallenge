#  TEG Event Browser

A Domain-Driven Design (DDD) sample web application built with **.NET 8** and **React (TypeScript + Bootstrap)**.  
The system demonstrates handling unreliable external APIs, local synchronization, and frontend-driven event browsing.

---

##  Features

- View and filter **events by venue**
- See detailed event information (name, date, description, location)
- **Automatic data sync** from remote source on app load
- **Manual “Sync now”** trigger for forced refresh
- Graceful handling of unavailable data sources
- In-memory persistence for demo (non-persistent)
- Modular **Domain-Driven Design** structure

---

##  Project Structure

### Backend (.NET 8)
```
TegEventBrowser.sln
 ┣ Domain/
 ┃ ┣ Entities/
 ┃ ┣ Interfaces/
 ┃ ┗ ValueObjects/
 ┣ Application/
 ┃ ┣ DTOs/
 ┃ ┣ Services/
 ┃ ┗ Interfaces/
 ┣ Infrastructure/
 ┃ ┣ External/
 ┃ ┣ Persistence/
 ┃ ┗ Mappings/
 ┗ API/
    ┣ Controllers/
    ┗ Program.cs
```

### Frontend (React + TypeScript + Bootstrap)
```
fe/
 ┣ src/
 ┃ ┣ components/
 ┃ ┣ api.ts
 ┃ ┣ types.ts
 ┗ ┗ App.tsx
```

---

##  Data Storage (Demo Setup)

For this demo, all event and venue data are stored **in-memory** using Entity Framework Core’s `UseInMemoryDatabase`.  
This means:

- Data exists only while the backend is running.
- Restarting the API clears all data (requires resync).
- This is done for **simplicity and demonstration**.

In a real production environment, you should replace this with a persistent storage system such as:

-  **SQLite** — lightweight and local  
-  **Amazon S3** — for storing serialized JSON responses  
-  **DynamoDB** — scalable, serverless persistence  
-  **PostgreSQL / SQL Server** — for relational persistence

---

##  Data Synchronization Behavior

The **TEG Event Browser** ensures users always see the latest event data through a sync-first workflow.

### 1. Automatic Sync on Load
When the backend API starts, it automatically syncs from the external event feed (`POST /api/events/sync`).  
If the external source is temporarily unavailable, the app continues serving data from local memory.

### 2. Manual “Sync Now”
The frontend **“Sync now”** button allows users to manually refresh event data:
- It’s optional, since data syncs automatically on load.
- Useful when the data source updates or recovers from an outage.
- Shows last sync time and number of new or updated entries.

> **Summary:**  
> The app syncs automatically when opened. The “Sync now” button provides manual control for developers or admins.

---

##  Backend Setup

```bash
cd TegEventBrowser.API
dotnet build
dotnet run
```

Backend runs by default at:  
 **https://localhost:7203**

---

##  Frontend Setup

```bash
cd fe
npm install
npm start
```

Frontend runs at:  
 **http://localhost:3000**

---

##  API Endpoints

| Method | Endpoint | Description |
|--------|-----------|-------------|
| `GET` | `/api/venues` | Returns all venues |
| `GET` | `/api/events?venueId={id}` | Returns events at a specific venue |
| `GET` | `/api/events/{id}` | Returns details for a specific event |
| `POST` | `/api/events/sync` | Fetches latest data from external API |
| `GET` | `/health` | Health check endpoint |

---

##  Tech Stack

- **.NET 8 (C#)** — Clean architecture backend  
- **Entity Framework Core** — In-memory data persistence  
- **AutoMapper** — Object mapping for DTOs  
- **React 18 + TypeScript** — Frontend UI  
- **Bootstrap 5** — Styling and layout  
- **Fetch API** — REST calls to backend  

---

##  Testing Notes

- Use browser DevTools to inspect `/api/events/sync` responses.  
- Restart backend to simulate data loss and trigger re-sync.  
- External API endpoint used for source data:  
  `https://teg-coding-challenge.s3.ap-southeast-2.amazonaws.com/events/event-data.schema.json`

---

Browse events by venue with a resilient, cached backend and a lightweight React + TypeScript frontend (no bundler).


![Application Screenshot](./output.png)
