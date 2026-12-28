// The load of the main GPU over the last while, drawn like the balls and their trails on the wallpaper.
const main = gpus.reduce((best, gpu) => gpu.dedicatedMemoryTotal > best.dedicatedMemoryTotal ? gpu : best, gpus[0]);
const ctx = canvas.getContext("2d");
// The drawing context outlives each redraw, so it can carry the history.
if (!ctx.past) ctx.past = [];
ctx.past.push(main.usage);
if (ctx.past.length > 30) ctx.past.shift();
const past = ctx.past, w = canvas.width, h = canvas.height, r = h * 0.13;
const x = (i) => r * 2 + (w - r * 4) * (past.length < 2 ? 1 : i / (past.length - 1));
// The top is the highest load seen lately (never under 25%), so that light work shows as a curve too.
const top = Math.min(100, past.reduce((most, v) => Math.max(most, v), 22) * 1.15);
const y = (v) => h - r * 1.6 - (h - r * 3.2) * Math.min(1, v / top);
ctx.lineWidth = h * 0.1; ctx.lineCap = "round";
// The trail fades out behind the ball, from violet to teal. (Seelen does not let a script fill a gradient.)
for (let i = 1; i < past.length; i++) {
  const t = i / (past.length - 1), m = (x(i - 1) + x(i)) / 2;
  const mix = (from, to) => Math.round(from + (to - from) * t);
  ctx.strokeStyle = "rgba(" + mix(64, 154) + "," + mix(200, 124) + "," + mix(210, 248) + "," + (0.15 + 0.85 * t).toFixed(2) + ")";
  ctx.beginPath(); ctx.moveTo(x(i - 1), y(past[i - 1]));
  ctx.bezierCurveTo(m, y(past[i - 1]), m, y(past[i]), x(i), y(past[i]));
  ctx.stroke();
}
const ex = x(past.length - 1), ey = y(past[past.length - 1]);
ctx.fillStyle = "rgba(154,124,248,.35)"; ctx.beginPath(); ctx.arc(ex, ey, r * 1.9, 0, 7); ctx.fill();
ctx.fillStyle = "#b9a5ff"; ctx.beginPath(); ctx.arc(ex, ey, r, 0, 7); ctx.fill();
