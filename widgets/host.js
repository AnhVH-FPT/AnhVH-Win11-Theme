// What the page asks of the program around it (calls as in Seelen UI, for which it was first made): calls go to theme-widgets.exe, news come back from it.
(() => {
  const files = new Map(), waiting = new Map(), sockets = new Set(); let last = 0;
  const host = window.chrome.webview;
  host.addEventListener("message", ({ data }) => {
    if (data.event === "file") { files.set(data.payload.name, data.payload.text); return; }
    if (data.event) { dispatchEvent(new CustomEvent("host:" + data.event, { detail: data.payload })); for (const s of sockets) s.onmessage?.({ data: JSON.stringify({ type: "event", event: data.event, payload: data.payload }) }); return; }
    const w = waiting.get(data.id); if (!w) return;
    waiting.delete(data.id); data.error ? w[1](new Error(data.error)) : w[0](data.value);
  });
  const invoke = (name, args) => name === "get_self_token" ? Promise.resolve({ token: "-", endpoint: "host:" })
    : new Promise((yes, no) => { waiting.set(++last, [yes, no]); host.postMessage({ id: last, name, args: args ?? {} }); });
  // what goes wrong in the page is written to loi.log
  addEventListener("error", (e) => invoke("log", { text: e.message + " " + (e.filename || "").split("/").pop().split("?")[0] + ":" + e.lineno }));
  addEventListener("unhandledrejection", (e) => invoke("log", { text: String(e.reason?.stack || e.reason).slice(0, 400) }));
  window.__TAURI_INTERNALS__ = {
    invoke, metadata: { currentWindow: { label: btoa("@descent/tray?monitorId=" + window.__MONITOR__) } },
    convertFileSrc: (path) => "https://figures.example/" + encodeURIComponent(path.split("\\").pop()),
  };
  // The figures come by themselves when they change: no reading of files over and over.
  const get = window.fetch.bind(window);
  window.fetch = (at, how) => { const m = /^https:\/\/figures\.example\/([^?]+)/.exec(at), t = m && files.get(decodeURIComponent(m[1])); return t == null ? get(at, how) : Promise.resolve(new Response(t)); };
  invoke("files");
  window.WebSocket = class { constructor() { sockets.add(this); setTimeout(() => this.onopen?.()); } send() {} close() { sockets.delete(this); } };
})();
