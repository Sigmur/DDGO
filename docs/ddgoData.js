// wwwroot/ddgoData.js
//
// Portable import/export of everything this browser remembers about DDGO, so a
// setup can be moved between origins (localhost dev server <-> the published
// GitHub Pages site), which are separate storage scopes and share nothing.
//
// Two places hold state:
//   localStorage           - every "ddgo.*" key (UI state, search history, ...)
//   IndexedDB dropzone_db  - the cached DunDefHeroes.dun bytes + its filename
//
// The FileSystemFileHandle ("lastFileHandle") is deliberately NOT exported: it is
// a live OS handle, is not structured-cloneable into JSON, and is meaningless on
// another machine or origin.

window.ddgoData = (function () {
    const FORMAT = "ddgo-data-bundle";
    const VERSION = 1;
    const LS_PREFIX = "ddgo.";

    // Chunked to avoid blowing the argument limit on multi-MB save files.
    function bytesToBase64(buffer) {
        const bytes = new Uint8Array(buffer);
        let binary = "";
        const chunkSize = 0x8000;
        for (let i = 0; i < bytes.length; i += chunkSize) {
            binary += String.fromCharCode.apply(null, bytes.subarray(i, i + chunkSize));
        }
        return btoa(binary);
    }

    function base64ToBytes(b64) {
        const binary = atob(b64);
        const bytes = new Uint8Array(binary.length);
        for (let i = 0; i < binary.length; i++) bytes[i] = binary.charCodeAt(i);
        return bytes;
    }

    function ddgoKeys() {
        const keys = [];
        for (let i = 0; i < localStorage.length; i++) {
            const key = localStorage.key(i);
            if (key && key.startsWith(LS_PREFIX)) keys.push(key);
        }
        return keys;
    }

    function collectLocalStorage() {
        const out = {};
        for (const key of ddgoKeys()) out[key] = localStorage.getItem(key);
        return out;
    }

    async function buildBundle() {
        const dz = window.dropzone;
        let dun = null;

        try {
            const buf = await dz.idbGet(dz.IDB_KEYS.dunBytes);
            const name = await dz.idbGet(dz.IDB_KEYS.filename);
            if (buf) {
                dun = {
                    filename: (typeof name === "string" && name) ? name : "DunDefHeroes.dun",
                    bytesBase64: bytesToBase64(buf)
                };
            }
        } catch (e) {
            // No cached save file is a valid state - export the settings anyway.
            console.warn("ddgoData: could not read cached save file", e);
        }

        return {
            format: FORMAT,
            version: VERSION,
            exportedAt: new Date().toISOString(),
            source: location.origin + location.pathname,
            localStorage: collectLocalStorage(),
            dun: dun
        };
    }

    return {
        // Returns a short human-readable summary for the status line.
        exportBundle: async function () {
            const bundle = await buildBundle();
            const json = JSON.stringify(bundle);

            const stamp = new Date().toISOString().slice(0, 19).replace(/[:T]/g, "-");
            const fileName = "ddgo-data-" + stamp + ".json";

            // No BOM: this is JSON meant to be re-parsed, not opened in Excel.
            const blob = new Blob([json], { type: "application/json" });
            const url = URL.createObjectURL(blob);
            const a = document.createElement("a");
            a.href = url;
            a.download = fileName;
            a.style.display = "none";
            document.body.appendChild(a);
            a.click();
            a.remove();
            URL.revokeObjectURL(url);

            const settingsCount = Object.keys(bundle.localStorage).length;
            const mb = (json.length / (1024 * 1024)).toFixed(2);
            return bundle.dun
                ? "Exported " + fileName + " - " + settingsCount + " setting(s) + " + bundle.dun.filename + " (" + mb + " MB)."
                : "Exported " + fileName + " - " + settingsCount + " setting(s), no cached save file (" + mb + " MB).";
        },

        // Opens a picker, applies the chosen bundle, and reports what happened.
        // Returns { ok, message, reload } - the caller reloads when reload is true.
        importBundle: async function () {
            const text = await new Promise(function (resolve) {
                const input = document.createElement("input");
                input.type = "file";
                input.accept = ".json,application/json";
                input.style.display = "none";
                document.body.appendChild(input);

                input.onchange = async function () {
                    const file = input.files && input.files[0];
                    input.remove();
                    if (!file) { resolve(null); return; }
                    resolve(await file.text());
                };
                // Cancelling a file dialog fires no event in some browsers; the
                // promise then never settles and no import happens, which is the
                // same outcome as cancelling.
                input.click();
            });

            if (text == null) return { ok: false, message: "Import cancelled.", reload: false };

            let bundle;
            try {
                // Tolerate a leading UTF-8 BOM in case an editor re-saved the file.
                bundle = JSON.parse(text.replace(/^﻿/, ""));
            } catch (e) {
                return { ok: false, message: "That file is not valid JSON.", reload: false };
            }

            if (!bundle || bundle.format !== FORMAT) {
                return { ok: false, message: "That file is not a DDGO data bundle.", reload: false };
            }
            if (typeof bundle.version === "number" && bundle.version > VERSION) {
                return {
                    ok: false,
                    message: "That bundle was made by a newer version (v" + bundle.version + "); this build understands up to v" + VERSION + ".",
                    reload: false
                };
            }

            const notes = [];

            // Settings: replace wholesale, so leftover keys cannot survive and mix
            // with the imported set.
            const incoming = (bundle.localStorage && typeof bundle.localStorage === "object")
                ? bundle.localStorage
                : {};
            for (const key of ddgoKeys()) localStorage.removeItem(key);
            let settingsCount = 0;
            for (const entry of Object.entries(incoming)) {
                if (typeof entry[1] === "string") {
                    localStorage.setItem(entry[0], entry[1]);
                    settingsCount++;
                }
            }
            notes.push(settingsCount + " setting(s)");

            const dz = window.dropzone;
            if (bundle.dun && typeof bundle.dun.bytesBase64 === "string") {
                try {
                    const bytes = base64ToBytes(bundle.dun.bytesBase64);
                    const name = (typeof bundle.dun.filename === "string" && bundle.dun.filename)
                        ? bundle.dun.filename
                        : "DunDefHeroes.dun";

                    await dz.idbSet(dz.IDB_KEYS.dunBytes, bytes.buffer);
                    await dz.idbSet(dz.IDB_KEYS.filename, name);

                    // A stale handle would be re-read from disk on startup and
                    // silently win over the bytes we just imported.
                    await dz.idbDelete(dz.IDB_KEYS.handle);

                    notes.push(name);
                } catch (e) {
                    console.error("ddgoData: failed to restore save file", e);
                    return {
                        ok: false,
                        message: "Settings were imported but the save file could not be restored.",
                        reload: true
                    };
                }
            } else {
                notes.push("no save file in bundle (kept the current one)");
            }

            return { ok: true, message: "Imported " + notes.join(" + ") + ". Reloading...", reload: true };
        },

        // Wipes everything this origin remembers about DDGO: every "ddgo.*" localStorage
        // key and the whole dropzone_db object store (cached save bytes, its filename and
        // the FileSystemFileHandle). Returns a summary for the status line.
        //
        // The store is cleared key by key rather than with deleteDatabase: the helpers in
        // dropzone.js open a fresh connection per call and never close them, so a delete
        // would block on those open connections and never settle.
        clearAll: async function () {
            const keys = ddgoKeys();
            for (const key of keys) localStorage.removeItem(key);

            let files = 0;
            try {
                const dz = window.dropzone;
                for (const key of Object.values(dz.IDB_KEYS)) {
                    if (await dz.idbGet(key) !== undefined) files++;
                    await dz.idbDelete(key);
                }
            } catch (e) {
                console.warn("ddgoData: could not clear the cached save file", e);
                return {
                    ok: false,
                    message: "Settings were cleared but the cached save file could not be removed.",
                    reload: true
                };
            }

            return {
                ok: true,
                message: "Cleared " + keys.length + " setting(s)"
                    + (files > 0 ? " and the cached save file" : "")
                    + ". Reloading...",
                reload: true
            };
        },

        reload: function () { location.reload(); }
    };
})();
