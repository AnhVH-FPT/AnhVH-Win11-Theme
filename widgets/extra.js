// The ring of a session at work, a few steps a second. The picture is turned as a whole, in a layer of its own: nothing is laid out or painted again.
let turn = 0; setInterval(() => {
  const rings = document.querySelectorAll(".c-mark:has(.turn) svg"); if (!rings.length) return;
  turn = (turn + 45) % 360; for (const r of rings) r.style.transform = `rotate(${turn}deg)`;
}, 200);
