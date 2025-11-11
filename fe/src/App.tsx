import React, { useEffect, useState } from 'react'
import VenueSelect from './components/VenueSelect.js'
import EventCard from './components/EventCard.js'
import EventDetailDrawer from './components/EventDetailDrawer.js'
import SyncBar from './components/SyncBar.js'
import { getVenues, getEventsByVenue, getEvent, postSync } from './api.js'
import type { VenueDto, EventDto, SyncResultDto } from './types.js'

declare const bootstrap: any

export default function App() {
  const [venues, setVenues] = useState<VenueDto[]>([])
  const [venueId, setVenueId] = useState<number>(0)
  const [events, setEvents] = useState<EventDto[]>([])
  const [selected, setSelected] = useState<EventDto | null>(null)
  const [lastSync, setLastSync] = useState<SyncResultDto | null>(null)
  const [loading, setLoading] = useState(false)
  const [syncing, setSyncing] = useState(false)
  const [error, setError] = useState<string | null>(null)

  // 🚀 Auto-sync once when the app loads
  useEffect(() => {
    const syncOnStart = async () => {
      try {
        setSyncing(true)
        const result = await postSync()
        setLastSync(result)
        console.log('✅ Auto-sync completed:', result)
      } catch (err: any) {
        console.error('❌ Auto-sync failed:', err)
        setError(err.message || 'Failed to sync data')
      } finally {
        setSyncing(false)
      }
    }
    syncOnStart()
  }, [])

  // Load venues (after or during sync)
  useEffect(() => {
    getVenues()
      .then(setVenues)
      .catch(e => setError(e.message || String(e)))
  }, [])

  // Load events when a venue is selected
  useEffect(() => {
    if (!venueId) return
    setLoading(true)
    getEventsByVenue(venueId)
      .then(setEvents)
      .catch(e => setError(e.message || String(e)))
      .finally(() => setLoading(false))
  }, [venueId])

  const openEvent = async (id: number) => {
    try {
      const ev = await getEvent(id)
      setSelected(ev)
      new bootstrap.Offcanvas('#detailCanvas').show()
    } catch (e: any) {
      setError(e.message || String(e))
    }
  }

  const doSync = async () => {
    setSyncing(true)
    setError(null)
    try {
      const s = await postSync()
      setLastSync(s)
      if (venueId) setEvents(await getEventsByVenue(venueId))
    } catch (e: any) {
      setError(e.message || String(e))
    } finally {
      setSyncing(false)
    }
  }

  return (
    <div className="container py-4">
      <div className="d-flex align-items-center justify-content-between mb-3">
        <div className="d-flex align-items-center gap-2">
          <div
            className="rounded-3"
            style={{
              width: 32,
              height: 32,
              background: 'linear-gradient(135deg,#7c3aed,#22d3ee)'
            }}
          />
          <h5 className="m-0">TEG Event Browser</h5>
        </div>
        <div className="d-flex align-items-center gap-2 flex-wrap">
          <div style={{ minWidth: 260 }}>
            <VenueSelect venues={venues} value={venueId} onChange={setVenueId} />
          </div>
          <SyncBar syncing={syncing} last={lastSync} onSync={doSync} />
        </div>
      </div>

      {error && <div className="alert alert-danger">{error}</div>}

      {!venueId ? (
        <div className="card bg-panel p-4 text-center">
          Choose a venue to view events.
        </div>
      ) : loading ? (
        <div className="text-center py-5 text-secondary">Loading…</div>
      ) : events.length === 0 ? (
        <div className="card bg-panel p-4 text-center">
          No events at this venue.
        </div>
      ) : (
        <div className="grid">
          {events.map(ev => (
            <EventCard key={ev.id} ev={ev} onClick={() => openEvent(ev.id)} />
          ))}
        </div>
      )}

      <EventDetailDrawer event={selected} />
    </div>
  )
}
