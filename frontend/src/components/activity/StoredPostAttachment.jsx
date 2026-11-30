import React, { useEffect, useState } from 'react';
import { attachmentUrl, attachmentLabel, isImageAttachment, API_ORIGIN } from './activityUtils';

export default function StoredPostAttachment({ path }) {
    const [result, setResult] = useState(null);
    const [error, setError] = useState(false);
    const url = attachmentUrl(path);
    const secured = !!url && url.startsWith(`${API_ORIGIN}/api/files/`);
    useEffect(() => {
        setResult(null); setError(false);
        if (!secured) return;
        const controller = new AbortController();
        let objectUrl;
        const token = localStorage.getItem('token');
        fetch(url, { headers: token ? { Authorization: `Bearer ${token}` } : {}, signal: controller.signal, redirect: 'error' })
            .then(response => { if (!response.ok) throw new Error(String(response.status)); return response.blob(); })
            .then(blob => { if (!controller.signal.aborted) { objectUrl = URL.createObjectURL(blob); setResult({ url, objectUrl }); } })
            .catch(() => { if (!controller.signal.aborted) setError(true); });
        return () => { controller.abort(); if (objectUrl) URL.revokeObjectURL(objectUrl); };
    }, [url, secured]);
    const src = secured ? (result?.url === url ? result.objectUrl : null) : url;
    if (error) return <p>Не вдалося завантажити вкладення.</p>;
    if (!src) return <p>Завантаження вкладення...</p>;
    return isImageAttachment(path) ? <img className="feed-post-image" src={src} alt="Зображення до допису" loading="lazy" /> :
        <a className="feed-post-file" href={src} download={attachmentLabel(path)}>{attachmentLabel(path)}</a>;
}