import { API_ORIGIN } from '../services/clubsService';

export function getImageUrl(url) {
    if (!url || !url.trim()) return null;

    const value = url.trim();

    if (/^(blob:|data:)/i.test(value)) return value;

    const origin = new URL(API_ORIGIN);

    try {
        const parsed = new URL(value, origin);

        if (
            (
                ['localhost', '127.0.0.1'].includes(parsed.hostname) ||
                parsed.hostname === origin.hostname
            ) &&
            /^\/(uploads|api\/files)\//.test(parsed.pathname)
        ) {
            return new URL(
                parsed.pathname + parsed.search,
                origin
            ).href;
        }

        return parsed.href;
    } catch {
        return null;
    }
}