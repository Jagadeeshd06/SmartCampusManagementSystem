// Smart Campus service worker
// Strategy: cache the app shell (static assets) on install; for page
// navigations, always try the network first (so dashboards/complaints stay
// live and correct) and only fall back to the offline page if there's no
// connection at all.

const CACHE_NAME = 'smart-campus-shell-v2';

// Paths are resolved against the service worker's own location, so the app
// works at the site root and inside an IIS virtual directory alike.
const APP_SHELL = [
    'manifest.json',
    'offline.html',
    'Images/icons/icon-192.png',
    'Images/icons/icon-512.png'
].map(function (p) { return new URL(p, self.location).href; });
const OFFLINE_URL = new URL('offline.html', self.location).href;

self.addEventListener('install', function (event) {
    event.waitUntil(
        caches.open(CACHE_NAME).then(function (cache) {
            return cache.addAll(APP_SHELL);
        })
    );
    self.skipWaiting();
});

self.addEventListener('activate', function (event) {
    event.waitUntil(
        caches.keys().then(function (keys) {
            return Promise.all(
                keys.filter(function (key) { return key !== CACHE_NAME; })
                    .map(function (key) { return caches.delete(key); })
            );
        })
    );
    self.clients.claim();
});

self.addEventListener('fetch', function (event) {
    const req = event.request;
    if (req.method !== 'GET') return;   // never touch form posts

    // Page navigations (loading Login.aspx, a Dashboard, etc.): network-first,
    // fall back to the offline page if there's genuinely no connection.
    if (req.mode === 'navigate') {
        event.respondWith(
            fetch(req).catch(function () {
                return caches.match(OFFLINE_URL);
            })
        );
        return;
    }

    // Static assets (icons, manifest, css/js): cache-first, network fallback.
    event.respondWith(
        caches.match(req).then(function (cached) {
            return cached || fetch(req).catch(function () { /* leave uncached assets to fail normally */ });
        })
    );
});
