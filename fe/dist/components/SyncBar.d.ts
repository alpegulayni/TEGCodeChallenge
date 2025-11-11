import React from 'react';
import type { SyncResultDto } from '../types';
export default function SyncBar({ syncing, last, onSync }: {
    syncing: boolean;
    last?: SyncResultDto | null;
    onSync: () => void;
}): React.JSX.Element;
//# sourceMappingURL=SyncBar.d.ts.map