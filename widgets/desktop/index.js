// The tray icons, the weather and the sessions of Claude Code on the desktop, right under the GPU/VRAM island of the bar and as wide as it;
// between those two, how far the research projects are; below them, in one strip, the newest notes of Sticky Notes.
const tauri = window.__TAURI_INTERNALS__;
const call = (name, args) => tauri.invoke(name, args);
const label = tauri.metadata.currentWindow.label;
const name = new TextDecoder().decode(Uint8Array.from(atob(label.replaceAll("-", "+").replaceAll("_", "/")), (c) => c.charCodeAt(0)));
const monitorId = new URLSearchParams(name.split("?")[1]).get("monitorId");
const stack = document.querySelector(".stack"), tray = document.querySelector(".tray");

// Already on the bar with a popup of their own: volume, network, battery.
const onBar = ["7820ae73", "7820ae74", "7820ae75"];
const look = document.head.appendChild(document.createElement("style"));
let monitors = [], bar = { itemSize: 16, padding: 8, margin: 6 }, last = "";

// --- where it stands: under the bar, in line with the island on both sides
const detail = document.querySelector(".detail");
// The window is as large as the column, and wider while the details of a project stand beside it.
const size = () => detail.hidden ? [stack.offsetWidth, stack.offsetHeight] : [stack.offsetWidth + 6 + detail.offsetWidth, Math.max(stack.offsetHeight, detail.offsetTop + detail.offsetHeight)];
let placing = false, again = false;
async function place() {
  // One at a time: two orders on their way could arrive the wrong way round and leave the smaller size.
  if (placing) { again = true; return; }
  placing = true;
  try {
    do {
      again = false;
      const m = monitors.find((x) => x.id === monitorId);
      if (!m) return;
      const s = m.scaleFactor, wide = 480; // as the island of the bar at the top (widgets/bar/bar.css); the CNN wallpaper keeps clear of it (wallpapers/src/scenes.js)
      document.documentElement.style.setProperty("--wide", wide + "px");
      const n = tray.children.length, room = Math.floor((wide - 12) / 21);
      tray.style.setProperty("--cols", n <= room ? Math.max(n, 1) : Math.ceil(n / Math.ceil(n / room)));
      const right = m.rect.right - Math.round(8 * s);
      const top = m.rect.top + Math.round((bar.itemSize + bar.padding * 2 + bar.margin * 2 - 5) * s);
      const [w, h] = size();
      const rect = { left: right - Math.round((wide + w - stack.offsetWidth) * s), top, right, bottom: top + Math.ceil(h * s) };
      if (JSON.stringify(rect) === last) continue;
      last = JSON.stringify(rect);
      await call("set_self_position", { rect });
    } while (again);
  } finally { placing = false; }
}
// Should the window have another size all the same, put it right.
setInterval(() => {
  const [w, h] = size();
  if (Math.abs(innerWidth - w) > 2 || Math.abs(innerHeight - h) > 2) { last = ""; place(); }
}, 4000);

// --- the icons. Each one keeps its button, so that a click is not lost when an app redraws its icon.
const buttons = new Map();
const act = (id, action) => call("send_system_tray_icon_action", { id, action }).catch(console.error);
function button(id) {
  const b = document.createElement("button");
  b.addEventListener("click", (e) => { if (e.detail !== 2) act(id, "LeftClick"); });
  b.addEventListener("dblclick", () => act(id, "LeftDoubleClick"));
  b.addEventListener("auxclick", (e) => { if (e.button === 1) act(id, "MiddleClick"); });
  b.addEventListener("contextmenu", (e) => { e.preventDefault(); act(id, "RightClick"); });
  return b;
}
function draw(icons) {
  const shown = icons.filter((i) => i.isVisible && i.iconPath && !onBar.some((g) => (i.guid || "").startsWith(g)));
  // The button for light and dark comes first.
  const lamp = (i) => /chuyển sang (sáng|tối)$|^Đang đổi giao diện/.test(i.tooltip || "") ? 0 : 1;
  shown.sort((a, b) => lamp(a) - lamp(b));
  const ids = new Set(shown.map((i) => i.sessionId));
  for (const [id, b] of buttons) if (!ids.has(id)) { b.remove(); buttons.delete(id); }
  shown.forEach((i, at) => {
    let b = buttons.get(i.sessionId);
    if (!b) buttons.set(i.sessionId, b = button(i.sessionId));
    const src = tauri.convertFileSrc(i.iconPath) + "?hash=" + (i.iconImageHash || "");
    if (b.dataset.src !== src + i.isGlyph) {
      b.dataset.src = src + i.isGlyph;
      const pic = document.createElement(i.isGlyph ? "span" : "img");
      if (i.isGlyph) { pic.className = "glyph"; pic.style.setProperty("--icon", `url("${src}")`); } else { pic.src = src; pic.alt = ""; }
      b.replaceChildren(pic);
    }
    b.title = i.tooltip || "";
    b.classList.toggle("blink", i.isBlinking);
    if (tray.children[at] !== b) tray.insertBefore(b, tray.children[at] || null);
  });
  place();
}

// --- colours: the ones of the Descent theme, light or dark, whichever is in place
function paint(themes) {
  const t = themes.find((x) => x.id === "@descent/theme");
  look.textContent = (t && t.sharedStyles) || "";
}
function settings(s) { bar = { ...bar, ...(s.byWidget["@seelen/fancy-toolbar"] || {}) }; place(); }

// --- weather, from Open-Meteo. theme-widgets.exe puts the town of config.json here.
const town = { name: "Hà Nội", lat: 21.0285, lon: 105.8542 };
let sky = null;
const said = (c) => c === 0 ? "Trời quang" : c <= 2 ? "Ít mây" : c === 3 ? "Nhiều mây" : c <= 48 ? "Sương mù" : c <= 57 ? "Mưa phùn" : c <= 61 ? "Mưa nhỏ"
  : c <= 63 ? "Mưa vừa" : c <= 67 ? "Mưa to" : c <= 77 ? "Tuyết" : c <= 80 ? "Mưa rào" : c <= 82 ? "Mưa rào to" : c <= 86 ? "Tuyết rơi" : "Dông";
const cloud = '<path d="M14 36a8 8 0 0 1-.6-16A11 11 0 0 1 34.500 18.500 8.800 8.800 0 0 1 35 36Z" fill="var(--color-gray-700,#b4bde6)"/>';
const sun = (x, y, r) => `<circle cx="${x}" cy="${y}" r="${r}" fill="var(--d-amber,#f6c177)"/><circle cx="${x}" cy="${y}" r="${r * 1.55}" fill="var(--d-amber,#f6c177)" opacity=".2"/>`;
const moon = (x, y, r) => `<path d="M${x + r * .9} ${y + r * .35}A${r} ${r} 0 1 1 ${x - r * .2} ${y - r}a${r * .8} ${r * .8} 0 0 0 ${r * 1.1} ${r * 1.35}Z" fill="var(--d-violet,#a78bfa)"/>`;
const drops = (n, d) => [15, 24, 33].slice(0, n).map((x) => `<path d="M${x} 38l-2.500 6" stroke="${d}" stroke-width="2.400" stroke-linecap="round"/>`).join("");
function picture(c, day) {
  const lamp = day ? sun : moon;
  if (c === 0) return lamp(24, 24, 11);
  if (c <= 2) return lamp(33, 15, 8) + cloud;
  if (c === 3) return cloud;
  if (c <= 48) return cloud + '<path d="M10 41h28M15 46h18" stroke="var(--color-gray-500,#7d89c0)" stroke-width="2.200" stroke-linecap="round"/>';
  if (c >= 95) return cloud + '<path d="M26 32l-6 8h5l-2 7 7-9h-5l3-6Z" fill="var(--d-amber,#f6c177)"/>';
  if ((c >= 71 && c <= 77) || c === 85 || c === 86) return cloud + [15, 24, 33].map((x) => `<circle cx="${x}" cy="42" r="1.800" fill="var(--d-teal,#5eead4)"/>`).join("");
  return cloud + drops(c <= 57 || c === 61 ? 2 : 3, "var(--d-blue,#7aa2ff)");
}
const $ = (q) => document.querySelector(q), deg = (v) => Math.round(v) + "°";
async function weather() {
  try {
    const r = await fetch(`https://api.open-meteo.com/v1/forecast?latitude=${town.lat}&longitude=${town.lon}&current=temperature_2m,apparent_temperature,relative_humidity_2m,wind_speed_10m,weather_code,is_day&hourly=temperature_2m,precipitation_probability&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_probability_max&timezone=auto&forecast_days=6`);
    if (!r.ok) throw new Error("HTTP " + r.status);
    sky = { ...(await r.json()), at: new Date() };
  } catch (e) {
    // Keep what was there, with the hour it is from; try again soon.
    console.error("weather:", e.message || e); setTimeout(weather, 60000);
  }
  if (sky) show();
}
function show() {
  const c = sky.current, d = sky.daily;
  $(".weather").hidden = false;
  $(".sky").innerHTML = picture(c.weather_code, c.is_day);
  $(".temp").textContent = deg(c.temperature_2m);
  $(".said").textContent = said(c.weather_code);
  const hour = `${sky.at.getHours()}`.padStart(2, "0") + ":" + `${sky.at.getMinutes()}`.padStart(2, "0");
  $(".note").textContent = `${town.name} · cảm giác ${deg(c.apparent_temperature)} · ẩm ${c.relative_humidity_2m}% · gió ${Math.round(c.wind_speed_10m)} km/h · lúc ${hour}`;
  $(".days").innerHTML = d.time.map((t, i) => {
    const w = new Date(t + "T12:00").getDay(), name = i === 0 ? "Nay" : w === 0 ? "CN" : "T" + (w + 1);
    return `<div class="day" title="${said(d.weather_code[i])}, mưa ${d.precipitation_probability_max[i] ?? 0}%"><b>${name}</b><svg viewBox="0 0 48 48">${picture(d.weather_code[i], 1)}</svg><span><i>${deg(d.temperature_2m_max[i])}</i> ${deg(d.temperature_2m_min[i])}</span></div>`;
  }).join("");
  hours(); place();
}
// The next 24 hours as a run down the mesh, with the ball at the present.
function hours() {
  const box = $(".hours"), w = box.clientWidth, h = 62;
  if (!sky || !w) return;
  const from = Math.max(0, sky.hourly.time.indexOf(sky.current.time.slice(0, 13) + ":00"));
  const temps = sky.hourly.temperature_2m.slice(from, from + 25), rain = sky.hourly.precipitation_probability.slice(from, from + 25);
  const low = Math.min(...temps), high = Math.max(...temps), span = Math.max(3, high - low);
  const x = (i) => 14 + (w - 28) * i / (temps.length - 1), y = (t) => 22 + (h - 46) * (high - t) / span;
  let path = `M${x(0)} ${y(temps[0])}`, bars = "", marks = "";
  for (let i = 1; i < temps.length; i++) { const m = (x(i - 1) + x(i)) / 2; path += `C${m} ${y(temps[i - 1])} ${m} ${y(temps[i])} ${x(i)} ${y(temps[i])}`; }
  const base = h - 16, step = (w - 28) / (temps.length - 1);
  rain.forEach((p, i) => { if (p > 5) bars += `<rect class="rain" x="${x(i) - step * .35}" y="${base - 34 * p / 100}" width="${step * .7}" height="${34 * p / 100}" rx="2"/>`; });
  for (let i = 0; i < temps.length; i += 4) marks += `<text class="deg" x="${x(i)}" y="${y(temps[i]) - 9}">${deg(temps[i])}</text><text x="${x(i)}" y="${h - 2}">${i ? sky.hourly.time[from + i].slice(11, 13) + "h" : "Lúc này"}</text>`;
  box.setAttribute("viewBox", `0 0 ${w} ${h}`);
  box.innerHTML = `<defs><linearGradient id="run" gradientUnits="userSpaceOnUse" x1="0" x2="${w}"><stop stop-color="var(--d-violet,#a78bfa)"/><stop offset=".5" stop-color="var(--d-blue,#7aa2ff)"/><stop offset="1" stop-color="var(--d-teal,#5eead4)"/></linearGradient></defs>
    ${bars}<path d="${path}" fill="none" stroke="url(#run)" stroke-width="2.200" stroke-linecap="round"/>${marks}
    <circle cx="${x(0)}" cy="${y(temps[0])}" r="7" fill="var(--d-violet,#a78bfa)" opacity=".35"/><circle cx="${x(0)}" cy="${y(temps[0])}" r="3.600" fill="var(--color-gray-900,#fff)"/>`;
}

// --- claude code. programs\\panel lists the sessions of Claude Desktop in a file; names in it are other people's text: never as HTML.
const el = (tag, cls, text) => { const e = document.createElement(tag); if (cls) e.className = cls; if (text !== undefined) e.textContent = text; return e; };
const ago = (t) => { const m = Math.max(0, Math.round((Date.now() - t) / 60000)); return m < 1 ? "vừa xong" : m < 60 ? m + " phút" : m < 1440 ? Math.floor(m / 60) + " giờ" : Math.floor(m / 1440) + " ngày"; };
// Labels, headings and what stands alone begin with a capital; what goes on after a dot or a number does not.
// A word with a capital further on, such as mAP, stays as it is.
const cap = (s) => /^\p{Ll}+\p{Lu}/u.test(s) ? s : s.charAt(0).toUpperCase() + s.slice(1);
const folder = '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linejoin="round"><path d="M3 6.500a1.500 1.500 0 0 1 1.500-1.500H9l2.500 3h8A1.500 1.500 0 0 1 21 9.500v8a1.500 1.500 0 0 1-1.500 1.500h-15A1.500 1.500 0 0 1 3 17.500Z"/></svg>';
const openFolder = (path) => call("open_file", { path }).catch((e) => console.error("claude: folder", e));
// Claude Desktop answers to these addresses: the session itself, or a new one in the folder.
const openDesktop = (s, page) => {
  const to = page || (s && /^local_[A-Za-z0-9-]{1,64}$/.test(s.id || "") ? "continue?session=" + s.id : "new" + (s && s.path ? "?folder=" + encodeURIComponent(s.path) : ""));
  return call("run", { program: "explorer.exe", args: `"claude://code/${to}"`, workingDir: null, elevated: false }).catch((e) => console.error("claude: desktop", e));
};
let figuresFile = null, drawn = "", pressed = 0;
// Not redrawn between pressing and letting go: the button would be gone, and the click with it.
addEventListener("pointerdown", () => { pressed = Date.now(); });
addEventListener("click", () => { pressed = 0; });
async function claude() {
  try {
    if (!figuresFile) figuresFile = (await call("get_user_envs")).APPDATA + "\\sessions.json";
    const r = await fetch(tauri.convertFileSrc(figuresFile) + "?t=" + Date.now(), { cache: "no-store" });
    if (!r.ok) throw new Error("HTTP " + r.status);
    sessions(await r.json());
  } catch (e) { if (drawn !== "!") console.error("claude:", e.message || e); if (!drawn) drawn = "!"; }
}
// done: a tick; at work: a turning ring; waiting for an answer: a question mark; left off half way: a pause
const marks = {
  full: ["Đã xong", '<circle cx="8" cy="8" r="7" fill="currentColor" opacity=".2"/><path d="M4.800 8.300l2.200 2.200 4.300-4.700" stroke-width="1.900"/>'],
  live: ["Đang làm", '<circle cx="8" cy="8" r="6" stroke-width="2" opacity=".25"/><path class="turn" d="M8 2a6 6 0 0 1 6 6" stroke-width="2"/>'],
  waits: ["Chờ bạn trả lời", '<circle cx="8" cy="8" r="7" fill="currentColor" opacity=".2"/><path d="M6 6.300a2 2 0 1 1 2.900 1.800c-.6.300-.9.700-.9 1.300" stroke-width="1.700"/><circle cx="8" cy="11.700" r="1" fill="currentColor" stroke="none"/>'],
  part: ["Dừng khi chưa xong", '<circle cx="8" cy="8" r="7" fill="currentColor" opacity=".2"/><path d="M6.300 5.500v5M9.700 5.500v5" stroke-width="1.800"/>'],
};
const stage = (s) => s.state === "busy" ? "live" : s.state === "asks" || s.waits ? "waits" : s.steps && s.done < s.steps ? "part" : "full";
function mark(s) {
  const kind = stage(s), box = el("i", "c-mark " + kind);
  box.innerHTML = `<svg viewBox="0 0 16 16" fill="none" stroke="currentColor" stroke-linecap="round" stroke-linejoin="round">${marks[kind][1]}</svg>`;
  box.setAttribute("role", "img"); box.setAttribute("aria-label", marks[kind][0]);
  return box;
}
// How far the last task list came. One without a list is either under way or simply done.
function progress(s) {
  const live = s.state === "busy" || s.state === "asks", whole = s.steps ? s.done / s.steps : live ? 0 : 1;
  const box = el("span", "c-run " + stage(s)), bar = el("span", "c-bar"), fill = el("u");
  fill.style.width = Math.round(whole * 100) + "%"; bar.append(fill);
  box.append(bar, el("em", "", s.steps ? s.done + "/" + s.steps : live ? "…" : s.waits ? "?" : "✓"));
  return box;
}
function sessions(f) {
  if (f.version !== 4) return; // left there by an earlier version
  // Drawn anew only when something shows differently, so that a click is not lost.
  const key = JSON.stringify(f.sessions.map((s) => [{ ...s, at: 0 }, ago(s.at)]));
  if (key === drawn || Date.now() - pressed < 1500) return;
  drawn = key;
  $(".c-list").replaceChildren(...f.sessions.map((s) => {
    const row = el("div", "c-row"), main = el("button"), dir = el("button");
    main.append(mark(s), el("span", "name", s.title), progress(s), el("small", s.state, s.state === "busy" ? "Đang làm" : s.state === "asks" ? "Chờ bạn" : s.state === "yours" ? "Lượt bạn" : cap(ago(s.at))));
    main.title = s.title + "\n" + marks[stage(s)][0] + (s.step ? ": " + s.step : s.says ? "\n" + s.says : "") + "\n" + (s.path || "") + "\nBấm để mở trong Claude"; main.onclick = () => openDesktop(s);
    dir.innerHTML = folder; dir.title = "Mở thư mục " + s.path; dir.setAttribute("aria-label", dir.title); dir.onclick = () => s.path && openFolder(s.path);
    row.append(main, dir); return row;
  }));
  $(".claude").hidden = !f.sessions.length; place();
}

// --- research: how far each project with a roadmap is. The same program reads the project's own records; all of it is text, never HTML.
let studies = [], over = [], studyKey = "", openPath = null, fromList = false; // openPath: a study at work, the key of a finished one, or ALL
const ALL = "*", day = (t) => { const d = new Date(t); return t ? [d.getDate(), d.getMonth() + 1].map((n) => String(n).padStart(2, "0")).join("/") + "/" + d.getFullYear() : ""; };
const openStudy = (what, listed = false) => { openPath = openPath === what ? null : what; fromList = listed; details(); };
// One finished study as a line: in the panel, and with its aim in the list of all.
function ended(p, listed) {
  const b = el("button", "r-end"); b.append(el("i", "", "✓"), el("span", "", p.name), el("small", "", day(p.at)));
  if (listed && (p.goal || p.results[0])) b.append(el("em", "", p.goal || p.results[0].text));
  b.title = p.name + (p.goal ? "\n" + p.goal : "") + "\nBấm để xem chi tiết"; b.dataset.key = p.key; b.onclick = () => openStudy(p.key, listed); return b;
}
const line = (cls, sign, label, text, title) => {
  const e = el("div", "r-line " + cls); e.append(el("i", "", sign), el("em", "", label), el("span", "", text)); e.title = title || text; return e;
};
const waits = (p) => p.waiting.length ? `${p.waiting[0].id}: ${p.waiting[0].text}` : "";
const daysTo = (d) => { const t = Date.parse(d + "T23:59:59"); return isNaN(t) ? null : Math.floor((t - Date.now()) / 86400000); };
const due = (p) => { const n = p.deadline ? daysTo(p.deadline) : null; return n === null ? "" : n < 0 ? "quá hạn" : n === 0 ? "hạn hôm nay" : `còn ${n} ngày`; };
// How long code has been running: to the minute, from a day on to the hour.
const lasts = (t) => { const m = Math.max(0, Math.floor((Date.now() - t) / 60000)), h = Math.floor(m / 60), d = Math.floor(h / 24); return d ? `${d} ngày${h % 24 ? ` ${h % 24} giờ` : ""}` : h ? `${h} giờ${m % 60 ? ` ${m % 60} phút` : ""}` : m ? `${m} phút` : "Vừa bắt đầu"; };
// How far the running code is: the first open task with "a/b" in its note, such as "M02 vòng 31/50". The project writes it (widget_status.json).
function steps(p) {
  if (!p.runs?.length) return null;
  for (const t of p.tasks) { const m = t.status !== "DONE" && /(\d+)\s*\/\s*(\d+)/.exec(t.note || ""); if (m && +m[2] > 0 && +m[1] <= +m[2]) return { whole: m[1] / m[2], text: t.note, task: t.id + ": " + t.text }; }
  return null;
}
function gauge(p) {
  const s = steps(p); if (!s) return null;
  const n = Math.floor(s.whole * 100), box = el("div", "r-gauge"), bar = el("span", "g-bar"), fill = el("u");
  bar.setAttribute("role", "progressbar"); bar.setAttribute("aria-valuenow", n); bar.setAttribute("aria-valuemin", 0); bar.setAttribute("aria-valuemax", 100); bar.setAttribute("aria-label", s.text);
  fill.style.width = s.whole * 100 + "%"; bar.append(fill); box.append(bar, el("b", "", n + "%"), el("span", "g-text", s.text)); box.title = s.task + "\n" + s.text; return box;
}
const command = (r) => r.what + (r.more ? " " + r.more : "") + "\nBắt đầu lúc " + new Date(r.since).toLocaleString("vi-VN", { hour: "2-digit", minute: "2-digit", day: "2-digit", month: "2-digit" });
async function research() {
  try {
    const f = await data("research.json");
    if (!f || f.version !== 1) return;
    const key = JSON.stringify(f.done || []) + JSON.stringify(f.projects.map((p) => [{ ...p, touched: 0 }, ago(p.at), ago(p.touched), due(p), (p.runs || []).map((r) => lasts(r.since))]));
    if (key === studyKey || Date.now() - pressed < 1500) return;
    studyKey = key; studies = [...f.projects].sort((a, b) => !!b.runs?.length - !!a.runs?.length); over = f.done || [];
    const n = studies.filter((p) => p.waiting.length).length;
    $(".r-head span").textContent = n ? `${n} dự án chờ bạn` : ""; $(".r-head span").className = n ? "yours" : "";
    $(".r-list").replaceChildren(...studies.slice(0, 2).map((p) => {
      const b = el("button", "r-one"), top = el("div", "r-top"), bar = el("div", "r-bar");
      const live = p.doing !== null && p.doing !== undefined, when = el("span", live ? "busy" : "", live ? "đang làm" : ago(p.late ? p.touched : p.at)), side = el("span", "r-side", `P${p.phase.id} ${cap(p.phase.name)} · ${p.phase.done}/${p.phase.all} · `);
      side.append(when); if (due(p)) side.append(el("span", "yours", " · " + due(p)));
      top.append(el("b", "", p.name), side);
      bar.append(...p.phases.map((x) => { const u = el("u", x.state); if (x.state === "now") u.style.setProperty("--v", (p.phase.all ? p.phase.done / p.phase.all * 100 : 0) + "%"); return u; }));
      b.append(top, bar);
      const runs = p.runs || [];
      // Two of them in the card, with what they are for; the rest and the full commands are in the details.
      runs.slice(0, 2).forEach((r, i) => {
        b.append(line("runs", "▶", "Đang chạy", `${lasts(r.since)} · ${r.what}${i === 1 && runs.length > 2 ? ` · +${runs.length - 2}` : ""}`, command(r)));
        if (i === 0) { const g = gauge(p); if (g) b.append(g); }
        if (r.aim) b.append(line("why", "", "Mục đích", cap(r.aim)));
        if (r.gives) b.append(line("why", "", "Thu được", cap(r.gives)));
      });
      const res = p.results[0];
      if (live) b.append(line("next", "▸", "Đang làm", p.doing || "Claude đang trả lời…"));
      else if (p.late && p.says) b.append(line("full", "●", "Mới nhất", p.says, p.says + "\n(Câu tóm tắt của phiên Claude gần nhất, mới hơn bản tóm tắt của dự án)"));
      if (res) b.append(line(res.ok ? "full" : "less", res.ok ? "✓" : "!", "Kết quả", res.text, res.text + (res.source ? "\nNguồn: " + res.source : "")));
      else if (p.says && !live && !p.late) b.append(line("full", "✓", "Gần nhất", p.says));
      if (p.next) b.append(line("next", "→", "Tiếp theo", p.next));
      if (p.waiting.length) b.append(line("yours", "?", "Chờ bạn", waits(p) + (p.waiting.length > 1 ? ` · +${p.waiting.length - 1}` : ""), p.waiting.map((w) => w.id + ": " + w.text).join("\n")));
      b.setAttribute("aria-expanded", String(openPath === p.path));
      b.onclick = () => openStudy(p.path);
      return b;
    }));
    const head = el("div", "r-over"); head.append(el("span", "", "Đã hoàn thành"));
    if (over.length > 3) { const all = el("button", "r-all", `Xem tất cả (${over.length}) ›`); all.title = "Mở danh sách nghiên cứu đã hoàn thành"; all.onclick = () => openStudy(ALL); head.append(all); }
    $(".r-done").replaceChildren(...(over.length ? [head, ...over.slice(0, 3).map((p) => ended(p, false))] : []));
    $(".research").hidden = !studies.length && !over.length; details();
  } catch (e) { console.warn("research:", e.message || e); }
}
async function copy(text, b) {
  const was = b.textContent; let ok = true;
  try { await navigator.clipboard.writeText(text); } catch {
    const t = el("textarea"); t.value = text; t.style.cssText = "position:absolute;opacity:0"; document.body.append(t); t.select(); ok = document.execCommand("copy"); t.remove();
  }
  b.textContent = ok ? "Đã chép ✓" : "Chưa chép được"; setTimeout(() => { b.textContent = was; }, 2000);
}
const signs = { DONE: ["✓", "full"], FAILED: ["✕", "less"], IN_PROGRESS: ["▸", "next"], "IN PROGRESS": ["▸", "next"] };
function details() {
  const p = studies.find((x) => x.path === openPath), end = p ? null : over.find((x) => x.key === openPath), list = openPath === ALL && over.length > 0;
  $(".r-list").querySelectorAll(".r-one").forEach((b, i) => { const on = !!p && studies[i] === p; b.classList.toggle("on", on); b.setAttribute("aria-expanded", String(on)); });
  $(".r-done").querySelectorAll("button").forEach((b) => { const on = b.classList.contains("r-all") ? list || (!!end && fromList) : !!end && !fromList && b.dataset.key === end.key; b.classList.toggle("on", on); b.setAttribute("aria-expanded", String(on)); });
  if (!p && !end && !list) { openPath = null; detail.hidden = true; place(); return; }
  const row = (cls, sign, id, text, note, title) => { const e = el("div", "d-row " + cls); e.append(el("i", "", sign), el("em", "", id), el("span", "", text), el("small", "", note || "")); e.title = title || text; return e; };
  const close = el("button", "d-close", "✕"), top = el("div", "r-top"); close.setAttribute("aria-label", "Đóng"); close.onclick = () => { openPath = null; details(); };
  const show = (parts) => { detail.replaceChildren(...parts); detail.hidden = false; detail.style.top = $(".research").offsetTop + "px"; place(); };
  if (list) {
    const rows = el("div", "d-all"), was = detail.querySelector(".d-all")?.scrollTop || 0; rows.append(...over.map((x) => ended(x, true)));
    top.append(el("b", "", `Nghiên cứu đã hoàn thành (${over.length})`), close); show([top, rows]); rows.scrollTop = was; return;
  }
  if (end) {
    top.append(el("b", "", end.name), close); const all = [top]; if (end.goal) all.push(el("div", "d-goal", end.goal));
    if (end.phases.length) { const bar = el("div", "r-bar"); bar.append(...end.phases.map((x) => { const u = el("u", x.state); u.title = `P${x.id} ${cap(x.name)}`; return u; })); all.push(bar); }
    all.push(row("full", "✓", "", "Đã hoàn thành" + (end.at ? " ngày " + day(end.at) : ""), end.phases.length ? end.phases.length + " giai đoạn" : ""));
    if (end.results.length) all.push(el("h4", "", "Kết quả chính"));
    for (const x of end.results) all.push(row(x.ok ? "full" : "less", x.ok ? "✓" : "!", (x.date || "").slice(5).split("-").reverse().join("/"), x.text, "", x.text + (x.source ? "\nNguồn: " + x.source : "")));
    const foot = el("div", "d-foot"), add = (name, act) => { const b = el("button", "", name); b.onclick = act; foot.append(b); };
    if (fromList && over.length > 3) add("‹ Danh sách", () => { openPath = ALL; details(); });
    if (end.session) add("Mở phiên", () => openDesktop({ id: end.session, path: end.path }));
    if (end.path) add("Thư mục", () => openFolder(end.path));
    if (foot.childElementCount) all.push(foot); show(all); return;
  }
  top.append(el("b", "", p.name), close); const all = [top]; if (p.goal) all.push(el("div", "d-goal", p.goal));
  if (p.runs?.length) { all.push(el("h4", "", `Code đang chạy (${p.runs.length})`)); p.runs.forEach((r, i) => {
    all.push(row("runs", "▶", "", r.what + (r.more ? " " + r.more : ""), lasts(r.since), command(r)));
    if (i === 0) { const g = gauge(p); if (g) all.push(g); }
    if (r.aim) all.push(row("", "", "Mục đích", cap(r.aim))); if (r.gives) all.push(row("", "", "Thu được", cap(r.gives)));
  }); }
  // What is left of the phase comes first; the finished tasks only as a number.
  const left = p.tasks.filter((t) => t.status !== "DONE"), done = p.tasks.length - left.length;
  all.push(el("h4", "", `Việc của P${p.phase.id}`));
  if (done) all.push(row("full", "✓", "", left.length ? `${done} việc đã xong` : `Cả ${done} việc đã xong, chờ duyệt giai đoạn`, ""));
  for (const t of left.slice(0, 7)) { const [s, c] = signs[t.status] || (t.note === "đang làm" ? ["▸", "next"] : t.note ? ["◐", "yours"] : ["○", ""]); all.push(row(c, s, t.id, t.text, t.note === "đang làm" ? cap(t.note) : t.note)); }
  if (left.length > 7) all.push(row("", "", "", `Và ${left.length - 7} việc nữa`, ""));
  if (p.results.length) all.push(el("h4", "", "Kết quả gần đây"));
  for (const x of p.results) all.push(row(x.ok ? "full" : "less", x.ok ? "✓" : "!", (x.date || "").slice(5).split("-").reverse().join("/"), x.text, "", x.text + (x.source ? "\nNguồn: " + x.source : "")));
  if (p.waiting.length) all.push(el("h4", "", `Chờ bạn quyết định (${p.waiting.length})`));
  for (const w of p.waiting.slice(0, 7)) all.push(row(w.blocks ? "yours" : "", "?", w.id, cap(w.text), w.blocks ? "Chặn " + w.blocks : ""));
  const foot = el("div", "d-foot"), go = el("button", "d-go", "Chép lệnh"), talk = el("button", "", "Mở phiên"), dir = el("button", "", "Thư mục");
  if (p.prompt) { go.title = "Chép câu lệnh để dán vào Claude:\n" + p.prompt; go.onclick = () => copy(p.prompt, go); foot.append(go); }
  talk.onclick = () => openDesktop({ id: p.session, path: p.path }); dir.onclick = () => openFolder(p.path); foot.append(talk, dir); all.push(foot);
  show(all);
}
// A click beside the details, or Esc, closes them.
addEventListener("click", (e) => { if (openPath && !e.target.closest?.(".detail, .r-one, .r-done button") && e.target.isConnected) { openPath = null; details(); } });
addEventListener("keydown", (e) => { if (e.key === "Escape" && openPath) { openPath = null; details(); } });

// --- Sticky Notes. The same program writes this file; text of notes is never used as HTML.
let notesKey = "", tool = null;
async function data(file) {
  if (!figuresFile) return null;
  const r = await fetch(tauri.convertFileSrc(figuresFile.replace("sessions.json", file)) + "?t=" + Date.now(), { cache: "no-store" });
  return r.ok ? r.json() : null;
}
const inks = { Yellow: "--d-amber", Green: "--d-teal", Blue: "--d-blue", Purple: "--d-violet", Pink: "--d-pink" };
const openNote = (what) => tool && /^[A-Za-z0-9-]{1,64}$/.test(what) && call("run", { program: tool, args: "--note " + what, workingDir: null, elevated: false }).catch((e) => console.error("notes: open", e));
async function notes() {
  try {
    const f = await data("notes.json");
    if (!f || f.version !== 1 || !f.here) return;
    const shown = f.notes.slice(0, 3), key = JSON.stringify(shown.map((n) => [n, ago(n.at)]));
    if (key === notesKey || Date.now() - pressed < 1500) return;
    notesKey = key; tool = f.tool;
    $(".n-list").replaceChildren(...(shown.length ? shown.map((n) => {
      const row = el("button", "n-row"); row.style.setProperty("--n", `var(${inks[n.theme] || "--color-gray-500"})`);
      row.append(el("span", "", n.line.replace(/^https?:\/\/(www\.)?/i, ""))); row.title = n.more + "\n\nSửa " + (ago(n.at) === "vừa xong" ? "vừa xong" : ago(n.at) + " trước") + ". Bấm để mở trong Sticky Notes"; row.onclick = () => openNote(n.id); return row;
    }) : [el("div", "n-none", "Chưa có ghi chú nào")]));
    $(".notes").hidden = false; place();
  } catch (e) { console.warn("notes:", e.message || e); }
}

// --- news from the program around the page
const news = {
  "system-tray::changed": draw,
  "themes": paint,
  "settings-changed": settings,
  "system::monitors-changed": (m) => { monitors = m; last = ""; place(); },
};
async function listen() {
  try {
    const { token, endpoint } = await call("get_self_token");
    const socket = new WebSocket(`${endpoint}?token=${encodeURIComponent(token)}`);
    socket.onopen = () => { for (const event in news) socket.send(JSON.stringify({ type: "subscribe", event })); };
    socket.onmessage = (e) => { const m = JSON.parse(e.data); if (m.type === "event" && news[m.event]) news[m.event](m.payload); };
    socket.onclose = () => setTimeout(async () => { draw(await call("get_system_tray_icons")); listen(); }, 3000);
  } catch (e) { console.error("tray: no news", e); setTimeout(listen, 5000); }
}

monitors = await call("get_connected_monitors");
paint(await call("state_get_themes"));
draw(await call("get_system_tray_icons"));
settings(await call("state_get_settings", { path: null }));
new ResizeObserver(() => { place(); hours(); }).observe(stack);
weather();
setInterval(weather, 15 * 60000);
$(".c-open").onclick = () => openDesktop(null, "main-window");
$(".c-new").onclick = () => openDesktop(null);
claude();
setInterval(claude, 3000);
$(".n-open").onclick = () => openNote("list");
$(".n-new").onclick = () => openNote("new");
setInterval(notes, 2000);
setInterval(research, 2000);
await listen();
await place();
await call("set_current_widget_status", { status: "Ready" });
await call("plugin:window|show", { label });

