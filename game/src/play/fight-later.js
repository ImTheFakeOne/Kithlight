// Stands in for src/battle until it is here: the rules play the battle out by themselves, quickly.
import { Battle } from "../rules/battle.js"; import { settle } from "../rules/shop.js"; import { speak } from "./talk.js"; import { count, take } from "../rules/shop.js";
export function* fight(game, o) {
  const b = new Battle(game.save.team, o.foes, { wild: o.wild, night: game.night, known: game.save.befriended }); b.start(); game.battle = {}; let threw = false; yield .6; const want = o.wild && game.save.team.length < 3;
  for (let n = 0; n < 200 && !b.over; n++) { const mine = b.choose(0), t = b.view(1, 0) ? 2 : 3, f = b.view(1, t - 2); if (want && !b.needsSwap(0) && f && f.hp < f.maxHp * .55 && count(game.save, "paper") && b.whyNot(0, 0, { type: "Lantern", item: "paper", target: t }) === "") { take(game.save, "paper"); threw = true; mine[0] = { type: "Lantern", item: "paper", target: t }; } b.resolve(mine, b.choose(1)); yield .08; }
  const l = settle(game.save, b, { rival: o.rival, prize: o.prize, place: game.map.name }); game.battle = null; yield* speak(game, [b.result === 1 ? "They were too strong this time." : b.caught.length ? "The light holds." : "You did it!", ...l.filter(x => x.kind !== "Xp").map(x => x.text)]); return { won: b.result === 0, lost: b.result === 1, ran: b.result === 2, caught: b.caught, threw };
}
