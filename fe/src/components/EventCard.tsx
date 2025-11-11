import React from 'react'
import type { EventDto } from '../types'

const fmt = (d?: string | null) => !d ? 'TBA' : new Date(d).toLocaleString()

export default function EventCard({ ev, onClick }: { ev: EventDto; onClick: () => void }) {
  return (
    <div className="card bg-panel h-100 pointer" onClick={onClick}>
      <div className="card-body">
        <span className="badge rounded-pill badge-soft text-secondary">
          {ev.venueName} • {ev.venueLocation}
        </span>
        <h6 className="mt-2 mb-1">{ev.name}</h6>
        <p className="small text-secondary mb-2">{ev.description ?? '—'}</p>
        <div className="d-flex justify-content-between small-muted">
          <span>{fmt(ev.startDate)}</span>
          <span>#{ev.id}</span>
        </div>
      </div>
    </div>
  )
}
