import { fresh } from "./save.js";
export function* title(game) { game.mode = "title"; const d = game.saves.read(0); yield* game.play(d ?? fresh("Keeper"), 0); }
export function* menu() {} export function* shop() {}
