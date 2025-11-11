import React from 'react'
import type { VenueDto } from '../types'

type Props = {
  venues: VenueDto[]
  value?: number
  onChange: (venueId: number) => void
}

export default function VenueSelect({ venues, value, onChange }: Props) {
  return (
    <select className="form-select" value={value ?? ''} onChange={e => onChange(Number(e.target.value))}>
      <option value="" disabled>Select venue…</option>
      {venues.map(v => (
        <option key={v.id} value={v.id}>{v.name} — {v.location}</option>
      ))}
    </select>
  )
}
