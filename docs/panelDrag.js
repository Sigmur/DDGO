// Hero panel reordering.
//
// All the visual feedback lives here rather than in Blazor state: dragover fires many
// times a second, and a .NET round trip per tick would re-render nine CharacterPanels
// while the pointer is moving. .NET only hears about the drop, once.
//
// dropzone.js owns document-level file-drop handlers that preventDefault and
// stopPropagation in the capture phase; it asks isActive() first so an in-page drag is
// left alone instead of lighting up the .dun drop zone.
window.panelDrag = (function () {
    "use strict";

    const SLOT = "[data-panel-id]";
    const HANDLE = "[data-panel-handle]";
    const MARKS = ["panel-drop-before", "panel-drop-after"];

    let dotNetRef = null;
    let bound = false;
    let dragId = null;
    let target = null;   // { id, before }

    function slotOf(node) {
        // Text nodes have no closest(); drag events can land on one.
        const el = node && node.nodeType === 3 ? node.parentElement : node;
        return el && el.closest ? el.closest(SLOT) : null;
    }

    function idOf(el) {
        const raw = el && el.getAttribute("data-panel-id");
        const n = raw === null ? NaN : parseInt(raw, 10);
        return isNaN(n) ? null : n;
    }

    function clearMarks() {
        document.querySelectorAll("." + MARKS.join(", .")).forEach(function (el) {
            el.classList.remove(MARKS[0], MARKS[1]);
        });
    }

    function mark(slot, before) {
        clearMarks();
        if (slot) slot.classList.add(before ? MARKS[0] : MARKS[1]);
    }

    function reset() {
        dragId = null;
        target = null;
        clearMarks();
        document.querySelectorAll(".panel-dragging").forEach(function (el) {
            el.classList.remove("panel-dragging");
        });
    }

    function onDragStart(e) {
        const from = e.target && e.target.closest ? e.target.closest(HANDLE) : null;
        if (!from) return;

        const slot = slotOf(from);
        const id = idOf(slot);
        if (id === null) return;

        dragId = id;
        target = null;

        try {
            e.dataTransfer.effectAllowed = "move";
            // Firefox refuses to start a drag at all unless the source sets some data.
            e.dataTransfer.setData("text/plain", "ddgo-panel:" + id);
            e.dataTransfer.setDragImage(slot, Math.min(160, slot.offsetWidth / 2), 24);
        } catch (err) { /* setDragImage is optional */ }

        slot.classList.add("panel-dragging");
    }

    function onDragOver(e) {
        if (dragId === null) return;

        // Without this the drop event never fires.
        e.preventDefault();
        if (e.dataTransfer) e.dataTransfer.dropEffect = "move";

        const slot = slotOf(e.target);
        const id = idOf(slot);
        if (id === null || id === dragId) {
            target = null;
            clearMarks();
            return;
        }

        // Which side of the target it lands on, so a panel can be dropped at either end
        // of the row without needing a separate drop zone there.
        const box = slot.getBoundingClientRect();
        const before = (e.clientX - box.left) < box.width / 2;
        if (!target || target.id !== id || target.before !== before) mark(slot, before);
        target = { id: id, before: before };
    }

    function onDrop(e) {
        if (dragId === null) return;

        e.preventDefault();
        e.stopPropagation();

        const from = dragId;
        const to = target;
        reset();

        if (dotNetRef && to) dotNetRef.invokeMethodAsync("ReorderPanel", from, to.id, to.before);
    }

    return {
        init: function (ref) {
            dotNetRef = ref;
            if (bound) return;
            bound = true;

            document.addEventListener("dragstart", onDragStart, true);
            document.addEventListener("dragover", onDragOver, true);
            document.addEventListener("drop", onDrop, true);
            document.addEventListener("dragend", reset, true);
        },

        // dropzone.js checks this before treating a drag as an incoming file.
        isActive: function () { return dragId !== null; },
    };
})();
