import React from 'react'
import type { SyncResultDto } from '../types'

export default function SyncBar({ syncing, last, onSync }: {
  syncing: boolean; last?: SyncResultDto | null; onSync: () => void
}) {
  return (
    <div className="d-flex align-items-center gap-2 flex-wrap">
      <button className="btn btn-primary" onClick={onSync} disabled={syncing}>
        {syncing ? 'Syncing…' : 'Sync now'}
      </button>
      {last && (
        <span className="small text-secondary">
          {(last.status === 'success' ? '✅' : (last.status === 'not_modified' ? 'ℹ️' : '⚠️'))}
          {' '}Last: {new Date(last.lastSynced).toLocaleString()} — {last.inserted} new, {last.updated} updated
        </span>
      )}
    </div>
  )
}
