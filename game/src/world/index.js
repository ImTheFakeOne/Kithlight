// Every map, by id.
import bidewell from "./bidewell.js"; import dawdle from "./dawdle.js"; import { resthouse, lanternshop, homeBatch, homeAmbler } from "./insides.js";
export const MAPS = Object.fromEntries([bidewell, dawdle, resthouse, lanternshop, homeBatch, homeAmbler].map(m => [m.id, m]));
export const START = { map: "bidewell", ...bidewell.start, hour: 16 };
