// Makes any sample by its key: "s:pluck:60" a note of the band, "e:hit:0" an effect, "b:stream" a bed, "c:day:2" a caller.
import { makeSample } from "./voices.js"; import { paint } from "./effects.js"; import { bed, caller } from "./ambience.js";
export function make(key, sr) { const k = key.slice(2), i = k.lastIndexOf(":"); switch (key[0]) { case "s": return makeSample(k, sr); case "e": return { data: paint(k.slice(0, i), +k.slice(i + 1), sr) }; case "b": return { data: bed(k, sr) }; case "c": return { data: caller(k.slice(0, i), +k.slice(i + 1), sr) }; } }
