import type { VenueDto, EventDto, SyncResultDto } from './types'

const base = 'https://localhost:7203'; // Updated to match VideosController route

async function json<T>(res: Response): Promise<T> {
  if (!res.ok) throw new Error((await res.text().catch(() => '')) || res.statusText)
  return res.json() as Promise<T>
}

export async function getVenues(): Promise<VenueDto[]> {
  return json(await fetch(`${base}/api/venues`))
}

export async function getEventsByVenue(venueId: number, from?: string, to?: string): Promise<EventDto[]> {
  const u = new URL(`${base}/api/events`)
  u.searchParams.set('venueId', String(venueId))
  if (from) u.searchParams.set('from', from)
  if (to) u.searchParams.set('to', to)
  return json(await fetch(u.toString()))
}

export async function getEvent(id: number): Promise<EventDto> {
  return json(await fetch(`${base}/api/events/${id}`))
}

export async function postSync(): Promise<SyncResultDto> {
  const res = await fetch(`${base}/api/events/sync`, { method: 'POST' })
  if (res.status === 304) {
    return {
      status: 'not_modified',
      fetched: 0, inserted: 0, updated: 0, skipped: 0, deactivated: 0,
      source: '', lastSynced: new Date().toISOString()
    }
  }
  return json(res)
}
