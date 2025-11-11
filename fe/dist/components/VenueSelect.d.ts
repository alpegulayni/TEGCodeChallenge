import React from 'react';
import type { VenueDto } from '../types';
type Props = {
    venues: VenueDto[];
    value?: number;
    onChange: (venueId: number) => void;
};
export default function VenueSelect({ venues, value, onChange }: Props): React.JSX.Element;
export {};
//# sourceMappingURL=VenueSelect.d.ts.map