// Service Worker نسخه‌ی Publish (الگوی استاندارد Blazor PWA)
// فهرست Assetها و hash آن‌ها هنگام Publish در service-worker-assets.js تولید می‌شود.
self.importScripts('./service-worker-assets.js');
self.addEventListener('install', event => event.waitUntil(onInstall(event)));
self.addEventListener('activate', event => event.waitUntil(onActivate(event)));
self.addEventListener('fetch', event => event.respondWith(onFetch(event)));

const cacheNamePrefix = 'offline-cache-';
const cacheName = `${cacheNamePrefix}${self.assetsManifest.version}`;
const offlineAssetsInclude = [/\.dll$/, /\.pdb$/, /\.wasm/, /\.html/, /\.js$/, /\.json$/, /\.css$/, /\.woff2?$/, /\.png$/, /\.jpe?g$/, /\.webp$/, /\.svg$/, /\.ico$/, /\.blat$/, /\.dat$/];
const offlineAssetsExclude = [/^service-worker\.js$/, /^404\.html$/, /\.txt$/];

// base href در Publish جایگزین می‌شود و GitHub Pages مسیرها را زیر /MyResume/ سرو می‌کند؛
// پس همه‌ی URLها نسبت به محل خود Service Worker ساخته می‌شوند.
const base = new URL('./', self.location).pathname;
const baseUrl = new URL(base, self.origin);
const manifestUrlList = self.assetsManifest.assets.map(asset => new URL(asset.url, baseUrl).href);

async function onInstall(event) {
    // فایل‌های HTML بعد از تولید manifest ویرایش شده‌اند (base href)، پس integrity آن‌ها معتبر نیست.
    const assetsRequests = self.assetsManifest.assets
        .filter(asset => offlineAssetsInclude.some(pattern => pattern.test(asset.url)))
        .filter(asset => !offlineAssetsExclude.some(pattern => pattern.test(asset.url)))
        .map(asset => new Request(asset.url, {
            integrity: asset.url.endsWith('.html') ? undefined : asset.hash,
            cache: 'no-cache'
        }));
    const cache = await caches.open(cacheName);
    await cache.addAll(assetsRequests);
    await self.skipWaiting();
}

async function onActivate(event) {
    const cacheKeys = await caches.keys();
    await Promise.all(cacheKeys
        .filter(key => key.startsWith(cacheNamePrefix) && key !== cacheName)
        .map(key => caches.delete(key)));
    await self.clients.claim();
}

async function onFetch(event) {
    let cachedResponse = null;
    if (event.request.method === 'GET') {
        // برای Navigationها (به جز فایل‌های واقعی) همیشه index.html را از Cache بده
        const shouldServeIndexHtml = event.request.mode === 'navigate'
            && !manifestUrlList.some(url => url === event.request.url);

        const request = shouldServeIndexHtml ? 'index.html' : event.request;
        const cache = await caches.open(cacheName);
        cachedResponse = await cache.match(request, { ignoreSearch: shouldServeIndexHtml });
    }

    return cachedResponse || fetch(event.request);
}
