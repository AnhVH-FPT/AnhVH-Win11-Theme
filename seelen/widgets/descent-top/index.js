// The five programs that use most of one thing. Opened by a click on its figure on the bar; closes on a click elsewhere, on Escape and on a
// second click on the figure. theme-panel.exe measures while this is open and writes top.json; names in it are never used as HTML.
const tauri = window.__TAURI_INTERNALS__;
const call = (name, args) => tauri.invoke(name, args);
const label = tauri.metadata.currentWindow.label;
const id = new TextDecoder().decode(Uint8Array.from(atob(label.replaceAll("-", "+").replaceAll("_", "/")), (c) => c.charCodeAt(0))).split("?")[0];
const kind = id.split("top-")[1];
const $ = (q) => document.querySelector(q), panel = $(".panel"), list = $(".list");
const el = (tag, cls, text) => { const e = document.createElement(tag); if (cls) e.className = cls; if (text !== undefined) e.textContent = text; return e; };
panel.classList.add(kind);
$(".head b").textContent = "❯ " + kind;
$(".head span").textContent = "5 chương trình dùng nhiều nhất";

const share = kind === "cpu" || kind === "gpu";
const number = (v, d) => v.toLocaleString("vi-VN", { minimumFractionDigits: d, maximumFractionDigits: d });
const say = (v) => share ? number(v, 1) + "%" : v >= 1024 ? number(v / 1024, 1) + " GB" : number(v, 0) + " MB";
const wait = (text) => list.replaceChildren(el("div", "wait", text));

const look = document.head.appendChild(document.createElement("style"));
async function paint() { const t = (await call("state_get_themes")).find((x) => x.id === "@descent/theme"); look.textContent = (t && t.sharedStyles) || ""; }

let open = false, opened = 0, hidden = 0, timer = 0, closing = 0, file = null, seen = 0;
async function read() {
  try {
    if (!file) file = (await call("get_user_envs")).APPDATA + "\\com.seelen.seelen-ui\\data\\descent-claude\\top.json";
    const r = await fetch(tauri.convertFileSrc(file) + "?t=" + Date.now(), { cache: "no-store" });
    if (!r.ok) throw new Error("HTTP " + r.status);
    const f = await r.json();
    if (f.at > opened && f.at !== seen) { seen = f.at; draw(f[kind]); }
  } catch (e) { console.warn("top:", e.message || e); }
  if (open && seen < opened && Date.now() - opened > 6000) wait("Chưa có số liệu. Khởi động lại Seelen rồi thử lại.");
}
function draw(rows) {
  if (!rows.length) { wait("Không có chương trình nào đang dùng."); return; }
  const most = share ? Math.max(rows[0].value, 10) : rows[0].value;
  list.replaceChildren(...rows.map((p) => {
    const row = el("div", "row"), name = el("div", "name", p.name + " "), bar = el("div", "bar"), fill = el("u");
    const pic = p.icon ? el("img") : el("i"); if (p.icon) { pic.src = p.icon; pic.alt = ""; }
    if (p.count > 1) name.append(el("small", "", "×" + p.count));
    name.title = p.name + (p.count > 1 ? " (" + p.count + " tiến trình)" : "");
    fill.style.width = Math.max(2, 100 * p.value / most) + "%"; bar.append(fill);
    row.append(pic, name, el("div", "value", say(p.value)), bar); return row;
  }));
}

async function hide() {
  if (!open) return;
  open = false; hidden = Date.now(); clearInterval(timer);
  await call("plugin:window|hide", { label });
  // Gone for good after a while, so that it keeps no memory; the next click makes it anew.
  closing = setTimeout(() => { if (!open) call("plugin:window|close", { label }).catch(console.error); }, 30000);
}
async function show(at) {
  // The click on the figure that took the focus away has closed it already.
  if (open) { hide(); return; }
  if (Date.now() - hidden < 350) return;
  clearTimeout(closing); open = true; opened = Date.now(); wait("Đang đo…");
  paint().catch(console.error);
  const all = await call("get_connected_monitors"), p = at.desiredPosition || { x: 0, y: 0 };
  const m = all.find((x) => p.x >= x.rect.left && p.x < x.rect.right && p.y >= x.rect.top && p.y < x.rect.bottom) || all[0], s = m.scaleFactor;
  const w = Math.ceil(panel.offsetWidth * s), h = Math.ceil(panel.offsetHeight * s), gap = Math.round(8 * s);
  const left = Math.round(Math.min(Math.max(p.x - w / 2, m.rect.left + gap), m.rect.right - gap - w)), top = Math.round(p.y + 4 * s);
  await call("set_self_position", { rect: { left, top, right: left + w, bottom: top + h } });
  await call("plugin:window|show", { label });
  await call("plugin:window|set_focus", { label });
  clearInterval(timer); timer = setInterval(read, 400);
}
addEventListener("blur", hide);
addEventListener("keydown", (e) => { if (e.key === "Escape") hide(); });

const listen = (event, act) => call("plugin:event|listen", { event, target: { kind: "Webview", label }, handler: tauri.transformCallback((e) => act(e.payload)) });
await paint();
await listen("widget::triggered", (p) => show(p).catch((e) => { open = false; console.error("top:", e); }));
await listen("widget::dismissed", hide);
await call("set_current_widget_status", { status: "Ready" });
