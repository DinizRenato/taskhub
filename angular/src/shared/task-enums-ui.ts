export const PRIORITY_LABELS: string[] = ['Low', 'Medium', 'High', 'Critical'];
export const STATUS_LABELS: string[] = ['Backlog', 'InProgress', 'Blocked', 'Done', 'Canceled'];

export function priorityName(val?: number | null): string {
    return val == null || val < 0 || val > 3 ? '-' : PRIORITY_LABELS[val];
}

export function statusName(val?: number | null): string {
    return val == null || val < 0 || val > 4 ? '-' : STATUS_LABELS[val];
}

export function priorityOptions(l: (k: string) => string) {
    return PRIORITY_LABELS.map((name, id) => ({ id, name: l(name) }));
}

export function statusOptions(l: (k: string) => string) {
    return STATUS_LABELS.map((name, id) => ({ id, name: l(name) }));
}
