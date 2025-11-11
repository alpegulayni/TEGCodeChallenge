import type { VenueDto, EventDto, SyncResultDto } from './types';
export declare function getVenues(): Promise<VenueDto[]>;
export declare function getEventsByVenue(venueId: number, from?: string, to?: string): Promise<EventDto[]>;
export declare function getEvent(id: number): Promise<EventDto>;
export declare function postSync(): Promise<SyncResultDto>;
//# sourceMappingURL=api.d.ts.map