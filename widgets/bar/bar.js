// The island at the top right of the screen: the buttons, and below them the figures of the machine. Panels
// (five programs, power) open below it in the same window. The clock, the calendar and "Chỉnh sửa giao diện" are on the dock.
// Names of programs are never used as HTML.
const call = window.__TAURI_INTERNALS__.invoke;
const el = (tag, cls, text) => { const e = document.createElement(tag); if (cls) e.className = cls; if (text !== undefined) e.textContent = text; return e; };
const button = (cls, tip, act) => { const b = el("button", cls); b.title = tip; b.setAttribute("aria-label", tip); b.tabIndex = -1; /* or the first one gets the focus with the window, and shows its tip */ b.onclick = act; return b; };
const run = (what) => call("do", { what }).catch((e) => console.error("do:", what, e.message || e));
const file = async (name) => { const r = await fetch("https://figures.example/" + name + "?t=" + Date.now(), { cache: "no-store" }); if (!r.ok) throw new Error("HTTP " + r.status); return r.json(); };
const vi = (v, d) => v.toLocaleString("vi-VN", { minimumFractionDigits: d, maximumFractionDigits: d });
const speed = (v) => { const u = v >= 999.5e6 ? [1e9, "G"] : v >= 999.5e3 ? [1e6, "M"] : [1e3, "K"], n = v / u[0]; return vi(n, n < 9.95 && u[0] > 1e3 ? 1 : 0) + u[1]; };

// Lucide (ISC licence)
const icons = {
  snip: '<circle cx="6" cy="6" r="3"/><path d="M8.120 8.120 12 12M20 4 8.120 15.880M14.800 14.800 20 20"/><circle cx="6" cy="18" r="3"/>',
  terminal: '<path d="m4 17 6-6-6-6M12 19h8"/>',
  downloads: '<path d="M20 20a2 2 0 0 0 2-2V8a2 2 0 0 0-2-2h-7.900a2 2 0 0 1-1.690-.9L9.600 3.900A2 2 0 0 0 7.930 3H4a2 2 0 0 0-2 2v13a2 2 0 0 0 2 2ZM12 10v6M15 13l-3 3-3-3"/>',
  tasks: '<path d="M22 12h-2.480a2 2 0 0 0-1.930 1.460l-2.350 8.360a.25.25 0 0 1-.48 0L9.240 2.180a.25.25 0 0 0-.48 0l-2.350 8.360A2 2 0 0 1 4.490 12H2"/>',
  calc: '<rect width="16" height="20" x="4" y="2" rx="2"/><path d="M8 6h8M16 14v4M16 10h.01M12 10h.01M8 10h.01M12 14h.01M8 14h.01M12 18h.01M8 18h.01"/>',
  bluetooth: '<path d="m7 7 10 10-5 5V2l5 5L7 17"/>',
  wifi: '<path d="M12 20h.01M2 8.820a15 15 0 0 1 20 0M5 12.859a10 10 0 0 1 14 0M8.500 16.429a5 5 0 0 1 7 0"/>',
  wired: '<rect x="16" y="16" width="6" height="6" rx="1"/><rect x="2" y="16" width="6" height="6" rx="1"/><rect x="9" y="2" width="6" height="6" rx="1"/><path d="M5 16v-3a1 1 0 0 1 1-1h12a1 1 0 0 1 1 1v3M12 12V8"/>',
  none: '<path d="M12 20h.01M8.500 16.429a5 5 0 0 1 7 0M5 12.859a10 10 0 0 1 5.170-2.690M19 12.859a10 10 0 0 0-2.007-1.523M2 8.820a15 15 0 0 1 4.177-2.643M22 8.820a15 15 0 0 0-11.288-3.764M2 2l20 20"/>',
  loud: '<path d="M11 4.702a.7.7 0 0 0-1.203-.498L6.413 7.587A1.400 1.400 0 0 1 5.416 8H3a1 1 0 0 0-1 1v6a1 1 0 0 0 1 1h2.416a1.400 1.400 0 0 1 .997.413l3.383 3.384A.7.7 0 0 0 11 19.298ZM16 9a5 5 0 0 1 0 6M19.364 18.364a9 9 0 0 0 0-12.728"/>',
  mute: '<path d="M11 4.702a.7.7 0 0 0-1.203-.498L6.413 7.587A1.400 1.400 0 0 1 5.416 8H3a1 1 0 0 0-1 1v6a1 1 0 0 0 1 1h2.416a1.400 1.400 0 0 1 .997.413l3.383 3.384A.7.7 0 0 0 11 19.298ZM22 9l-6 6M16 9l6 6"/>',
  battery: '<rect width="16" height="10" x="2" y="7" rx="2"/><path d="M22 11v2"/><rect class="level" x="4" y="9" height="6" rx="1" stroke="none" fill="currentColor"/>',
  bell: '<path d="M10.268 21a2 2 0 0 0 3.464 0M3.262 15.326A1 1 0 0 0 4 17h16a1 1 0 0 0 .74-1.673C19.410 13.956 18 12.499 18 8A6 6 0 0 0 6 8c0 4.499-1.411 5.956-2.738 7.326"/>',
  quick: '<path d="M20 7h-9M14 17H5"/><circle cx="17" cy="17" r="3"/><circle cx="7" cy="7" r="3"/>',
  power: '<path d="M12 2v10M18.400 6.600a9 9 0 1 1-12.770.04"/>', lock: '<rect width="18" height="11" x="3" y="11" rx="2"/><path d="M7 11V7a5 5 0 0 1 10 0v4"/>',
  sleep: '<path d="M20.985 12.486a9 9 0 1 1-9.473-9.472c.405-.022.617.46.402.803a6 6 0 0 0 8.268 8.268c.344-.215.825-.004.803.401"/>', restart: '<path d="M3 12a9 9 0 1 0 9-9 9.750 9.750 0 0 0-6.740 2.740L3 8M3 3v5h5"/>',
  signout: '<path d="m16 17 5-5-5-5M21 12H9M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4"/>',
};
const icon = (name, ink) => { const s = el("span", "ic"); s.innerHTML = `<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">${icons[name]}</svg>`; if (ink) s.style.color = `var(--d-${ink})`; return s; };

const look = document.head.appendChild(document.createElement("style"));
const paint = (themes) => { look.textContent = themes[0].sharedStyles; };
const screen = (await call("get_connected_monitors"))[0], scale = screen.scaleFactor;
document.documentElement.style.setProperty("--screen", (screen.rect.right - screen.rect.left) / scale + "px");
paint(await call("state_get_themes"));

// --- the island
const bar = el("div", "bar"), right = el("div", "island right"), panel = el("div", "panel"); panel.hidden = true;
bar.append(right); document.body.append(bar, panel);


const row1 = el("div", "row"), row2 = el("div", "row figures"); right.append(row1, row2);
for (const [name, ink, tip] of [["snip", "pink", "Chụp một vùng màn hình"], ["terminal", "teal", "Mở Terminal"], ["downloads", "amber", "Mở thư mục Tải xuống"], ["tasks", "violet", "Mở Task Manager"], ["calc", "blue", "Mở máy tính"]]) { const b = button("", tip, () => run(name)); b.append(icon(name, ink)); row1.append(b); }
const lang = button("lang", "Đổi ngôn ngữ gõ", () => run("language")), blue = button("", "Bluetooth", () => run("bluetooth")), net = button("", "Mạng", () => run("quick")), sound = button("", "Âm thanh", () => run("quick")), power = button("bat", "Pin", () => run("quick")),
  bell = button("", "Thông báo", () => run("notes")), quick = button("", "Cài đặt nhanh", () => run("quick")), off = button("", "Khóa, ngủ, khởi động lại, tắt máy", () => toggle("power", off, powers));
blue.append(icon("bluetooth")); bell.append(icon("bell")); quick.append(icon("quick")); off.append(icon("power"));
row1.append(lang, blue, net, sound, power, bell, quick, off);

const curve = el("canvas", "curve"), out = {}; curve.title = "Tải GPU trong khoảng một phút gần nhất"; row2.append(curve);
const names = { gpu: "GPU", vram: "bộ nhớ card đồ họa", cpu: "bộ xử lý", ram: "bộ nhớ" };
for (const k of ["gpu", "vram", "cpu", "ram"]) { const b = button("fig " + k, `5 chương trình dùng nhiều ${names[k]} nhất`, () => toggle(k, b, () => five(k))); b.append(el("i", "", k.toUpperCase()), out[k] = el("b", "", "–")); row2.append(b); }
for (const [k, name, tip] of [["net", "Mạng", "Mạng: ↓ tải xuống, ↑ tải lên (byte mỗi giây)"], ["disk", "Đĩa", "Ổ đĩa: R đọc, W ghi (byte mỗi giây)"]]) { const s = el("span", "fig " + k); s.title = tip; s.append(el("i", "", name), out[k + 1] = el("b", "one"), out[k + 2] = el("b", "two")); row2.append(s); }

let last = {};
function news(f) {
  lang.textContent = f.lang;
  if (f.net !== last.net) { net.replaceChildren(icon(f.net)); net.title = { wifi: "Đang dùng Wi-Fi", wired: "Đang dùng mạng dây", none: "Không có mạng" }[f.net]; }
  if (f.volume !== last.volume) { sound.replaceChildren(icon(f.volume > 0 ? "loud" : "mute")); sound.title = f.volume < 0 ? "Đang tắt tiếng" : `Âm lượng ${f.volume}%`; }
  power.hidden = f.battery < 0;
  if (f.battery !== last.battery || f.plugged !== last.plugged) { const b = icon("battery", f.plugged ? "teal" : f.battery <= 15 ? "pink" : ""); b.querySelector(".level").setAttribute("width", 12 * f.battery / 100); power.replaceChildren(b, el("b", "", f.battery + "%")); power.title = `Pin ${f.battery}%` + (f.plugged ? ", đang cắm sạc" : ""); }
  last = f; fit();
}
// --- figures, and the run of the GPU drawn like a ball and its trail
const past = [];
function draw(v) {
  past.push(v); if (past.length > 30) past.shift();
  const w = curve.width = 26 * devicePixelRatio, h = curve.height = 18 * devicePixelRatio, c = curve.getContext("2d"), r = h * .11, top = Math.min(100, Math.max(22, ...past) * 1.15);
  const x = (i) => r * 2 + (w - r * 4) * (past.length < 2 ? 1 : i / (past.length - 1)), y = (p) => h - r * 2 - (h - r * 4) * Math.min(1, p / top);
  c.lineWidth = h * .1; c.lineCap = "round";
  for (let i = 1; i < past.length; i++) {
    const t = i / (past.length - 1), m = (x(i - 1) + x(i)) / 2, mix = (a, b) => Math.round(a + (b - a) * t);
    c.strokeStyle = `rgba(${mix(64, 154)},${mix(200, 124)},${mix(210, 248)},${(.15 + .85 * t).toFixed(2)})`; c.beginPath(); c.moveTo(x(i - 1), y(past[i - 1])); c.bezierCurveTo(m, y(past[i - 1]), m, y(past[i]), x(i), y(past[i])); c.stroke();
  }
  const a = x(past.length - 1), b = y(past.at(-1)); c.fillStyle = "rgba(154,124,248,.35)"; c.beginPath(); c.arc(a, b, r * 1.9, 0, 7); c.fill(); c.fillStyle = "#b9a5ff"; c.beginPath(); c.arc(a, b, r, 0, 7); c.fill();
}
let had = 0;
async function figures() {
  try {
    const f = await file("machine.json"); if (f.at === had || Date.now() - f.at > 20000) return; had = f.at;
    out.gpu.textContent = vi(f.gpu, 0) + "%"; out.vram.textContent = vi(f.vram, 1) + "/" + vi(f.vramAll, 0) + "G"; out.cpu.textContent = vi(f.cpu, 0) + "%"; out.ram.textContent = vi(f.ram, 0) + "%";
    out.net1.textContent = "↓" + speed(f.down); out.net2.textContent = "↑" + speed(f.up); out.disk1.textContent = "R" + speed(f.read); out.disk2.textContent = "W" + speed(f.write); draw(f.gpu);
  } catch (e) { console.warn("figures:", e.message || e); }
}

// --- one panel at a time, under what opened it
let open = null, stop = null;
function toggle(name, from, fill) {
  const same = open === name; shut(); if (same) return;
  open = name; panel.className = "panel " + name; panel.hidden = false; stop = fill() || null; from.classList.add("on");
  const f = from.getBoundingClientRect(), all = document.body.clientWidth, w = panel.offsetWidth;
  panel.style.left = Math.round(Math.min(Math.max(8, f.left + f.width / 2 - w / 2), all - w - 8)) + "px"; fit();
}
function shut() { if (!open) return; stop?.(); stop = null; open = null; panel.hidden = true; panel.replaceChildren(); document.querySelectorAll(".on").forEach((e) => e.classList.remove("on")); fit(); }
addEventListener("host:close", shut); addEventListener("host:news", (e) => news(e.detail)); addEventListener("host:themes", (e) => paint(e.detail));
// The window is cut to this. Asked for once per frame at most, and only when it is another shape.
let shape = "", asked = false;
function fit() {
  if (asked) return; asked = true;
  setTimeout(() => {
    asked = false; const all = [right].concat(open ? [panel] : []).map((e) => { const r = e.getBoundingClientRect(); return [Math.floor(r.left * scale) - 1, Math.floor(r.top * scale) - 1, Math.ceil(r.right * scale) + 1, Math.ceil(r.bottom * scale) + 1]; });
    const key = JSON.stringify([all, !!open]); if (key !== shape) { shape = key; call("bar_place", { islands: all, panel: !!open }).catch(console.error); }
  });
}
new ResizeObserver(fit).observe(panel);

const head = (text, note) => { const h = el("div", "head"); h.append(el("b", "", text), el("span", "", note || "")); return h; };
function five(k) {
  const list = el("div", "list"), from = Date.now(); let seen = 0; list.append(el("div", "wait", "Đang đo…")); panel.append(head("❯ " + k.toUpperCase(), "5 chương trình dùng nhiều nhất"), list);
  const share = k === "cpu" || k === "gpu", say = (v) => share ? vi(v, 1) + "%" : v >= 1024 ? vi(v / 1024, 1) + " GB" : vi(v, 0) + " MB";
  const look = async () => {
    if (Date.now() - from > 60000) { shut(); return; } // measuring costs a little
    try {
      await call("top_alive"); const f = await file("top.json"); if (open !== k || f.at <= from || f.at === seen) return; seen = f.at; const rows = f[k];
      if (!rows.length) { list.replaceChildren(el("div", "wait", "Không có chương trình nào đang dùng.")); return; }
      const most = share ? Math.max(rows[0].value, 10) : rows[0].value;
      list.replaceChildren(...rows.map((p) => { const row = el("div", "prog"), name = el("div", "name", p.name + " "), b = el("div", "meter"), fill = el("u"), pic = el(p.icon ? "img" : "i"); if (p.icon) { pic.src = p.icon; pic.alt = ""; } if (p.count > 1) name.append(el("small", "", "×" + p.count)); fill.style.width = Math.max(2, 100 * p.value / most) + "%"; b.append(fill); row.append(pic, name, el("div", "value", say(p.value)), b); return row; }));
    } catch (e) { console.warn("top:", e.message || e); }
  };
  look(); const t = setInterval(look, 500); return () => clearInterval(t);
}
// What ends the work of the day is asked twice.
function choices(rows) {
  let sure = null;
  for (const [what, text, twice] of rows) {
    const b = button("choice", text, () => { if (twice && sure !== what) { sure = what; panel.querySelectorAll(".sure").forEach((x) => { x.classList.remove("sure"); x.lastChild.textContent = x.title; }); b.classList.add("sure"); b.lastChild.textContent = "Bấm lần nữa"; return; } shut(); run(what); });
    b.append(icon(what === "off" ? "power" : what), el("span", "", text)); panel.append(b);
  }
}
const powers = () => choices([["lock", "Khóa máy"], ["sleep", "Ngủ"], ["signout", "Đăng xuất", 1], ["restart", "Khởi động lại", 1], ["off", "Tắt máy", 1]]);

news(await call("bar_news")); draw(0); figures(); setInterval(figures, 1000); fit();
