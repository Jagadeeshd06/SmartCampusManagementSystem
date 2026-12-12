// Registers the service worker and prompts users to add Smart Campus to their home screen.
// sw.js lives one level above /Scripts, so resolve it from this script's own URL
// (works at the site root and in an IIS virtual directory).
var swUrl = document.currentScript ? new URL('../sw.js', document.currentScript.src).href : 'sw.js';

if ('serviceWorker' in navigator) {
    window.addEventListener('load', function () {
        navigator.serviceWorker.register(swUrl).catch(function (err) {
            console.warn('Service worker registration failed:', err);
        });
    });
}
