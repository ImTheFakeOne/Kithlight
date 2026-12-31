// A place to type. The letters are ours; under them lies a real, unseen text box, so phones bring up their keyboard and pasting works.
export function createField(engine, kit) {
  let box = null, now = null, used = false, spot = null, typing = false, long = false; const doc = globalThis.document;
  function make(area) { box?.remove(); long = area; box = doc.createElement(area ? 'textarea' : 'input'); box.setAttribute('autocomplete', 'off'); box.setAttribute('autocapitalize', area ? 'off' : 'words'); box.setAttribute('spellcheck', 'false'); box.style.cssText = 'position:absolute;opacity:0;border:0;padding:0;margin:0;font-size:16px;resize:none;background:transparent;cursor:text;z-index:2'; engine.overlay.after(box); box.addEventListener('focus', () => { typing = true; }); box.addEventListener('blur', () => { typing = false; }); box.addEventListener('input', () => { if (!now) return; if (!long) box.value = box.value.replace(/[\n\t]/g, '').slice(0, now.max); now.change?.(box.value); }); }
  const f = {
    get typing() { return typing; }, begin() { used = false; },
    /** The unseen box goes where the drawn one is. */
    place(id, x, y, w, h, o) { if (!box || now?.id !== id) { make(!!o.long); box.value = o.value ?? ''; box.readOnly = !!o.fixed; box.setAttribute('aria-label', o.label ?? 'Text'); } else if (!typing && box.value !== (o.value ?? '')) box.value = o.value ?? ''; now = { id, ...o }; used = true; const k = engine.size.scale / (globalThis.devicePixelRatio || 1), c = engine.overlay, s = [c.offsetLeft + x * k, c.offsetTop + y * k, w * k, h * k].map(Math.round).join(); if (s !== spot) { spot = s; const [l, t, W, H] = s.split(','); Object.assign(box.style, { left: l + 'px', top: t + 'px', width: W + 'px', height: H + 'px' }); } },
    end() { if (!used && box) f.close(); }, close() { if (box) { box.blur(); box.remove(); box = now = spot = null; typing = false; } },
    focus() { if (box) { box.focus({ preventScroll: true }); if (now?.fixed) box.select(); else box.setSelectionRange(box.value.length, box.value.length); typing = doc.activeElement === box; } }, blur() { box?.blur(); typing = false; },
    key(e) { if (e.key === 'Enter' && !long || e.key === 'Escape') { e.preventDefault(); const g = now; f.blur(); if (e.key === 'Enter') { kit.sound('Click'); g?.enter?.(); } } },
    /** A copy of the words in it, by whichever way this browser allows. */
    async copy(text) { try { await navigator.clipboard.writeText(text); return true; } catch { try { f.focus(); box.select(); const ok = doc.execCommand('copy'); f.blur(); return ok; } catch { return false; } } },
    /** A line to write on. o: value, max, change(text), enter(), label, quiet (words shown when it's empty). */
    line(id, x, y, w, h, o) {
      const a = kit.area(id, x, y, w, h, o); kit.panel(typing ? 'lit' : 'slot', x, y, w, h); if (a.focus && kit.kind !== 'touch') kit.rim(x, y, w, h); f.place(id, x, y, w, h, o); if (a.pressed) f.focus(); const v = o.value ?? '', at = 8 + kit.measure(v) + (v.endsWith(' ') ? 4 : 0);
      kit.middle(v || (typing ? '' : o.quiet ?? ''), x + 8, y, w - 16, h, { align: 'left', color: v ? 'ink2' : 'stone3' }); if (typing && kit.t % 1 < .6) kit.rect(x + Math.min(at, w - 8) + 1, y + Math.round(h / 2) - 6, 1, 12, 'ink2');
    },
    /** A sheet of text to copy from, or to paste into. */
    sheet(id, x, y, w, h, o) { const a = kit.area(id, x, y, w, h, o); kit.panel(typing ? 'lit' : 'well', x, y, w, h); if (a.focus && kit.kind !== 'touch') kit.rim(x, y, w, h); f.place(id, x, y, w, h, { ...o, long: true }); if (a.pressed) f.focus(); const v = o.value ?? ''; kit.clip(x + 4, y + 4, w - 8, h - 8, () => { const n = Math.floor((h - 12) / kit.line('small')); if (v) kit.text(v.slice(0, 1400), x + 8, y + 5, { font: 'small', w: w - 16, lines: n, color: 'earth2', spill: true }); else kit.middle(o.quiet ?? '', x + 8, y, w - 16, h, { color: 'earth3', wrap: true }); }); },
  };
  return f;
}
