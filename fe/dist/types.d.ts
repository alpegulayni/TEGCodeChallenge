export type VenueDto = {
    id: number;
    name: string;
    capacity: number;
    location: string;
};
export type EventDto = {
    id: number;
    name: string;
    description?: string | null;
    startDate?: string | null;
    venueId: number;
    venueName: string;
    venueLocation: string;
};
export type SyncResultDto = {
    status: string;
    fetched: number;
    inserted: number;
    updated: number;
    skipped: number;
    deactivated: number;
    source: string;
    lastSynced: string;
};
//# sourceMappingURL=types.d.ts.map