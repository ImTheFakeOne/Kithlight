// Makes samples away from the game's own thread, so no frame waits for them.
import { make } from "./make.js";
onmessage = e => { const { key, sr } = e.data; try { const s = make(key, sr); postMessage({ key, sr, data: s.data, loop: s.loop }, [s.data.buffer]); } catch (x) { postMessage({ key, sr, error: String(x) }); } };
postMessage({ ready: true });
