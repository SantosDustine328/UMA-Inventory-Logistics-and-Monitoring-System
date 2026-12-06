const ICONS = {
    grid: '<rect x="3" y="3" width="7" height="7" rx="1"/><rect x="14" y="3" width="7" height="7" rx="1"/><rect x="14" y="14" width="7" height="7" rx="1"/><rect x="3" y="14" width="7" height="7" rx="1"/>',
    archive: '<rect x="2" y="3" width="20" height="5" rx="1"/><path d="M4 8v11a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8M10 12h4"/>',
    sprout: '<path d="M7 20h10M10 20c5.5-2.5.8-6.4 3-10"/><path d="M9.5 9.4c1.1.8 1.8 2.2 2.3 3.7-2 .4-3.5.4-4.8-.3-1.2-.6-2.3-1.9-3-4.2 2.8-.5 4.4 0 5.5.8z"/><path d="M14.1 6a7 7 0 0 0-1.1 4c1.9-.1 3.3-.6 4.3-1.4 1-1 1.6-2.3 1.7-4.6-2.7.1-4 1-4.9 2z"/>',
    truck: '<path d="M14 18V6a2 2 0 0 0-2-2H4a2 2 0 0 0-2 2v11a1 1 0 0 0 1 1h2M15 18H9"/><path d="M19 18h2a1 1 0 0 0 1-1v-3.65a1 1 0 0 0-.22-.62l-3.48-4.35A1 1 0 0 0 17.52 8H14"/><circle cx="17" cy="18" r="2"/><circle cx="7" cy="18" r="2"/>',
    bell: '<path d="M6 8a6 6 0 0 1 12 0c0 7 3 9 3 9H3s3-2 3-9M10.3 21a1.94 1.94 0 0 0 3.4 0"/>',
    users: '<path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2"/><circle cx="9" cy="7" r="4"/><path d="M22 21v-2a4 4 0 0 0-3-3.87M16 3.13a4 4 0 0 1 0 7.75"/>',
    user: '<circle cx="12" cy="8" r="4"/><path d="M4 21a8 8 0 0 1 16 0"/>',
    "user-plus": '<path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2"/><circle cx="9" cy="7" r="4"/><path d="M19 8v6M22 11h-6"/>',
    search: '<circle cx="11" cy="11" r="7"/><path d="m21 21-4.3-4.3"/>',
    calendar: '<rect x="3" y="4" width="18" height="18" rx="2"/><path d="M16 2v4M8 2v4M3 10h18"/>',
    "chevron-down": '<path d="m6 9 6 6 6-6"/>',
    "plus-circle": '<circle cx="12" cy="12" r="10"/><path d="M8 12h8M12 8v8"/>',
    alert: '<path d="m21.73 18-8-14a2 2 0 0 0-3.48 0l-8 14A2 2 0 0 0 4 21h16a2 2 0 0 0 1.73-3"/><path d="M12 9v4M12 17h.01"/>',
    clock: '<circle cx="12" cy="12" r="10"/><path d="M12 6v6l4 2"/>',
    "check-circle": '<circle cx="12" cy="12" r="10"/><path d="m9 12 2 2 4-4"/>',
    gauge: '<path d="m12 14 4-4"/><path d="M3.34 19a10 10 0 1 1 17.32 0"/>',
    refresh: '<path d="M3 12a9 9 0 0 1 9-9 9.75 9.75 0 0 1 6.74 2.74L21 8"/><path d="M21 3v5h-5"/><path d="M21 12a9 9 0 0 1-9 9 9.75 9.75 0 0 1-6.74-2.74L3 16"/><path d="M8 16H3v5"/>',
    radio: '<path d="M4.9 19.1C1 15.2 1 8.8 4.9 4.9"/><path d="M7.8 16.2c-2.3-2.3-2.3-6.1 0-8.5"/><circle cx="12" cy="12" r="2"/><path d="M16.2 7.8c2.3 2.3 2.3 6.1 0 8.5"/><path d="M19.1 4.9C23 8.8 23 15.1 19.1 19"/>',
    "arrow-right": '<path d="M5 12h14M12 5l7 7-7 7"/>',
    edit: '<path d="M12 20h9"/><path d="M16.5 3.5a2.12 2.12 0 0 1 3 3L7 19l-4 1 1-4Z"/>',
    trash: '<path d="M3 6h18M8 6V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2m3 0v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6"/><path d="M10 11v6M14 11v6"/>',
    receipt: '<path d="M4 2v20l2-1 2 1 2-1 2 1 2-1 2 1 2-1 2 1V2l-2 1-2-1-2 1-2-1-2 1-2-1-2 1Z"/><path d="M16 8h-6a2 2 0 1 0 0 4h4a2 2 0 1 1 0 4H8M12 17.5v-11"/>',
    book: '<path d="M4 19.5A2.5 2.5 0 0 1 6.5 17H20"/><path d="M6.5 2H20v20H6.5A2.5 2.5 0 0 1 4 19.5v-15A2.5 2.5 0 0 1 6.5 2z"/>',
    history: '<path d="M3 12a9 9 0 1 0 9-9 9.75 9.75 0 0 0-6.74 2.74L3 8"/><path d="M3 3v5h5"/><path d="M12 7v5l4 2"/>',
};

const icon = (name) => `<svg class="i" viewBox="0 0 24 24" aria-hidden="true">${ICONS[name]}</svg>`;

// ---------- Who is logged in (the server still checks everything; this only shapes the screen) ----------
const USER = (() => { try { return JSON.parse(localStorage.getItem("uma-user")); } catch (e) { return null; } })();
const IS_ADMIN = !!(USER && USER.admin);
const ON_LOGIN = location.pathname.toLowerCase().endsWith("/login.html");
if (!USER && !ON_LOGIN) location.replace("/HTML/login.html");

// ---------- Top bar (same on every page) ----------

(function buildNav() {
    const nav = document.querySelector("nav");
    if (!nav) return;

    const links = [
        ["dashboard", "index.html", "grid", "Dashboard"],
        ["inventory", "inventory.html", "archive", "Inventory"],
        ["farmers", "farmers.html", "sprout", "Farmers"],
        ["logistics", "logistics.html", "truck", "Logistics"],
        ["alerts", "alerts.html", "bell", "Alerts"],
        ["users", "users.html", "users", "Users"],
        ["catalog", "catalog.html", "book", "Catalog"],
        ["history", "history.html", "history", "History"],
    ];

    const safe = (t) => String(t ?? "").replace(/[&<>"]/g, (c) => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;" }[c]));
    const staffPages = ["inventory", "logistics"];

    nav.innerHTML =
        `<div class="logo"><img src="../Images/logo_nav.jpg" alt="UMA logo"></div>` +
        links.filter(([key]) => IS_ADMIN || staffPages.includes(key)).map(([key, href, ico, label]) =>
            `<a href="${href}" class="${key === nav.dataset.active ? "on" : ""}">${icon(ico)} ${label}` +
            `${key === "alerts" ? ' <span class="bd" hidden>0</span>' : ""}</a>`
        ).join("") +
        `<div class="me"><div><div>${safe(USER?.name)}</div><small>${safe(USER?.role)}</small></div><div class="av">${icon("user")}</div>` +
        `<button type="button" class="logout" data-logout>Log out</button></div>`;
})();

// ---------- Helpers ----------
const $ = (s) => document.querySelector(s);
const esc = (s) => String(s ?? "").replace(/[&<>"]/g, (c) => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;" }[c]));
const n1 = (n) => Math.round(n * 10) / 10;
const pill = (text, cls = "") => `<span class="pill ${cls}">${text}</span>`;
const bar = (pct, cls = "") => `<div class="bar"><i class="${cls}" style="width:${Math.max(0, Math.min(100, pct))}%"></i></div>`;
const emptyNote = (text) => `<div class="empty-note">${text}</div>`;

// The lists each page loaded (farmers, staff), so the Edit button can find the record it belongs to
const RECORDS = {};

// Edit + Delete buttons shown at the end of a row
const rowButtons = (kind, id, name) => `
    <span class="row-btns">
        <button class="icon-btn" data-edit="${kind}" data-id="${id}" title="Edit ${esc(name)}" aria-label="Edit ${esc(name)}">${icon("edit")}</button>
        <button class="icon-btn danger" data-delete="${kind}" data-id="${id}" data-name="${esc(name)}" title="Delete ${esc(name)}" aria-label="Delete ${esc(name)}">${icon("trash")}</button>
    </span>`;
const init = (name) => name.split(/\s+/).map((w) => w[0]).join("").slice(0, 2).toUpperCase();
const ageText = (a) => (a === 0 ? "Today" : a + (a === 1 ? " day" : " days"));
const STATUS = { Spoiling: "rd", "Sell soon": "a", Fresh: "ok" };

const ymd = (d) => d.toLocaleDateString("en-CA");
function dayLabel(s) {
    const day = (n) => ymd(new Date(Date.now() + n * 864e5));
    if (s === day(0)) return "Today";
    if (s === day(-1)) return "Yesterday";
    if (s === day(1)) return "Tomorrow";
    return new Date(s + "T00:00").toLocaleDateString("en-US", { month: "short", day: "numeric" });
}
const clock = (s) => new Date(s.replace(" ", "T")).toLocaleTimeString("en-US", { hour: "2-digit", minute: "2-digit" });


function toast(message, kind = "ok") {
    let box = document.querySelector(".toasts");
    if (!box) {
        box = document.createElement("div");
        box.className = "toasts";
        box.setAttribute("role", "status");
        box.setAttribute("aria-live", "polite");
        document.body.append(box);
    }
    const t = document.createElement("div");
    t.className = "toast " + kind;
    t.textContent = (kind === "ok" ? "✓ " : "⚠ ") + message;
    box.append(t);
    requestAnimationFrame(() => t.classList.add("show"));
    setTimeout(() => {
        t.classList.remove("show");
        setTimeout(() => t.remove(), 300);
    }, kind === "err" ? 6000 : 3000);
}

async function api(url, method, body) {
    let res;
    try {
        res = await fetch(url, method ? { method, headers: { "Content-Type": "application/json" }, body: body && JSON.stringify(body) } : undefined);
    } catch (e) {
        throw new Error("Can’t reach the server. Check your connection and try again.");
    }
    const data = await res.json().catch(() => ({}));
    if (res.status === 401 && !ON_LOGIN) {
        try { localStorage.removeItem("uma-user"); } catch (e) { }
        location.replace("/HTML/login.html");
        return new Promise(() => { });   // the page is leaving; show nothing in the meantime
    }
    if (!res.ok) throw new Error(data.error || "Something went wrong. Please try again.");
    return data;
}


try {
    const cached = Number(localStorage.getItem("uma-alerts")) || 0;
    document.querySelectorAll(".bd").forEach((b) => { b.textContent = cached; b.hidden = !cached; });
} catch (e) { }

// ---------- Search box, mobile menu, light/dark switch ----------
// Live search: filters the rows of every table on the page as you type.
// Tables marked data-managed (the Dashboard activity list) do their own filtering.
document.addEventListener("input", function (e) {
    if (!e.target.matches(".hd input.in")) return;
    var q = e.target.value.trim().toLowerCase();

    document.querySelectorAll("table:not([data-managed]) tbody").forEach(function (body) {
        var old = body.querySelector(".no-match");
        if (old) old.remove();

        var shown = 0;
        body.querySelectorAll("tr").forEach(function (row) {
            row.hidden = q !== "" && !row.textContent.toLowerCase().includes(q);
            if (!row.hidden) shown++;
        });

        if (q !== "" && shown === 0) {
            var cols = body.closest("table").querySelectorAll("thead th").length || 1;
            var msg = document.createElement("tr");
            msg.className = "no-match";
            msg.innerHTML = '<td colspan="' + cols + '">No results for “' + esc(q) + '”</td>';
            body.appendChild(msg);
        }
    });
});

// Mobile menu button
(function () {
    var nav = document.querySelector("nav");
    if (!nav) return;

    var btn = document.createElement("button");
    btn.type = "button";
    btn.className = "menu-btn";
    btn.setAttribute("aria-label", "Toggle menu");
    btn.setAttribute("aria-expanded", "false");
    btn.innerHTML = "<span></span><span></span><span></span>";

    var logo = nav.querySelector(".logo");
    if (logo) {
        logo.after(btn);
    } else {
        nav.prepend(btn);
    }

    function setOpen(open) {
        nav.classList.toggle("open", open);
        btn.setAttribute("aria-expanded", open ? "true" : "false");
    }

    btn.addEventListener("click", function () {
        setOpen(!nav.classList.contains("open"));
    });

    document.addEventListener("keydown", function (e) {
        if (e.key === "Escape") setOpen(false);
    });

    window.addEventListener("resize", function () {
        if (window.innerWidth > 760) setOpen(false);
    });
})();

// Light / Dark mode switch (icons only, remembers the choice)
(function () {
    var KEY = "uma-theme";
    var root = document.documentElement;
    var box, btnLight, btnDark;

    function savedTheme() {
        try { return localStorage.getItem(KEY); } catch (e) { return null; }
    }

    function systemTheme() {
        return window.matchMedia && window.matchMedia("(prefers-color-scheme: dark)").matches ? "dark" : "light";
    }

    function currentTheme() {
        return root.getAttribute("data-theme") || systemTheme();
    }

    function update() {
        if (!box) return;
        var dark = currentTheme() === "dark";
        btnLight.setAttribute("aria-pressed", dark ? "false" : "true");
        btnDark.setAttribute("aria-pressed", dark ? "true" : "false");
        btnLight.classList.toggle("active", !dark);
        btnDark.classList.toggle("active", dark);
    }

    function setTheme(theme) {
        root.setAttribute("data-theme", theme);
        try { localStorage.setItem(KEY, theme); } catch (e) { }
        update();
    }

    function makeBtn(icon, label, theme) {
        var b = document.createElement("button");
        b.type = "button";
        b.innerHTML = '<span class="ti" aria-hidden="true">' + icon + "</span>";   // icon only, no text
        b.title = "Switch to " + label.toLowerCase() + " mode";
        b.setAttribute("aria-label", b.title);
        b.addEventListener("click", function () { setTheme(theme); });
        return b;
    }

    var saved = savedTheme();
    if (saved === "light" || saved === "dark") root.setAttribute("data-theme", saved);

    document.addEventListener("DOMContentLoaded", function () {
        var nav = document.querySelector("nav");
        if (!nav) return;

        box = document.createElement("div");
        box.className = "theme-sw";
        box.setAttribute("role", "group");
        box.setAttribute("aria-label", "Color theme");
        btnLight = makeBtn("\u2600", "Light", "light");
        btnDark = makeBtn("\u263E", "Dark", "dark");
        box.appendChild(btnLight);
        box.appendChild(btnDark);

        var me = nav.querySelector(".me");
        if (me) nav.insertBefore(box, me);
        else nav.appendChild(box);

        update();
    });

    // If the user never chose, follow the device setting live
    if (window.matchMedia) {
        var mq = window.matchMedia("(prefers-color-scheme: dark)");
        var onChange = function () { update(); };
        if (mq.addEventListener) mq.addEventListener("change", onChange);
    }
})();

// ---------- Pop-up forms (Stock In, Add Farmer, ...) ----------
const KG = 'min="0.1" max="10000" step="any"';
const PRICE = 'min="0.1" max="1000" step="any"';
const PIN = 'inputmode="numeric" pattern="[0-9]{4}" maxlength="4" autocomplete="new-password" title="4 digits"';
const PHONE = 'inputmode="tel" data-phone placeholder="0912-345-6789" pattern="09[0-9]{2}-[0-9]{3}-[0-9]{4}" title="Mobile number like 0912-345-6789"';
// Text rules checked in the browser (see "data-person" below); the server checks them again
const PERSON = (max) => `minlength="2" maxlength="${max}" data-person`;        // buyer name
const TEXT = (max) => `minlength="2" maxlength="${max}"`;

// 09123456789 -> 0912-345-6789 (also accepts +63 / 63 numbers)
function formatPhone(raw) {
    let digits = String(raw).replace(/\D/g, "");
    if (digits.startsWith("63") && digits.length > 11) digits = "0" + digits.slice(2);
    digits = digits.slice(0, 11);
    return [digits.slice(0, 4), digits.slice(4, 7), digits.slice(7)].filter(Boolean).join("-");
}

const FORMS = {
    stock_in: {
        title: "Stock In", done: "Stock in saved",
        f: [
            ["farmer_id", "Farmer", "farmers"],
            ["vegetable_id", "Vegetable", "vegetables"],
            ["staff_id", "Received by", "staff"],
            ["date_received", "Date received", "date"],
            ["quantity_kg", "Quantity (kg)", "number", KG],
            ["quality_grade", "Quality grade", ["A", "B", "C"]],
            ["price_per_kg", "Price per kg (₱)", "number", PRICE],
        ],
    },
    stock_out: {
        title: "Stock Out", done: "Stock out saved",
        f: [
            ["vegetable_id", "Vegetable", "vegetables"],
            ["buyer_id", "Buyer", "buyers"],
            ["staff_id", "Handled by", "staff"],
            ["date_sold", "Date sold", "date"],
            ["quantity_kg", "Quantity (kg)", "number", KG],
            ["price_per_kg", "Price per kg (₱)", "number", PRICE],
        ],
    },
    reject: {
        title: "Log Reject", done: "Reject logged",
        f: [
            ["stock_in_id", "Batch (oldest first)", "batches"],
            ["quantity_kg", "Reject weight (kg)", "number", KG],
            ["reason", "Reason", "text", TEXT(200)],
        ],
    },
    farmer: {
        title: "Add Farmer", done: "Farmer added", editTitle: "Edit Farmer", updated: "Farmer updated", key: "farmer_id",
        f: [
            ["name", "Name", "text", TEXT(100)],
            ["contact_number", "Contact number", "text", PHONE],
            ["farm_location", "Farm location", "text", TEXT(150)],
            ["harvest_schedule", "Harvest schedule", "text", 'maxlength="100" placeholder="Mon & Thu, 06:00 AM"'],
            ["reliability_rating", "Reliability rating (0–100)", "number", 'min="0" max="100" step="1"'],
        ],
    },
    staff: {
        title: "Add User", done: "User added", editTitle: "Edit User", updated: "User updated", key: "staff_id",
        f: [
            ["name", "Name", "text", TEXT(100)],
            ["role", "Role", "text", TEXT(100)],
            ["contact", "Contact", "text", PHONE],
            ["pin", "PIN", "text", PIN],
        ],
    },
    vegetable: {
        title: "Add Vegetable", done: "Vegetable added", editTitle: "Edit Vegetable", updated: "Vegetable updated", key: "vegetable_id",
        f: [
            ["name", "Vegetable", "veg_name"],
            ["category", "Category", "text", 'readonly tabindex="-1" placeholder="Filled in when you choose the vegetable"'],
            ["shelf_life_days", "Shelf life (days)", "number", 'min="1" max="90" step="1" placeholder="e.g. 5"'],
        ],
    },
    buyer: {
        title: "Add Buyer", done: "Buyer added", editTitle: "Edit Buyer", updated: "Buyer updated", key: "buyer_id",
        f: [
            ["name", "Name", "text", PERSON(100)],
            ["buyer_type", "Buyer type", "buyer_type"],
            ["contact_info", "Contact number", "text", PHONE],
        ],
    },
    delivery: {
        title: "New Pick-up", done: "Pick-up scheduled", editTitle: "Edit Pick-up", updated: "Pick-up updated", key: "delivery_id",
        f: [
            "Delivery information",
            ["farmer_id", "Farmer / Supplier", "farmers"],
            ["vegetable_id", "Vegetable being picked up", "vegetables"],
            ["pickup", "Pickup location", "pickup"],
            ["delivery_destination", "Delivery destination", "destinations"],
            "Transportation information",
            ["staff_id", "Assigned driver", "drivers"],
            ["vehicle_used", "Vehicle", ["Multicab", "Tricycle Sidecar", "Truck"]],
            ["estimated_distance_km", "Road distance (km)", "number", 'min="0.01" max="1000" step="0.01" placeholder="e.g. 12.5"'],
            ["duration", "Estimated delivery duration", "duration"],
            ["travel_days", "Expected travel (days)", "number", 'min="0" max="30" step="1" placeholder="Calculated automatically"'],
            "Schedule information",
            ["scheduled_time", "Scheduled pickup date and time", "datetime-local"],
        ],
    },
};
let META;
// ---------- Hardcoded distance estimate (no online map or API) ----------
// Each province is one point (its capital, roughly). Distance = straight line between the two points x ROAD_FACTOR, because roads are not straight.
// Pickup places are written like "Bustos, Bulacan", so the province is the part after the comma.
const ROAD_FACTOR = 1.35;
const SAME_PROVINCE_KM = 20;   // pickup and destination in the same province: a typical trip inside the province
const PROVINCE_COORDS = {
    "ilocos norte": [18.1978, 120.5936], "ilocos sur": [17.5747, 120.3869], "la union": [16.6159, 120.3209], "pangasinan": [16.0214, 120.2318],
    "cagayan": [17.6132, 121.7270], "isabela": [17.1489, 121.8897], "nueva vizcaya": [16.4833, 121.1500], "quirino": [16.5167, 121.5167],
    "abra": [17.5958, 120.6178], "apayao": [18.0167, 121.1833], "benguet": [16.4565, 120.5893], "ifugao": [16.7833, 121.1167], "kalinga": [17.4189, 121.4443], "mountain province": [17.0872, 120.9769],
    "aurora": [15.7586, 121.5617], "bataan": [14.6761, 120.5360], "bulacan": [14.8527, 120.8160], "nueva ecija": [15.4900, 121.0000], "pampanga": [15.0286, 120.6898], "tarlac": [15.4755, 120.5963], "zambales": [15.3276, 119.9783],
    // nearby provinces, in case a farm is located there
    "metro manila": [14.5995, 120.9842], "rizal": [14.5864, 121.1760], "laguna": [14.2810, 121.4161], "cavite": [14.4297, 120.9367], "batangas": [13.7565, 121.0583],
};
function provinceCoords(place) {
    const text = String(place || "").toLowerCase().trim();
    const lastPart = text.split(",").pop().trim();
    if (PROVINCE_COORDS[lastPart]) return [lastPart, PROVINCE_COORDS[lastPart]];
    const found = Object.keys(PROVINCE_COORDS).sort((a, b) => b.length - a.length).find((k) => text.includes(k));
    return found ? [found, PROVINCE_COORDS[found]] : null;
}
// Estimated road distance in km (one decimal), or null when a place is not in the table
function estimateRoadKm(pickup, destination) {
    const a = provinceCoords(pickup), b = provinceCoords(destination);
    if (!a || !b) return null;
    if (a[0] === b[0]) return SAME_PROVINCE_KM;
    const rad = (d) => d * Math.PI / 180;
    const [lat1, lon1] = a[1], [lat2, lon2] = b[1];
    const h = Math.sin(rad(lat2 - lat1) / 2) ** 2 + Math.cos(rad(lat1)) * Math.cos(rad(lat2)) * Math.sin(rad(lon2 - lon1) / 2) ** 2;
    const straight = 2 * 6371 * Math.asin(Math.sqrt(h));
    return Math.max(1, Math.round(straight * ROAD_FACTOR * 10) / 10);
}

// ---------- Real road distance from free, open-source services (no API key) ----------
// Nominatim (OpenStreetMap) finds the pickup town; OSRM works out the driving route. If either is unreachable, the offline estimate above is used.
// Both are public community servers meant for light use. For heavy use, run your own OSRM server.
const ROUTE_CACHE = new Map();
async function fetchJson(url, ms = 7000) {
    const ctl = new AbortController();
    const timer = setTimeout(() => ctl.abort(), ms);
    try {
        const res = await fetch(url, { signal: ctl.signal });
        if (!res.ok) throw new Error("HTTP " + res.status);
        return await res.json();
    } finally { clearTimeout(timer); }
}
async function roadRouteKm(pickupText, destinationProvince) {
    const key = pickupText + "|" + destinationProvince;
    if (ROUTE_CACHE.has(key)) return ROUTE_CACHE.get(key);
    const dest = provinceCoords(destinationProvince);   // the destination is a province, so the route ends at its main town
    if (!dest) throw new Error("unknown destination");
    let from = null;
    try {
        const found = await fetchJson(`https://nominatim.openstreetmap.org/search?format=json&limit=1&countrycodes=ph&q=${encodeURIComponent(pickupText + ", Philippines")}`);
        if (found && found[0]) from = [Number(found[0].lat), Number(found[0].lon)];
    } catch (e) { /* fall back to the province point below */ }
    if (!from) {
        const own = provinceCoords(pickupText);
        if (!own) throw new Error("unknown pickup place");
        from = own[1];
    }
    const route = await fetchJson(`https://router.project-osrm.org/route/v1/driving/${from[1]},${from[0]};${dest[1][1]},${dest[1][0]}?overview=false`);
    const meters = route && route.routes && route.routes[0] && route.routes[0].distance;
    if (!(meters > 0)) throw new Error("no route");
    const km = Math.max(1, Math.round(meters / 100) / 10);
    ROUTE_CACHE.set(key, km);
    return km;
}

// Used only if the server did not send its own lists (the real ones live in Data/Logic.cs)
const FALLBACK_CATEGORIES = [
    { name: "Leafy", min: 1, max: 7, examples: "pechay, kangkong, lettuce, mustasa" },
    { name: "Cabbage family", min: 3, max: 30, examples: "cabbage, cauliflower, broccoli" },
    { name: "Fruiting", min: 2, max: 14, examples: "tomato, eggplant, ampalaya, sili, okra" },
    { name: "Legume", min: 2, max: 10, examples: "sitaw, green beans, peas" },
    { name: "Gourd & squash", min: 3, max: 60, examples: "upo, sayote, patola, kalabasa" },
    { name: "Root & tuber", min: 3, max: 60, examples: "carrots, radish, potato, camote" },
    { name: "Bulb & allium", min: 3, max: 90, examples: "onion, garlic, spring onion" },
    { name: "Herb & spice", min: 2, max: 30, examples: "basil, lemongrass, ginger" },
];
const FALLBACK_BUYER_TYPES = ["Public market", "Sari-sari store", "Restaurant / Carinderia", "Grocery / Supermarket", "Wholesaler / Trader", "Hotel / Catering", "School / Hospital / Institution", "Individual / Household"];
// Used only if the server did not send its own list (the real list lives in Data/Logic.cs)
const FALLBACK_DESTINATIONS = [
    { region: "Ilocos Region", places: ["Ilocos Norte", "Ilocos Sur", "La Union", "Pangasinan"] },
    { region: "Cagayan Valley", places: ["Cagayan", "Isabela", "Nueva Vizcaya", "Quirino"] },
    { region: "Cordillera (CAR)", places: ["Abra", "Apayao", "Benguet", "Ifugao", "Kalinga", "Mountain Province"] },
    { region: "Central Luzon", places: ["Aurora", "Bataan", "Bulacan", "Nueva Ecija", "Pampanga", "Tarlac", "Zambales"] },
];

// Same rule as the server: a trip as long as the shelf life = "Will spoil"; half of it or more = "Risky"
const tripRisk = (days, shelf) => days >= shelf ? "Will spoil" : days * 2 >= shelf ? "Risky" : null;
// Estimated delivery time: distance / speed + allowance, rounded to the nearest 15 minutes. Same rule as the server (Logic.EstimateMinutes).
// Expected travel days from the trip duration: 0 = same day, 1 = next day. A driver can drive about maxHours in one day. Same rule as the server (Logic.TravelDays).
const tripDays = (minutes, maxHours) => Math.max(0, Math.ceil(minutes / 60 / maxHours) - 1);
const estimateMinutes = (km, speed, allowance) => Math.max(15, Math.round((km * 60 / speed + allowance) / 15) * 15);
function durationText(mins) {
    const h = Math.floor(mins / 60), m = mins % 60;
    const parts = [];
    if (h) parts.push(`${h} hour${h === 1 ? "" : "s"}`);
    if (m) parts.push(`${m} minutes`);
    return "Approximately " + parts.join(" and ");
}

async function openForm(name, record = null) {

    const cfg = FORMS[name];
    META = await api("/api/meta");

    const field = (item) => {
        if (typeof item === "string") return `<div style="font-weight:700;font-size:12px;letter-spacing:.06em;text-transform:uppercase;color:var(--g2);margin:16px 0 0">${item}</div>`;
        const [key, label, kind, attrs = ""] = item;
        if (key === "staff_id" && !IS_ADMIN) return "";   // the server fills in the logged-in user
        let input;
        if (Array.isArray(kind)) {
            const choose = key === "vehicle_used" ? '<option value="">Choose a vehicle…</option>' : "";
            input = `<select class="in" name="${key}"${choose ? " required" : ""}>${choose}${kind.map((o) => `<option>${o}</option>`).join("")}</select>`;
        } else if (kind === "pickup") {
            input = '<input class="in" data-pickup readonly tabindex="-1" placeholder="Choose a farmer first">';
        } else if (kind === "duration") {
            input = '<div data-duration style="min-height:20px;font-size:14px;font-weight:600"></div><small class="mut">Estimate only. Actual time depends on road conditions, traffic, weather, and loading and unloading.</small>';
        } else if (kind === "veg_name") {
            // Only vegetables from the server's list can be added, grouped by category
            const groups = {};
            (META.known_vegetables || []).forEach((v) => { (groups[v.category] = groups[v.category] || []).push(v.name); });
            input = `<select class="in" name="${key}" required><option value="">Choose a vegetable…</option>` +
                Object.keys(groups).map((c) => `<optgroup label="${esc(c)}">${groups[c].map((n) => `<option value="${esc(n)}">${esc(n)}</option>`).join("")}</optgroup>`).join("") + "</select>";
        } else if (kind === "buyer_type") {
            input = `<select class="in" name="${key}" required><option value="">Choose a buyer type…</option>` +
                (META.buyer_types || FALLBACK_BUYER_TYPES).map((t) => `<option value="${esc(t)}">${esc(t)}</option>`).join("") + "</select>";
        } else if (kind === "destinations") {
            // Northern & Central Luzon only, grouped by region
            input = `<select class="in" name="${key}" required><option value="">Choose a destination…</option>` +
                (META.destinations || FALLBACK_DESTINATIONS).map((g) => `<optgroup label="${esc(g.region)}">${g.places.map((p) => `<option value="${esc(p)}">${esc(p)}</option>`).join("")}</optgroup>`).join("") +
                "</select>";
        } else if (META[kind]) {
            const options = META[kind].length
                ? (kind === "drivers" ? '<option value="">Choose a driver…</option>' : "") + META[kind].map((o) => `<option value="${o.id}">${esc(o.name)}</option>`).join("")
                : `<option value="">${kind === "drivers" ? "No available drivers found." : "None available"}</option>`;
            input = `<select class="in" name="${key}" required>${options}</select>`;
        } else {
            const monthAgo = new Date(); monthAgo.setDate(monthAgo.getDate() - 30);   // the server accepts dates from the last 30 days only
            const extra = kind === "date" ? `value="${ymd(new Date())}" min="${ymd(monthAgo)}" max="${ymd(new Date())}"` : "";
            input = `<input class="in" name="${key}" type="${kind}" ${attrs} ${extra} required>`;
        }
        return `<label>${label}${input}</label>`;
    };

    const modal = document.createElement("div");
    modal.className = "modal";
    modal.innerHTML = `
        <form class="mbox">
            <h2>${record ? cfg.editTitle : cfg.title}</h2>
            ${cfg.f.map(field).join("")}
            ${name === "delivery" ? '<div data-trip-note style="min-height:20px;font-size:13px"></div>' : ""}
            <div class="err" role="alert"></div>
            <div class="acts">
                <button type="button" class="btn o" data-close>Cancel</button>
                <button class="btn">Save</button>
            </div>
        </form>`;
    document.body.append(modal);

    const form = modal.querySelector("form");

    // New pick-up: warn straight away when the trip is too long for the vegetable
    const tripNote = modal.querySelector("[data-trip-note]");
    if (tripNote) {
        const showTripNote = () => {
            const veg = (META.vegetables || []).find((v) => String(v.id) === form.elements.vegetable_id.value);
            const days = form.elements.travel_days.value;
            const risk = veg && days !== "" ? tripRisk(Number(days), veg.shelf) : null;
            const life = veg ? `${veg.shelf} day${veg.shelf === 1 ? "" : "s"}` : "";
            tripNote.innerHTML = risk === "Will spoil"
                ? `${pill("Will spoil on the way", "rd")} ${esc(veg.name)} lasts only ${life}, but the trip takes ${esc(days)}.`
                : risk === "Risky"
                    ? `${pill("Risky trip", "a")} The trip uses up half or more of ${esc(veg.name)}’s ${life} shelf life.`
                    : "";
        };
        form.addEventListener("input", showTripNote);
        form.addEventListener("change", showTripNote);
        showTripNote();

    }
    // New pick-up: show the farmer's farm location as the pickup place, and the estimated delivery time
    const pickupBox = modal.querySelector("[data-pickup]");
    if (pickupBox) {
        const showPickup = () => {
            const farmer = (META.farmers || []).find((f) => String(f.id) === form.elements.farmer_id.value);
            pickupBox.value = farmer ? farmer.loc : "";
        };
        form.elements.farmer_id.addEventListener("change", showPickup);
        showPickup();
    }
    // New pick-up: fill in the distance when the farmer or the destination is chosen
    let loadingRecord = !!record;   // while an old record is being loaded, keep its saved distance
    const distInput = form.elements.estimated_distance_km;
    if (distInput && form.elements.delivery_destination && form.elements.farmer_id) {
        const note = document.createElement("small");
        note.className = "mut";
        note.textContent = "Calculated automatically when you choose the farmer and the destination.";
        distInput.readOnly = true;   // the app works it out; it only opens for typing if it cannot
        distInput.placeholder = "Calculated automatically";
        distInput.tabIndex = -1;
        distInput.after(note);
        let routeToken = 0, userEdited = false, settingByCode = false;
        const setKm = (value) => {
            settingByCode = true;
            distInput.value = value;
            distInput.dispatchEvent(new Event("input", { bubbles: true }));
            settingByCode = false;
        };
        distInput.addEventListener("input", () => { if (!settingByCode) userEdited = true; });
        const autoDistance = async () => {
            if (loadingRecord) return;
            const farmer = (META.farmers || []).find((f) => String(f.id) === form.elements.farmer_id.value);
            const destination = form.elements.delivery_destination.value;
            if (!farmer || !destination) return;
            const token = ++routeToken;
            userEdited = false;
            distInput.readOnly = true;
            distInput.placeholder = "Calculated automatically";
            distInput.tabIndex = -1;
            // Show the offline estimate straight away, then replace it with the real road distance when it arrives
            const offline = estimateRoadKm(farmer.loc, destination);
            setKm(offline === null ? "" : offline);
            note.textContent = "Looking up the road distance…";
            try {
                const km = await roadRouteKm(farmer.loc, destination);
                if (token !== routeToken || userEdited) return;
                setKm(km);
                note.textContent = `Road distance from OpenStreetMap data (OSRM): about ${km} km, to the main town of ${destination}.`;
            } catch (err) {
                if (token !== routeToken || userEdited) return;
                if (offline === null) {
                    // Nothing could be calculated, so let the person type the distance
                    distInput.readOnly = false;
                    distInput.tabIndex = 0;
                    distInput.placeholder = "Type the distance in km";
                    note.textContent = `Could not work out the distance from “${farmer.loc}” to ${destination}. Please type it.`;
                } else {
                    note.textContent = `The online route service is not reachable, so this is an offline estimate of about ${offline} km (straight line × ${ROAD_FACTOR}).`;
                }
            }
        };
        form.elements.farmer_id.addEventListener("change", autoDistance);
        form.elements.delivery_destination.addEventListener("change", autoDistance);
    }
    // Vegetable: the shelf life has to be realistic for the chosen category
    const nameBox = form.elements.name, categoryBox = form.elements.category, shelfBox = form.elements.shelf_life_days;
    if (nameBox && nameBox.tagName === "SELECT" && categoryBox && shelfBox) {
        const vegetable = () => (META.known_vegetables || []).find((v) => v.name === nameBox.value);
        const syncCategory = () => { const v = vegetable(); categoryBox.value = v ? v.category : ""; };
        const shelfNote = document.createElement("small");
        shelfNote.className = "mut";
        shelfBox.after(shelfNote);
        const checkShelf = () => {
            const rule = (META.categories || FALLBACK_CATEGORIES).find((c) => c.name === categoryBox.value);
            if (!rule) {
                shelfBox.setCustomValidity("");
                shelfNote.textContent = "Choose a category first. The usual shelf life depends on it.";
                return;
            }
            shelfBox.min = rule.min;
            shelfBox.max = rule.max;
            const days = Number(shelfBox.value);
            const bad = shelfBox.value !== "" && (!Number.isInteger(days) || days < rule.min || days > rule.max);
            shelfBox.setCustomValidity(bad ? `${rule.name} vegetables usually keep ${rule.min} to ${rule.max} days. Enter a number in that range.` : "");
            shelfNote.textContent = `${rule.name} (${rule.examples}) usually keeps ${rule.min} to ${rule.max} days.`;
        };
        nameBox.addEventListener("change", () => {
            const v = vegetable();
            syncCategory();
            if (v) shelfBox.value = v.days;   // the usual shelf life, which can still be changed within the category's range
            checkShelf();
        });
        shelfBox.addEventListener("input", checkShelf);
        modal.checkShelf = () => { syncCategory(); checkShelf(); };
        if (!(META.known_vegetables || []).length) modal.querySelector(".err").textContent = "The vegetable list could not be loaded. Please refresh the page.";
        checkShelf();
    }

    // Tricycle Sidecar: only for pick-ups inside the same province as the farm
    const vehicleSel = form.elements.vehicle_used;
    if (vehicleSel && form.elements.delivery_destination && form.elements.farmer_id) {
        const vNote = document.createElement("small");
        vNote.style.color = "var(--r)";
        vehicleSel.after(vNote);
        const checkTricycle = () => {
            const farmer = (META.farmers || []).find((f) => String(f.id) === form.elements.farmer_id.value);
            const destination = form.elements.delivery_destination.value;
            const farmProvince = farmer ? String(farmer.loc || "").split(",").pop().trim().toLowerCase() : "";
            const bad = vehicleSel.value === "Tricycle Sidecar" && farmer && destination && farmProvince !== destination.toLowerCase();
            const msg = bad ? `The Tricycle Sidecar can only be used inside the same province as the farm (${farmProvince ? farmer.loc.split(",").pop().trim() : "unknown"}). Choose a Multicab or Truck for ${destination}.` : "";
            vNote.textContent = msg;
            vehicleSel.setCustomValidity(msg);   // also stops the form from saving
        };
        vehicleSel.addEventListener("change", checkTricycle);
        form.elements.farmer_id.addEventListener("change", checkTricycle);
        form.elements.delivery_destination.addEventListener("change", checkTricycle);
        modal.checkTricycle = checkTricycle;
    }
    const durationBox = modal.querySelector("[data-duration]");
    if (durationBox) {
        // Expected travel (days) is worked out from the duration, so it is read-only
        const travelInput = form.elements.travel_days;
        const travelNote = document.createElement("small");
        travelNote.className = "mut";
        travelInput.readOnly = true;
        travelInput.tabIndex = -1;
        travelInput.after(travelNote);
        const setDays = (days, text) => {
            const value = days === null ? "" : String(days);
            travelNote.textContent = text;
            if (travelInput.value !== value) {
                travelInput.value = value;
                travelInput.dispatchEvent(new Event("input", { bubbles: true }));   // lets the spoilage warning update
            }
        };
        const showDuration = () => {
            const waiting = "Calculated from the trip duration.";
            const typed = form.elements.estimated_distance_km.value.trim();
            const km = Number(typed);
            if (typed === "") { durationBox.textContent = form.elements.estimated_distance_km.readOnly ? "Choose the farmer and the destination to see the estimate." : "Type the road distance to see the estimate."; setDays(null, waiting); return; }
            if (!Number.isFinite(km) || km <= 0) { durationBox.textContent = "The distance must be a number greater than 0."; setDays(null, waiting); return; }
            const L = META.logistics;
            if (!form.elements.vehicle_used.value) { durationBox.textContent = "Choose a vehicle to see the estimate."; setDays(null, waiting); return; }
            const speed = L.speeds[form.elements.vehicle_used.value] || L.default_speed;
            const minutes = estimateMinutes(km, speed, L.allowance);
            durationBox.innerHTML = `${durationText(minutes)} <small class="mut" style="font-weight:400">(${km} km at about ${speed} km/h, plus ${L.allowance} minutes for traffic, loading and unloading)</small>`;
            const maxHours = L.max_drive_hours || 10;
            const days = tripDays(minutes, maxHours);
            setDays(days, days === 0
                ? "Same-day trip."
                : `Arrives ${days === 1 ? "the next day" : `after ${days} days`}: the drive is longer than ${maxHours} hours in one day.`);
        };
        form.addEventListener("input", showDuration);
        form.addEventListener("change", showDuration);
        showDuration();
    }

    // editing: fill the form with the saved values
    if (record) {
        for (const item of cfg.f) {
            if (typeof item === "string") continue;
            const key = item[0];
            if (!form.elements[key]) continue;
            let value = record[key] ?? "";
            if (key === "reliability_rating") value = String(value).replace(/\D/g, "");
            if (key.endsWith("_time")) value = String(value).replace(" ", "T").slice(0, 16);
            form.elements[key].value = value;
        }
        if (name === "delivery") {
            form.elements.farmer_id.dispatchEvent(new Event("change"));
            form.elements.estimated_distance_km.dispatchEvent(new Event("input", { bubbles: true }));
            // A saved destination that is not on the Northern & Central Luzon list (older free-text entries): ask for a valid one
            if (form.elements.delivery_destination.selectedIndex < 0) {
                form.elements.delivery_destination.value = "";
                modal.querySelector(".err").textContent = `The saved destination (${record.delivery_destination || "none"}) is not in Northern or Central Luzon. Please choose a destination from the list.`;
            }
            // A saved driver who is not a Driver any more (or never was) is not in the list: ask for a real driver
            if (form.elements.staff_id && form.elements.staff_id.selectedIndex < 0) {
                form.elements.staff_id.value = "";
                modal.querySelector(".err").textContent = `The saved driver (${record.driver}) does not have the Driver role. Please choose a driver.`;
            }
        }
    }

    loadingRecord = false;
    // An old record may hold a vegetable or buyer type that is not on the list (it used to be free text): ask for a valid one
    if (record) {
        for (const [key, what] of [["name", "vegetable"], ["buyer_type", "buyer type"]]) {
            const box = form.elements[key];
            if (box && box.tagName === "SELECT" && box.selectedIndex < 0) {
                const same = [...box.options].find((o) => o.value && o.value.toLowerCase() === String(record[key] || "").toLowerCase());   // same word, different capital letters
                if (same) { box.value = same.value; continue; }
                box.value = "";
                modal.querySelector(".err").textContent = `The saved ${what} (${record[key] || "none"}) is not on the list. Please choose one.`;
            }
        }
    }
    if (modal.checkShelf) modal.checkShelf();
    if (modal.checkTricycle) modal.checkTricycle();

    // new stock-in / stock-out: preselect the logged-in user
    const who = form.elements.staff_id;
    if (!record && who && (name === "stock_in" || name === "stock_out") && USER && [...who.options].some((o) => o.value == USER.id)) who.value = USER.id;

    // PIN box: digits only; when editing, blank = keep the current PIN
    const pinBox = form.elements.pin;
    if (pinBox) {
        pinBox.addEventListener("input", () => { pinBox.value = pinBox.value.replace(/\D/g, ""); });
        if (record) { pinBox.required = false; pinBox.placeholder = "Blank = keep current PIN"; }
    }

    modal.querySelector("input,select").focus();
    // Checks run while typing, so the message appears before Save is pressed
    const TEXT_RULES = {
        person: [/^\p{L}[\p{L}\p{M}.' -]*$/u, "Use letters, spaces and . ' - only."],
    };
    modal.querySelectorAll("[data-person]").forEach((input) => {
        const [pattern, message] = TEXT_RULES.person;
        const check = () => { const v = input.value.trim(); input.setCustomValidity(v && !pattern.test(v) ? message : ""); };
        input.addEventListener("input", check);
        check();
    });
    modal.querySelectorAll("[data-phone]").forEach((input) => {
        input.addEventListener("input", () => { input.value = formatPhone(input.value); });
    });

    modal.addEventListener("click", (e) => { if (e.target.matches("[data-close]")) modal.remove(); });

    form.addEventListener("submit", async (e) => {
        e.preventDefault();
        const saveBtn = form.querySelector("button:not([type=button])");
        const body = Object.fromEntries([...new FormData(form)].map(([k, v]) => [k, String(v).trim()]));
        for (const k in body) if (k.endsWith("_time")) body[k] = body[k].replace("T", " ") + ":00";

        // Ask before anything is saved
        if (form.dataset.confirming) return;
        form.dataset.confirming = "1";
        const sure = await confirmDialog(record ? `<b>${esc(cfg.editTitle)}</b><br>Save the changes you made?` : `<b>${esc(cfg.title)}</b><br>Is everything correct? This will be saved.`, record ? "Save changes" : "Yes, save", false);
        delete form.dataset.confirming;
        if (!sure) return;

        saveBtn.disabled = true;
        try {
            if (record) await api(`/api/${name}/${record[cfg.key]}`, "PUT", body);
            else await api("/api/" + name, "POST", body);
            modal.remove();
            toast(record ? cfg.updated : cfg.done);
            render();
        } catch (err) {
            modal.querySelector(".err").textContent = err.message;
            saveBtn.disabled = false;
        }
    });
}

// Small "Are you sure?" pop-up. Resolves true (confirmed) or false (cancelled / Escape).
function confirmDialog(message, confirmLabel = "Delete", danger = true) {
    return new Promise((resolve) => {
        const modal = document.createElement("div");
        modal.className = "modal";
        modal.innerHTML = `
            <div class="mbox" role="alertdialog" aria-modal="true" aria-label="Please confirm">
                <h2>Are you sure?</h2>
                <p class="confirm-text">${message}</p>
                <div class="acts">
                    <button type="button" class="btn o" data-no>Cancel</button>
                    <button type="button" class="btn${danger ? " danger-btn" : ""}" data-yes>${confirmLabel}</button>
                </div>
            </div>`;
        document.body.append(modal);
        modal.querySelector("[data-no]").focus();

        const finish = (answer) => {
            document.removeEventListener("keydown", onKey);
            modal.remove();
            resolve(answer);
        };
        const onKey = (e) => { if (e.key === "Escape") finish(false); };
        document.addEventListener("keydown", onKey);
        modal.addEventListener("click", (e) => {
            if (e.target.closest("[data-yes]")) finish(true);
            else if (e.target.closest("[data-no]")) finish(false);
        });
    });
}

const SOFT_DELETE = ["farmer", "staff"];

async function deleteRecord(button) {
    const { delete: kind, id, name } = button.dataset;
    const soft = SOFT_DELETE.includes(kind);
    const message = soft
        ? `Delete <b>${esc(name)}</b>? You can restore it within 30 days from “Recently deleted”.`
        : `Delete <b>${esc(name)}</b>? This can’t be undone.`;
    if (!(await confirmDialog(message))) return;
    try {
        await api(`/api/${kind}/${id}`, "DELETE");
        toast(soft ? `${name} deleted. You can restore it for 30 days.` : `${name} deleted`);
        render();
    } catch (err) {
        toast(err.message, "err");
    }
}

// "Recently deleted (3)" button, shown only when something can still be restored
const deletedButton = (kind, count) => count ? `<button class="btn o" data-deleted="${kind}">Recently deleted (${count})</button>` : "";

// Pop-up listing deleted records that can still be restored
async function showDeleted(kind) {
    document.querySelector(".deleted-modal")?.remove();
    const items = await api(`/api/deleted/${kind}`);
    if (!items.length) return;

    const who = kind === "farmer" ? "farmer" : "user";

    const row = (x) => `
        <div class="del-row">
            <div><b>${esc(x.name)}</b><small>${esc(x.detail)} • ${x.days_left} day${x.days_left === 1 ? "" : "s"} left to restore</small></div>
            <button type="button" class="btn o" data-restore="${kind}" data-id="${x.id}" data-name="${esc(x.name)}">Restore</button>
        </div>`;

    const modal = document.createElement("div");
    modal.className = "modal deleted-modal";
    modal.innerHTML = `
        <div class="mbox" role="dialog" aria-modal="true" aria-label="Recently deleted">
            <h2>Recently deleted</h2>
            <p class="confirm-text">You can restore these for 30 days. After that they are removed in recent delete.</p>
            ${items.map(row).join("")}
            <div class="acts"><button type="button" class="btn o" data-close>Close</button></div>
        </div>`;
    document.body.append(modal);
    modal.addEventListener("click", (e) => { if (e.target.matches("[data-close]")) modal.remove(); });
}

// Pop-up listing deleted records that can still be restored (or deleted for good)
async function showDeleted(kind) {
    document.querySelector(".deleted-modal")?.remove();
    const items = await api(`/api/deleted/${kind}`);
    if (!items.length) return;

    const who = kind === "farmer" ? "farmer" : "user";

    const row = (x) => `
        <div class="del-row">
            <div><b>${esc(x.name)}</b><small>${esc(x.detail)} • ${x.days_left} day${x.days_left === 1 ? "" : "s"} left to restore</small></div>
            <div class="del-actions">
                <button type="button" class="btn o" data-restore="${kind}" data-id="${x.id}" data-name="${esc(x.name)}">Restore</button>
                <button type="button" class="btn danger-outline" data-purge="${kind}" data-id="${x.id}" data-name="${esc(x.name)}">Delete</button>
            </div>
        </div>`;

    const modal = document.createElement("div");
    modal.className = "modal deleted-modal";
    modal.innerHTML = `
        <div class="mbox" role="dialog" aria-modal="true" aria-label="Recently deleted">
            <h2>Recently deleted</h2>
            <p class="confirm-text">Restore within 30 days, or delete a ${who} permanently.</p>
            ${items.map(row).join("")}
            <div class="acts"><button type="button" class="btn o" data-close>Close</button></div>
        </div>`;
    document.body.append(modal);
    modal.addEventListener("click", (e) => { if (e.target.matches("[data-close]")) modal.remove(); });
}

async function restoreRecord(button) {
    const { restore: kind, id, name } = button.dataset;
    if (!(await confirmDialog(`Restore <b>${esc(name)}</b>?`, "Restore", false))) return;
    button.disabled = true;
    try {
        await api(`/api/${kind}/${id}/restore`, "PATCH");
        toast(`${name} restored`);
        await render();
        await showDeleted(kind);
    } catch (err) {
        button.disabled = false;
        toast(err.message, "err");
    }
}

// Delete for good: ends the restore window now
async function purgeRecord(button) {
    const { purge: kind, id, name } = button.dataset;
    document.querySelector(".deleted-modal")?.remove();

    if (!(await confirmDialog(`Delete <b>${esc(name)}</b> permanently? This can’t be restored.`, "Delete permanently"))) {
        return showDeleted(kind);
    }
    try {
        await api(`/api/deleted/${kind}/${id}`, "DELETE");
        toast(`${name} user deleted permanently`);
        await render();
    } catch (err) {
        toast(err.message, "err");
    }
    await showDeleted(kind);
}

// ---------- Page rendering ----------
let currentPage;
let refreshFailed = false;

const timeNow = () => new Date().toLocaleTimeString("en-US", { hour: "numeric", minute: "2-digit" });

function markUpdated() {
    const time = timeNow();
    document.querySelectorAll("[data-updated]").forEach((el) => {
        el.textContent = (el.dataset.prefix || "") + "Updated " + time;
    });
}

function errorCard(err) {
    return `
        <div class="c empty err-card">
            <h3>We couldn’t load the latest data</h3>
            <p>Please check your connection and try again.</p>
            <button class="btn" data-retry>${icon("refresh")} Try again</button>
            <details>
                <summary>Technical details</summary>
                <p>${esc(err.message)}</p>
                <p>Developers: run the project from Visual Studio (F5) and check the connection string in appsettings.json.</p>
            </details>
        </div>`;
}

// On phones the tables turn into stacked cards (see "Mobile layout" at the end of style.css).
// Each cell needs its column title as a label, which is copied here from the table header.
function labelTables() {
    document.querySelectorAll("main table").forEach((table) => {
        const heads = [...table.querySelectorAll("thead th")].map((th) => th.textContent.trim());
        if (!heads.length) return;
        table.classList.add("stack");
        table.querySelectorAll("tbody tr").forEach((row) => {
            [...row.children].forEach((cell, i) => {
                if (cell.colSpan === 1 && heads[i]) cell.dataset.label = heads[i];
            });
        });
    });
}

async function render(pageFn, quiet = false) {
    if (pageFn) currentPage = pageFn;
    const main = $("main");
    if (!main.innerHTML.trim()) main.innerHTML = '<div class="c empty">Loading…</div>';
    try {
        const html = await currentPage();
        const { alerts } = await api("/api/count");
        main.innerHTML = html;
        if (typeof afterRender === "function") afterRender();
        labelTables();
        document.querySelectorAll(".bd").forEach((b) => { b.textContent = alerts; b.hidden = !alerts; });
        try { localStorage.setItem("uma-alerts", alerts); } catch (e) { }
        refreshFailed = false;
        markUpdated();
    } catch (err) {
        if (quiet && main.querySelector(".hd")) {
            if (!refreshFailed) toast("Couldn’t refresh. Showing the last data.", "err");
            refreshFailed = true;
            return;
        }
        main.innerHTML = errorCard(err);
    }
}

// ---------- Auto refresh: every minute, but never while you are typing or a pop-up is open ----------
setInterval(() => {
    if (document.hidden || !currentPage) return;
    if (document.querySelector(".modal")) return;
    const search = document.querySelector(".hd input.in");
    if (search && search.value) return;
    render(undefined, true);
}, 60000);

// ---------- Buttons that act on a row ----------
document.addEventListener("click", async (e) => {
    const t = e.target.closest("[data-form],[data-arrived],[data-resolve],[data-refresh],[data-retry],[data-edit],[data-delete],[data-deleted],[data-restore],[data-purge]");
    if (!t) return;
    if (t.dataset.form) return openForm(t.dataset.form);
    if (t.dataset.edit) {
        const record = (RECORDS[t.dataset.edit] || []).find((r) => String(r[FORMS[t.dataset.edit].key]) === t.dataset.id);
        return record && openForm(t.dataset.edit, record);
    }
    if (t.dataset.delete) return deleteRecord(t);
    if (t.dataset.deleted) return showDeleted(t.dataset.deleted);
    if (t.dataset.restore) return restoreRecord(t);
    if (t.dataset.purge) return purgeRecord(t);
    if (t.matches("[data-refresh],[data-retry]")) return render();
    if (t.dataset.arrived && !(await confirmDialog("Mark this pick-up as <b>arrived</b>?", "Mark arrived", false))) return;
    if (t.dataset.resolve && !(await confirmDialog("Mark this alert as <b>handled</b>?", "Mark handled", false))) return;
    t.disabled = true;
    try {
        if (t.dataset.arrived) {
            const r = await api(`/api/delivery/${t.dataset.arrived}/arrived`, "PATCH");
            toast(r.status === "On time" ? "Pick-up completed on time" : "Pick-up completed, but it was late");
        }
        if (t.dataset.resolve) {
            await api(`/api/alert/${t.dataset.resolve}/resolve`, "PATCH");
            toast("Alert marked as handled");
        }
        render();
    } catch (err) {
        t.disabled = false;
        toast(err.message, "err");
    }
});
// Escape closes only the top-most pop-up (a confirmation sitting over a form must not close the form too)
document.addEventListener("keydown", (e) => { if (e.key === "Escape") [...document.querySelectorAll(".modal")].pop()?.remove(); });


// ---------- Log out ----------
document.addEventListener("click", async (e) => {
    if (!e.target.closest("[data-logout]")) return;
    try { await api("/api/auth/logout", "POST"); } catch (err) { }
    try { localStorage.removeItem("uma-user"); } catch (err) { }
    location.href = "/HTML/login.html";
});

// One-time message after login (e.g. "change your PIN")
try {
    const flash = sessionStorage.getItem("uma-flash");
    if (flash) { sessionStorage.removeItem("uma-flash"); toast(flash, "err"); }
} catch (e) { }


// ---------- Log out when nobody touches the screen ----------
if (USER && !ON_LOGIN) {
    const IDLE_MS = (30) * 60 * 1000;
    let lastTouch = Date.now();
    let leaving = false;
    const SHARED = "uma-last-touch";   // all open tabs share one activity clock, so an idle background tab can't log you out
    const touch = () => {
        const now = Date.now();
        if (now - lastTouch > 1000) { try { localStorage.setItem(SHARED, String(now)); } catch (e) { } }
        lastTouch = now;
    };
    ["click", "keydown", "touchstart", "mousemove", "scroll"].forEach((ev) =>
        document.addEventListener(ev, touch, { passive: true }));

    setInterval(async () => {
        let seen = lastTouch;
        try { seen = Math.max(seen, Number(localStorage.getItem(SHARED)) || 0); } catch (e) { }
        if (leaving || Date.now() - seen < IDLE_MS) return;
        leaving = true;
        try { await api("/api/auth/logout", "POST"); } catch (e) { }
        try { localStorage.removeItem("uma-user"); sessionStorage.setItem("uma-flash", "You were logged out because of inactivity."); } catch (e) { }
        location.replace("/HTML/login.html");
    }, 15000);
}