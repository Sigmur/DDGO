(function () {
    // Reports grid scroll geometry to .NET so it can render only the visible slice of rows.
    //
    // Everything is reported in the table's own (unzoomed) coordinate space. `.grid-zoom`
    // carries a CSS `zoom`, while the scroll container `.grid-wrap` sits outside it, so
    // scrollTop/clientHeight arrive in rendered px and have to be divided back down before
    // .NET can turn them into `height:Npx` spacer rows that live inside the zoom.

    const state = new WeakMap();

    const isElement = (x) => x && typeof x === "object" && x.nodeType === 1;

    function zoomOf(zoomEl) {
        if (!isElement(zoomEl)) return 1;
        const z = parseFloat(getComputedStyle(zoomEl).zoom);
        return Number.isFinite(z) && z > 0 ? z : 1;
    }

    function measure(scrollEl, tableEl, zoomEl) {
        const tbody = tableEl?.tBodies?.[0];
        if (!tbody) return null;

        const zoom = zoomOf(zoomEl);

        // Content-box origin of the scroller, in viewport px. clientTop skips its border.
        const contentOriginY =
            scrollEl.getBoundingClientRect().top + scrollEl.clientTop - scrollEl.scrollTop;

        // Distance from the top of the scrollable content down to the first row. Folds in
        // the sticky thead and any borders without having to know their sizes.
        const headerOffset = (tbody.getBoundingClientRect().top - contentOriginY) / zoom;

        // Row height is uniform, which is what makes the window arithmetic work. Averaging
        // across the whole rendered block rather than trusting one row costs the same two
        // rect reads and keeps the estimate sane if a row ever does come out taller.
        // Spacer rows deliberately carry no .data-row class, so they are excluded.
        const rows = tbody.querySelectorAll("tr.data-row");
        let rowH = 0;
        if (rows.length > 0) {
            const first = rows[0].getBoundingClientRect();
            const last = rows[rows.length - 1].getBoundingClientRect();
            rowH = (last.bottom - first.top) / rows.length / zoom;
        }

        return {
            scrollTop: scrollEl.scrollTop / zoom,
            viewport: scrollEl.clientHeight / zoom,
            rowH: rowH,
            headerOffset: headerOffset
        };
    }

    window.gridVirtualizer = {
        start: (scrollEl, tableEl, zoomEl, dotnetRef) => {
            if (!isElement(scrollEl) || !isElement(tableEl) || !dotnetRef) return;

            window.gridVirtualizer.stop(scrollEl);

            let frame = 0;
            const run = () => {
                frame = 0;
                const m = measure(scrollEl, tableEl, zoomEl);
                if (!m) return;
                dotnetRef.invokeMethodAsync("OnGridMetricsChanged", m).catch(() => { });
            };

            // One report per frame at most. .NET drops reports that do not move the
            // window, so a scroll that stays within the overscan costs nothing downstream.
            const schedule = () => {
                if (frame) return;
                frame = requestAnimationFrame(run);
            };

            scrollEl.addEventListener("scroll", schedule, { passive: true });

            // Viewport resizes, zoom breakpoints, and compact-mode row-height changes.
            const ro = new ResizeObserver(schedule);
            ro.observe(scrollEl);
            ro.observe(tableEl);

            state.set(scrollEl, {
                stop: () => {
                    if (frame) cancelAnimationFrame(frame);
                    scrollEl.removeEventListener("scroll", schedule);
                    ro.disconnect();
                }
            });

            schedule();
        },

        // Re-measure on demand, e.g. after .NET changes the row set.
        refresh: (scrollEl, tableEl, zoomEl, dotnetRef) => {
            if (!isElement(scrollEl) || !isElement(tableEl) || !dotnetRef) return;
            const m = measure(scrollEl, tableEl, zoomEl);
            if (m) dotnetRef.invokeMethodAsync("OnGridMetricsChanged", m).catch(() => { });
        },

        // localY is in table space; the scroller is outside the zoom, hence the multiply.
        scrollToLocalY: (scrollEl, zoomEl, localY) => {
            if (!isElement(scrollEl)) return;
            const zoom = zoomOf(zoomEl);
            const target = localY * zoom - scrollEl.clientHeight / 2;
            scrollEl.scrollTo({
                top: Math.max(0, target),
                behavior: "smooth"
            });

            // The row is now at the right offset *inside* the list, but the list itself sits
            // below the hero panels and is usually off screen when the click came from one -
            // scrolling only the inner container left the page looking like nothing happened.
            // Skipped when the list is already mostly on screen, so clicking an item while
            // looking at the list does not yank the page around.
            const rect = scrollEl.getBoundingClientRect();
            const viewportH = window.innerHeight || document.documentElement.clientHeight;
            const onScreen = Math.min(rect.bottom, viewportH) - Math.max(rect.top, 0);

            if (onScreen < Math.min(rect.height, viewportH) * 0.6) {
                scrollEl.scrollIntoView({ behavior: "smooth", block: "start" });
            }
        },

        stop: (scrollEl) => {
            if (!isElement(scrollEl)) return;
            const s = state.get(scrollEl);
            if (s) {
                s.stop();
                state.delete(scrollEl);
            }
        }
    };
})();
