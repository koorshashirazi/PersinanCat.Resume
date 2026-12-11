// Interop سبک بین Blazor و مرورگر. بدون هیچ کتابخانه‌ی خارجی.
// همه‌ی توابع زیر فضای نام window.resume قرار دارند.
(function () {
    'use strict';

    const root = document.documentElement;
    const reducedMotion = () => window.matchMedia('(prefers-reduced-motion: reduce)').matches;

    function safeStorage(action, key, value) {
        try {
            if (action === 'get') return localStorage.getItem(key);
            localStorage.setItem(key, value);
        } catch (e) { /* حالت خصوصی */ }
        return null;
    }

    // ---------- تم ----------
    const theme = {
        // تم فعلی که اسکریپت inline در <head> قبل از رندر روی <html> گذاشته است
        get: () => root.dataset.theme || 'dark',
        set: (value) => {
            const next = value === 'light' ? 'light' : 'dark';
            root.dataset.theme = next;
            safeStorage('set', 'theme', next);
            return next;
        }
    };

    // ---------- زبان ----------
    const language = {
        getStored: () => {
            const fromQuery = new URLSearchParams(location.search).get('l');
            return fromQuery || safeStorage('get', 'language');
        },
        getBrowserLanguages: () => Array.from(navigator.languages || [navigator.language || 'en-US']),
        apply: (culture) => {
            root.lang = culture;
            root.dir = culture === 'fa-IR' ? 'rtl' : 'ltr';
            safeStorage('set', 'language', culture);
        }
    };

    // ---------- Scroll-spy ----------
    let spyObserver = null;
    const scrollSpy = {
        init: (dotNetRef, ids) => {
            scrollSpy.dispose();
            const visible = new Map();
            spyObserver = new IntersectionObserver((entries) => {
                entries.forEach(e => visible.set(e.target.id, e.isIntersecting ? e.intersectionRatio : 0));
                // بخشی که بیشترین سهم از ناحیه‌ی میانی صفحه را دارد فعال است
                let best = null, bestRatio = 0;
                ids.forEach(id => {
                    const r = visible.get(id) || 0;
                    if (r > bestRatio) { best = id; bestRatio = r; }
                });
                if (best) dotNetRef.invokeMethodAsync('OnActiveSectionChanged', best);
            }, { rootMargin: '-40% 0px -45% 0px', threshold: [0, .25, .5, .75, 1] });

            ids.forEach(id => {
                const el = document.getElementById(id);
                if (el) spyObserver.observe(el);
            });
        },
        dispose: () => {
            if (spyObserver) { spyObserver.disconnect(); spyObserver = null; }
        }
    };

    // ---------- انیمیشن ورود ----------
    // هر عنصر .reveal که به DOM اضافه شود خودکار زیر نظر گرفته می‌شود.
    function initReveal() {
        if (reducedMotion() || !('IntersectionObserver' in window)) return;
        root.classList.add('js-reveal');
        const io = new IntersectionObserver((entries) => {
            entries.forEach(e => {
                if (e.isIntersecting) {
                    e.target.classList.add('is-visible');
                    io.unobserve(e.target);
                }
            });
        }, { rootMargin: '0px 0px -8% 0px', threshold: .08 });

        const scan = (node) => {
            if (!(node instanceof Element)) return;
            if (node.matches('.reveal:not(.is-visible)')) io.observe(node);
            node.querySelectorAll('.reveal:not(.is-visible)').forEach(el => io.observe(el));
        };
        new MutationObserver(muts => muts.forEach(m => m.addedNodes.forEach(scan)))
            .observe(document.body, { childList: true, subtree: true });
        scan(document.body);
    }

    // ---------- Google Analytics (بدون Blocking) ----------
    let gaId = null;
    const analytics = {
        init: (measurementId) => {
            if (!measurementId || gaId) return;
            gaId = measurementId;
            window.dataLayer = window.dataLayer || [];
            window.gtag = function () { window.dataLayer.push(arguments); };
            window.gtag('js', new Date());
            window.gtag('config', measurementId, { anonymize_ip: true });
            const load = () => {
                const s = document.createElement('script');
                s.async = true;
                s.src = 'https://www.googletagmanager.com/gtag/js?id=' + encodeURIComponent(measurementId);
                document.head.appendChild(s);
            };
            // بارگذاری بعد از idle تا روی رندر اولیه اثری نگذارد
            if ('requestIdleCallback' in window) requestIdleCallback(load, { timeout: 3000 });
            else setTimeout(load, 1500);
        },
        event: (name, params) => {
            if (gaId && window.gtag) window.gtag('event', name, params || {});
        },
        pageView: (path, title) => {
            if (gaId && window.gtag) window.gtag('event', 'page_view', { page_path: path, page_title: title });
        }
    };

    // ---------- کمکی‌ها ----------
    const ui = {
        scrollToTop: () => window.scrollTo({ top: 0, behavior: reducedMotion() ? 'auto' : 'smooth' }),
        scrollToId: (id) => {
            const el = document.getElementById(id);
            if (!el) return;
            el.scrollIntoView({ behavior: reducedMotion() ? 'auto' : 'smooth', block: 'start' });
            // انتقال Focus برای کاربران صفحه‌خوان
            el.setAttribute('tabindex', '-1');
            el.focus({ preventScroll: true });
        },
        openUrl: (url) => { window.location.href = url; },
        print: () => window.print(),
        isOnline: () => navigator.onLine
    };

    window.resume = { theme, language, scrollSpy, analytics, ui };

    if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', initReveal);
    else initReveal();
})();
