// The ring of a session at work is turned by the program around this page (ring.cs), which is told where the rings are. As an animation here it costs
// a third of a core. Until the program has answered, the arc stands still.
let told = ""; setInterval(() => {
  const k = devicePixelRatio, at = []; let color = "";
  for (const arc of document.querySelectorAll(".c-mark .turn")) { const r = arc.ownerSVGElement.getBoundingClientRect(); if (!r.width) continue; at.push([r.left * k, r.top * k, r.width * k]); color = getComputedStyle(arc).stroke; }
  const key = JSON.stringify([at, color]); if (key === told) return; told = key;
  window.__TAURI_INTERNALS__.invoke("rings", { at, color }).then(() => document.documentElement.classList.add("rings"));
}, 300);
