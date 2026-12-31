// How likely a wild kith is to step into a lantern and stay. The throw itself is in battle.js.
import { allSpecies, f, lanterns } from './data.js';

/** @typedef {import('./data.js').Status} Status */
/** What the moment is like when a lantern is thrown. @typedef {{turn:number, night:boolean, known:boolean, species:import('./data.js').Species, level:number}} Moment */

/** @param {string} key @returns {import('./data.js').Lantern} the paper one if there is no such lantern */
export const getLantern = key => lanterns.find(l => l.key === key) ?? lanterns[0];
/** @param {string} key */
export const isLantern = key => lanterns.some(l => l.key === key);

/** How many times as good as paper it is right now. @param {string} key @param {Moment} m */
export function bonus(key, m) {
  switch (key) {
    case 'glass': return 1.5;
    case 'silver': return 2;
    case 'moonlit': return m.night ? 3 : 1;
    case 'dawn': return m.turn <= 1 ? 5 : 1;
    case 'patient': return Math.min(4, f(1 + f(f(.3) * Math.max(0, m.turn - 1))));
    case 'kindred': return m.known ? 3.5 : 1;
    case 'cradle': return Math.max(1, f((41 - m.level) / 10));
    case 'everlight': return 255;
    default: return 1;
  }
}
const SLEEPY = new Set(['Dazed', 'Frozen']), POORLY = new Set(['Scorched', 'Blighted', 'Chilled', 'Weary', 'Rooted']);
/** @param {Iterable<Status>} conditions */
export function conditionBonus(conditions) { let b = 1; for (const s of conditions) b = Math.max(b, SLEEPY.has(s) ? 2.5 : POORLY.has(s) ? 1.5 : 1); return b; }
/** 1 to 255. At full health a plain lantern gives a third of the kith's own rate, and with one Vigor left nearly all of it.
 *  @param {number} hp @param {number} max @param {string} key @param {Moment} m @param {Iterable<Status>} conditions */
export function pull(hp, max, key, m, conditions) {
  if (key === 'everlight') return 255; const whole = f(3 * max);
  return Math.min(255, Math.max(1, f(f(f(f(f(whole - f(2 * hp)) / whole) * m.species.catchRate) * bonus(key, m)) * conditionBonus(conditions))));
}
/** The chance that the light holds through one flicker. Four in a row and the kith stays. @param {number} pull */
export const holds = pull => pull >= 255 ? 1 : f(Math.pow(f(pull / 255), .1875));
/** The chance of an extra bright light, which needs only one flicker. Grows with the field book. @param {number} pull @param {number} befriended how many species */
export function bright(pull, befriended) {
  const share = f(befriended / allSpecies.length), by = share > f(.9) ? 2.5 : share > .75 ? 2 : share > .5 ? 1.5 : share > .25 ? 1 : share > f(.05) ? .5 : 0;
  return f(f(f(pull / 255) / 6) * by);
}
/** The whole chance, 0 to 1. @param {number} pull @param {number} befriended */
export function chance(pull, befriended) {
  if (pull >= 255) return 1; const h = holds(pull), b = Math.min(1, bright(pull, befriended));
  return f(f(b * h) + f(f(f(f(f(1 - b) * h) * h) * h) * h));
}
