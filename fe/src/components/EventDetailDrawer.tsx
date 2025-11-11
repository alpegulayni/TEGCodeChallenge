import React from 'react'
import type { EventDto } from '../types'

const fmt = (d?: string | null) => !d ? 'TBA' : new Date(d).toLocaleString()

export default function EventDetailDrawer({ event }: { event?: EventDto | null }) {
  return (
    <div className="offcanvas offcanvas-end text-bg-dark" id="detailCanvas" tabIndex={-1} aria-labelledby="detailCanvasLabel">
      <div className="offcanvas-header">
        <h5 id="detailCanvasLabel" className="offcanvas-title">Event details</h5>
        <button type="button" className="btn-close btn-close-white" data-bs-dismiss="offcanvas" aria-label="Close" />
      </div>
      <div className="offcanvas-body">
        {!event ? (
          <div className="text-secondary">Select an event…</div>
        ) : (
          <>
            <div className="mb-3">
              <div className="text-uppercase text-secondary small">Name</div>
              <div>{event.name}</div>
            </div>
            <div className="mb-3">
              <div className="text-uppercase text-secondary small">Date/Time</div>
              <div>{fmt(event.startDate)}</div>
            </div>
            <div className="mb-3">
              <div className="text-uppercase text-secondary small">Location</div>
              <div>{event.venueName} — {event.venueLocation}</div>
            </div>
            <div className="mb-3">
              <div className="text-uppercase text-secondary small">Description</div>
              <div>{event.description ?? '—'}</div>
            </div>
            <div className="small text-secondary">Event ID: {event.id}</div>
          </>
        )}
      </div>
    </div>
  )
}
