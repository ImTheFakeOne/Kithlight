// The Dawdle: an hour's walk from Bidewell to Softly Wood. Nobody has ever done it in an hour.
// North is up, and so is uphill. The road starts at the foot of this drawing.
import { many, run, patch, woods } from "./draw.js";

// T woods, g grass, m long meadow grass, p the road, d a trodden path, o moss, w water, s sand
const ground = [
  "TTTTTTTTTTTTTTTTTTTTTggppggTTTTTTTTTTTTTTTTTTTTT", // 0
  "TTTTTTTTTTTTTTTTTTTTTggppggTTTTTTTTTTTTTTTTTTTTT", // 1
  "TTTTTTTTTTTTTTTTTTTTTggppggTTTTTTTTTTTTTTTTTTTTT", // 2
  "TTTTTTTTTTTTTTTTTTTggggppgggTTTTTTTTTTTTTTTTTTTT", // 3
  "TTTTTTTTTTTTTTgggggggggppggggggTTTTTTTTTTTTTTTTT", // 4
  "TTTTTTTTTTTTmmmmmmgggggppggggggggTTTTTTTTTTTTTTT", // 5
  "TTTTTTTTTTTmmmmmmmmmgggppggggggggggggTTTTTTTTTTT", // 6
  "TTTTTTTTTTmmmmmmmmmmmggppggggggggggggggggTTTTTTT", // 7
  "TTTTTTTTTTmmmmmmmmmmmggppgggggggggggggggggTTTTTT", // 8
  "TTTTTTTTTTTmmmmmmmmmgggppgggggggggggggggggTTTTTT", // 9
  "TTTTTTTTTTTTTmmmmmgggggppgggggggggTTgggggTTTTTTT", // 10
  "TTTTTTTTTTTTTTTggggggggppggggggTTTTTTTTTTTTTTTTT", // 11
  "TTTTTTTTTTTTTTTTTTTTTggppggTTTTTTTTTTTTTTTTTTTTT", // 12
  "TTTTTTTTTTTTTTTTTTTTTggppggTTTTTTTTTTTTTTTTTTTTT", // 13
  "TTTTTTTTTTTTTTTTTTTTTggppggTTTTTTTTTTTTTTTTTTTTT", // 14
  "wwwwwwwwwwwwwTTTTTTTTggppggTTTTTTTTTTTTTTTTTTTTT", // 15
  "wwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwTTTTTTTTTTTTTTT", // 16
  "wwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwwTTTTTTTTTT", // 17
  "TTTTTTTTTTTwwwwwwwwwwwwwwwwwwwwwwwwwwwwwTTTTTTTT", // 18
  "TTTTTTTTTTTTTTTTTTTTTggppggTTTTTwwwwwwwwwTTTTTTT", // 19
  "TTTTTTTTTTTTTTTTTTTggggppggggggTTTTTTwwwwwwTTTTT", // 20
  "TTTTTTTTTTTTTTTTTggggggppggggggggTTTTTTwwwwwTTTT", // 21
  "TTTTTTTTTTTTTTTTggggggpppggppgggggTTTTTTwwwwTTTT", // 22
  "TTTTTTTTTTTTTTTTgggggpppgggppppgggTTTTTTTwwwTTTT", // 23
  "TTTTTTTTTTTTTTTTTggggppggggggppppggTTTTTTwwwTTTT", // 24
  "TTTTTTTTTTTTTTTTTTggpppggggggggppppgTTTTTwwwTTTT", // 25
  "TTTTTTTTTTTTTTTTgggpppggggggTTTggppgTTTTTwwwTTTT", // 26
  "TTTTTTTTTTTTTTTgggpppggTTTTTTTTTgppgTTTTTwwwTTTT", // 27
  "TTTTTTTTTTTTTTgggpppggTTTTTTTTTTgppgTTTTTwwwTTTT", // 28
  "TTTTTTTTTTTTTgggpppggTTTTTTTTTTTgppgTTTTwwwwwTTT", // 29
  "TTTTTTTTTTTTgggpppggTTTTTTTTTTTTgppoTTTTwwwwwTTT", // 30
  "TTTooTTTTTTTggpppggTTTTTTTTTTTTTgppoTTsswwwwwwTT", // 31
  "TTooooTTTTTggpppgTTTTTTTTTTTTTTToppoossswwwwwTTT", // 32
  "TTTooooTTTgggppggTTTTTTTTTTTTTTToppoosssswwwTTTT", // 33
  "TTTTooogTTggpppgTTTTTTTTTTTTTTTooooooossTwwwTTTT", // 34
  "TTTTooggggggppggTTTTTTTTTTTTTTooooooooooowwwTTTT", // 35
  "TTTTTggggggpppgTTTTTTTTTTTTTTToooooooooowwwwTTTT", // 36
  "TTTTTTgggggpppgggTTTTTTTTTTTTToooooooooowwwTTTTT", // 37
  "TTTTTTTgmmmmppgggTTTTTTTTTTTTooooooooooowwwTTTTT", // 38
  "TTTTTTgmmmmmppggggTTTTTTTTTTTooooooooooowwwTTTTT", // 39
  "TTTTTTmmmmmmmppgggTTTTTTTTTTTooooooooooowwwTTTTT", // 40
  "TTTTTTmmmmmmmppggggTTTTTTTTTTooooooooooowwwTTTTT", // 41
  "TTTTTTmmmmmmmpppggTTTTTTTTTTTooooooooooowwwTTTTT", // 42
  "TTTTTTTmmmmmmmppggTTTTTTTTTTTToooooooooowwwTTTTT", // 43
  "TTTTTTTmmmmmmppggTTTTTTTTTTTTooooooppooowwwTTTTT", // 44
  "TTTTTTTTTmmmgppggTTTTTTTTTTTTToooopppooowwwTTTTT", // 45
  "TTTTTTTTTTTggppggTTTTTTTTTTTTTooooppoooowwwTTTTT", // 46
  "TTTTTTTTTTggpppggTTTTTTTTTTTTTTooppoooooTwwwTTTT", // 47
  "TTTTTTTTTTggppppggTTTTTTTgggggggppooooooTwwwTTTT", // 48
  "TTTTTTTTTTTgggpppgggTTTTTgpppppppgoooooTTwwwTTTT", // 49
  "TTTTTTTTTTTTgggpppgggTTTgppgggggggTggTTTTwwwTTTT", // 50
  "TTTTTTTTTTTTTgggpppgggTgppggTTTTTTTTTTTTTwwwTTTT", // 51
  "TTTTTTTTTTTTTTTggppppggppggTTTTTTTTTTTTTTwwwwTTT", // 52
  "TTTTTTTTTTTTgggggggppppppggggTTTTTTTTTTTTwwwTTTT", // 53
  "TTTTTTTTTgggggggggggppppggggggTTTTTTTTTTTwwwTTTT", // 54
  "TTTTTTTTTggggggggggggpppgggggggTTTTTTTTTTwwwTTTT", // 55
  "TTTTTTTTTggggggggdggggpppgggggggTTTTTTTTTwwwTTTT", // 56
  "TTTTTTTTgggggdddddgggggppgggggggTTTTTTTTTwwwTTTT", // 57
  "TTTTTTTggdddddggggggggggppgggggTTTTTTTTTTwwwTTTT", // 58
  "TTTTTTTgddggggggggggggggpppgggTTTTTTTTTTTwwwTTTT", // 59
  "TTTTTTTgdgTggggggggggggggppgTTTTTTTTTTTTTwwwTTTT", // 60
  "TTTTTTTgdgTTTTTggggggggggppgTTTTTTTTTTTTTwwwTTTT", // 61
  "TTTTTTgddgTTTTTTTTTTTTgggppgTTTTTTTTTTTTTwwwTTTT", // 62
  "TTTTTTgddgTTTTTTTTTTTTgggppgTTTTTTTTTTTTwwwwTTTT", // 63
  "TTTTTTgddTTTTTTTTTTTTTgggppgTTTTTTTTTTTTwwwTTTTT", // 64
  "TTTTTTgdgTTTTTTTTTTTTTgggppgTTTTTTTTTTTTwwwTTTTT", // 65
  "TTTTTTgdgTTTTTTTTTTTTTggpppgTTTTTTTTTTTTwwwTTTTT", // 66
  "TTTTTTgdgTTTTTTTTTTTTgggppggTTTTTTTTTTTwwwwTTTTT", // 67
  "TTTTTTgdgTTTTTTTTgTTgggpppTTTTTTTTTTTTTwwwTTTTTT", // 68
  "TTTTTgddgTTTTTTTggggggpppggggTTTTTTTTTTwwwTTTTTT", // 69
  "TTTTTgddgTTTTTmmmmmggpppggggggTTTTTTTTTwwwTTTTTT", // 70
  "TTTTTgddgTTTTmmmmmmmgppgggggggggTTTTTTwwwwTTTTTT", // 71
  "TTTTTgddgTTTTmmmmmmmpppgggggggggTTTTTTwwwTTTTTTT", // 72
  "TTTTTgdgTTTTmmmmmmmmppgggggggggggTTTTTwwwTTTTTTT", // 73
  "TTTTTgdgTTTmmmmmmmmpppgggggggggggggTTTwwwTTTTTTT", // 74
  "TTTTTgdgTTTmmmmmmmmppmgggggggggggggssswwwTTgggTT", // 75
  "TTTTTgdgTTTmmmmmmmmppmgggggggggggggssswwwTggggTT", // 76
  "TTTTTgdgTTTmmmmmmmmppgggggggggggggsssswwwwgggggT", // 77
  "TTTTgddgTTTmmmmmmmpppgggggggggggggsssswwwwggggTT", // 78
  "TTTTgddgTTTTgmmmmmppggggmmmmmgggggssssswwwTgggTT", // 79
  "TTTTgddgTTTTggggggppgggmmmmmmmmmggssssswwwTTTTTT", // 80
  "TTTTgddgTTTTTgggggpppgmmmmmmmmmmgggsssswwwTTTTTT", // 81
  "TTTTgddgTTTTTggggggppgmmmmmmmmmmgggsssTwwwTTTTTT", // 82
  "TTTTgddgTTTTTTTggggpppgmmmmmmmmgggggTTTwwwwTTTTT", // 83
  "TTTTTgdgTTTTTTTTTgggppggmmmmmTTTTTTTTTTTwwwwTTTT", // 84
  "TTTTTgdgTTTTTTTTTgTgppggggTTTTTTTTTTTTTTTwwwwTTT", // 85
  "TTTTTgdgTTTTTTTTTTTgpppgTTTTTTTTTTTTTTTTTTwwwwwT", // 86
  "TTTTTgdgTTTTTTTTTTTggppgTTTTTTTTTTTTTTTTTTTwwwww", // 87
  "TTTTTgdgTTTTTTTTTTTggppggTTTTTTTTTTTTTTTTTTTwwww", // 88
  "TTTTTgdgTTTTTTTTTTTggppggTTTTTTTTTTTTTTTTTTTTwww", // 89
  "TTTTTgdgTTTTTTTTTTTggppggTTTTTTTTTTTTTTTTTTTTTww", // 90
  "TTTTTgddgTTTTTTTTTTTgppggTTTTTTTTTTTTTTTTTTTTTTT", // 91
  "TTTTTTgdgTTTTTTTTTTTgppggTTTTTTTTTTTTTTTTTTTTTTT", // 92
  "TTTTTTgdgTTTTTTTTTTTgppggTTTTTTTTTTTTTTTTTTTTTTT", // 93
  "TTTTTTgddgTTTTTTTTTTgpppgTTTTTTTTTTTTTTTTTTTTTTT", // 94
  "TTTTTTgddgTTTTTTTTTTggppggTTTTTTTTTTTTTTTTTTTTTT", // 95
  "TTTTTTTgdgTTTTTTTTTTggppggTTTTTTTTTTTTTTTTTTTTTT", // 96
  "TTTTTTTgddggTTTTTTTgggpppgggTTTTTTTTTTTTTTTTTTTT", // 97
  "TTTTTTTggdddgggTTggggggppggggTTTTTTTTTTTTTTTTTTT", // 98
  "TTTTTTTTgggddddggggggggppgggggTTTTTTTTTTTTTTTTTT", // 99
  "TTTTTTTTTTTgggdddggggggppgggggTTTTTTTTTTTTTTTTTT", // 100
  "TTTTTTTTTTTTTTggdgggmmmppmmmmgTTTTTTTTTTTTTTTTTT", // 101
  "TTTTTTTTTTTTTTTTgmmmmmmppmmmmmTTTTTTTTTTTTTTTTTT", // 102
  "TTTTTTTTTTTTTTTTTmmmmmmppmmmmTTTTTTTTTTTTTTTTTTT", // 103
  "TTTTTTTTTTTTTTTTTTggmmmppmmTTTTTTTTTTTTTTTTTTTTT", // 104
  "TTTTTTTTTTTTTTTTTTTTgggppggTTTTTTTTTTTTTTTTTTTTT", // 105
  "TTTTTTTTTTTTTTTTTTTTTggppggTTTTTTTTTTTTTTTTTTTTT", // 106
  "TTTTTTTTTTTTTTTTTTTTTggppggTTTTTTTTTTTTTTTTTTTTT", // 107
  "TTTTTTTTTTTTTTTTTTTTTggppggTTTTTTTTTTTTTTTTTTTTT", // 108
  "TTTTTTTTTTTTTTTTTTTTTggppggTTTTTTTTTTTTTTTTTTTTT", // 109
];
// 1 the bottom meadow, the Hollow and the way round; 2 the Sit and the dead lamp; 3 the top
const height = [
  "333333333333333333333333333333333333333333333333", // 0
  "333333333333333333333333333333333333333333333333", // 1
  "333333333333333333333333333333333333333333333333", // 2
  "333333333333333333333333333333333333333333333333", // 3
  "333333333333333333333333333333333333333333333333", // 4
  "333333333333333333333333333333333333333333333333", // 5
  "333333333333333333333333333333333333333333333333", // 6
  "333333333333333333333333333333333333333333333333", // 7
  "333333333333333333333333333333333333333333333333", // 8
  "333333333333333333333333333333333333333333333333", // 9
  "333333333333333333333333333333333333333333333333", // 10
  "333333333333333333333333333333333333333333333333", // 11
  "333333333333333333333333333333333333333333333333", // 12
  "222222222222222222222222222222222222222222222222", // 13
  "222222222222222222222222222222222222222222222222", // 14
  "222222222222222222222222222222222222222222222222", // 15
  "222222222222222222222222222222222222222222222222", // 16
  "222222222222222222222222222222222222222222222222", // 17
  "222222222222222222222222222222222222222222222222", // 18
  "222222222222222222222222222222222222222222222222", // 19
  "222222222222222222222222222222222222222222222222", // 20
  "222222222222222222222222222222222222222222222222", // 21
  "222222222222222222222222222222222222222222222222", // 22
  "222222222222222222222222222222222222222222222222", // 23
  "222222222222222222222222222222222222222222222222", // 24
  "222222222222222222222222222222222222222222222222", // 25
  "222222222222222222222222222222222222222222222222", // 26
  "222222222222222222222222222222222222222222222222", // 27
  "222222222222222222222222222221111111111111111111", // 28
  "222222222222222222222222222221111111111111111111", // 29
  "222222222222222222222222222221111111111111111111", // 30
  "222222222222222222222222222221111111111111111111", // 31
  "222222222222222222222222222221111111111111111111", // 32
  "222222222222222222222222222221111111111111111111", // 33
  "222222222222222222222222222221111111111111111111", // 34
  "222222222222222222222222222221111111111111111111", // 35
  "222222222222222222222222222221111111111111111111", // 36
  "222222222222222222222222222221111111111111111111", // 37
  "222222222222222222222222222221111111111111111111", // 38
  "222222222222222222222222222221111111111111111111", // 39
  "222222222222222222222222222221111111111111111111", // 40
  "222222222222222222222222222221111111111111111111", // 41
  "222222222222222222222222222221111111111111111111", // 42
  "222222222222222222222222222221111111111111111111", // 43
  "222222222222222222222222222221111111111111111111", // 44
  "222222222222222222222222222221111111111111111111", // 45
  "222222222222222222222222222221111111111111111111", // 46
  "222222222222222222222222222221111111111111111111", // 47
  "222222222222222222222222222221111111111111111111", // 48
  "222222222222222222222222222221111111111111111111", // 49
  "222222222222222222222222222221111111111111111111", // 50
  "222222222222222222222222222221111111111111111111", // 51
  "222222222222222222222222222222222222211111111111", // 52
  "222222222222222222222222222222222222211111111111", // 53
  "222222222222222222222222222222222222211111111111", // 54
  "222222222222222222222222222222222222211111111111", // 55
  "222222222222222222222222222222222222211111111111", // 56
  "222222222222222222222222222222222222211111111111", // 57
  "222222222222222222222222222222222222211111111111", // 58
  "222222222222222222222222222222222222211111111111", // 59
  "222222222222222222222222222222222222211111111111", // 60
  "222222222222222222222222222222222222211111111111", // 61
  "222222222222222222222222222222222222211111111111", // 62
  "222222222222222222222222222222222222211111111111", // 63
  "111111111111111111111111111111111111111111111111", // 64
  "111111111111111111111111111111111111111111111111", // 65
  "111111111111111111111111111111111111111111111111", // 66
  "111111111111111111111111111111111111111111111111", // 67
  "111111111111111111111111111111111111111111111111", // 68
  "111111111111111111111111111111111111111111111111", // 69
  "111111111111111111111111111111111111111111111111", // 70
  "111111111111111111111111111111111111111111111111", // 71
  "111111111111111111111111111111111111111111111111", // 72
  "111111111111111111111111111111111111111111111111", // 73
  "111111111111111111111111111111111111111111111111", // 74
  "111111111111111111111111111111111111111111111111", // 75
  "111111111111111111111111111111111111111111111111", // 76
  "111111111111111111111111111111111111111111111111", // 77
  "111111111111111111111111111111111111111111111111", // 78
  "111111111111111111111111111111111111111111111111", // 79
  "111111111111111111111111111111111111111111111111", // 80
  "111111111111111111111111111111111111111111111111", // 81
  "111111111111111111111111111111111111111111111111", // 82
  "111111111111111111111111111111111111111111111111", // 83
  "111111111111111111111111111111111111111111111111", // 84
  "111111111111111111111111111111111111111111111111", // 85
  "111111111111111111111111111111111111111111111111", // 86
  "111111111111111111111111111111111111111111111111", // 87
  "111111111111111111111111111111111111111111111111", // 88
  "111111111111111111111111111111111111111111111111", // 89
  "111111111111111111111111111111111111111111111111", // 90
  "111111111111111111111111111111111111111111111111", // 91
  "111111111111111111111111111111111111111111111111", // 92
  "111111111111111111111111111111111111111111111111", // 93
  "111111111111111111111111111111111111111111111111", // 94
  "111111111111111111111111111111111111111111111111", // 95
  "111111111111111111111111111111111111111111111111", // 96
  "111111111111111111111111111111111111111111111111", // 97
  "111111111111111111111111111111111111111111111111", // 98
  "111111111111111111111111111111111111111111111111", // 99
  "111111111111111111111111111111111111111111111111", // 100
  "111111111111111111111111111111111111111111111111", // 101
  "111111111111111111111111111111111111111111111111", // 102
  "111111111111111111111111111111111111111111111111", // 103
  "111111111111111111111111111111111111111111111111", // 104
  "111111111111111111111111111111111111111111111111", // 105
  "111111111111111111111111111111111111111111111111", // 106
  "111111111111111111111111111111111111111111111111", // 107
  "111111111111111111111111111111111111111111111111", // 108
  "111111111111111111111111111111111111111111111111", // 109
];

export default {
  id: "dawdle", name: "The Dawdle", w: 48, h: 110, levels: [2, 7], music: "road", ground, height,
  legend: { T: "woods", g: "grass", m: "meadow", p: "path", d: "dirt", o: "moss", w: "water", s: "sand" },

  props: [
    // foot of the road
    { kind: "sign", x: 21.5, z: 105.5, text: "sign-dawdle" }, ...many("fence", [21.5, 107.5, 90], [21.5, 106.5, 90], [26.5, 107.5, 90], [26.5, 106.5, 90]), ...many("tree-birch", [18.5, 103.5], [28.5, 99.5]), ...many("bush", [27.5, 104.5], [19.5, 98.5]), ...many("flowers", [20.5, 102.5], [27.5, 101.5]), { kind: "log", x: 28, z: 102.5 },
    // Hodge's gatepost, just past the first thicket
    { kind: "gatepost", x: 19.5, z: 85.5 }, { kind: "gatepost", x: 25.5, z: 85.5 },
    // the bottom meadow
    ...many("tree-oak", [28.5, 72.5], [14.5, 70.5]), { kind: "boulder", x: 15, z: 81 }, ...many("rock", [31.5, 74.5], [18.5, 71.5]), ...many("flowers", [23.5, 75.5], [17.5, 77.5], [29.5, 80.5], [25.5, 72.5]), { kind: "log", x: 25, z: 77.5 },
    ...many("reeds", [38.5, 81.5], [38.5, 74.5], [37.5, 73.5]), { kind: "stepping-stone", x: 38.5, z: 77.5, id: "stones" }, ...many("stepping-stone", [39.5, 77.5], [40.5, 77.5], [41.5, 77.5]), { kind: "sign", x: 27.5, z: 69.5, text: "sign-stairs" },
    { kind: "stair", x: 25, z: 64.5, w: 4, d: 1, up: "n" }, { kind: "stair", x: 7.5, z: 64.5, w: 3, d: 1, up: "n" },
    // the Sit: halfway, and higher than you'd think
    { kind: "firepit", x: 18, z: 55.5, id: "sit-fire" }, ...many("bench", [16, 57.5], [20.5, 54.5, 90], [28, 58.5]), { kind: "well", x: 12, z: 56 }, { kind: "tree-oak", x: 10.5, z: 54.5 }, { kind: "sign", x: 21.5, z: 52.5, text: "sign-fork" }, ...many("flowers", [14.5, 60.5], [29.5, 55.5], [30.5, 57.5]), { kind: "log", x: 23, z: 61.5 },
    // west: the plain road, and the dead lamp
    { kind: "lamp-dead", x: 8.5, z: 41.5, id: "road-lamp" }, ...many("rock", [7.5, 40.5], [9.5, 43.5]), ...many("flowers", [10.5, 39.5], [8.5, 38.5]), ...many("mushrooms", [3.5, 33.5], [5.5, 31.5]), { kind: "stump", x: 5.5, z: 34.5 }, { kind: "log", x: 14, z: 48.5, turn: 90 },
    // east: the Hollow
    { kind: "stair", x: 29.5, z: 49.5, w: 1, d: 3, up: "w" }, { kind: "sign", x: 28.5, z: 51.5, text: "sign-hollow" }, ...many("mushrooms", [32.5, 45.5], [39.5, 44.5], [31.5, 38.5], [36.5, 33.5]), ...many("stump", [34.5, 47.5], [38.5, 37.5]), { kind: "boulder", x: 32, z: 36 }, ...many("tree-pine", [30.5, 42.5], [37.5, 48.5], [39.5, 41.5]), { kind: "log", x: 38, z: 35.5 },
    { kind: "waterfall", x: 42.5, z: 28.5, w: 3, d: 1, y: 1 }, ...many("reeds", [40.5, 32.5], [38.5, 33.5]), { kind: "stair", x: 34, z: 28.5, w: 2, d: 1, up: "n" },
    // the bridge over the Natter
    { kind: "bridge-stone", x: 24, z: 17.5, w: 4, d: 5, y: 2 }, ...many("bush", [18.5, 21.5], [31.5, 21.5]), { kind: "bench", x: 30, z: 20.5 }, ...many("tree-birch", [19.5, 20.5], [32.5, 23.5]), { kind: "stair", x: 24, z: 13.5, w: 4, d: 1, up: "n" },
    // the top: a bench with a view, and a road that has been grown over
    { kind: "bench", x: 39, z: 7.5 }, ...many("tree-oak", [18.5, 5.5], [30.5, 10.5]), ...many("flowers", [35.5, 7.5], [28.5, 6.5], [20.5, 11.5]), { kind: "stump", x: 16.5, z: 10.5 }, { kind: "sign", x: 27.5, z: 5.5, text: "sign-wood" },
    ...many("string-post", [19.5, 4.5], [29.5, 5.5]), { kind: "lamp-dead", x: 21.5, z: .5, id: "far-lamp" },
    ...woods(ground, "T", 21, ["tree-oak", "tree-birch", "tree-pine", "tree-oak", "bush"]),
  ],

  gates: [
    { id: "way-round", kind: "gate-wood", x: 16.5, z: 100, w: 1, d: 4, opens: "seen:sit", text: "gate-round" }, // opens once you have sat at the Sit: from then on it is a quiet way past the first thicket and the meadow, no longer than the road
    { id: "brambles", kind: "bramble-wall", x: 24, z: 3, w: 8, d: 2, opens: "later", text: "gate-brambles" },
  ],

  exits: [
    { x: 22, z: 109, w: 4, h: 1, to: "bidewell", at: [28, 1.5], face: "s" },
    { x: 22, z: 0, w: 4, h: 1, to: "softly-wood", closed: true }, // the next area
  ],

  thickets: [
    { id: "first", kind: "lanterngrass", zone: "lane", must: true, cells: patch(19, 88, ["######", "######", "######", ".#####", ".#####"]) },
    { id: "meadow-west", kind: "lanterngrass", zone: "meadow", cells: patch(12, 73, [".####...", "######..", "#######.", "#######.", ".#####..", "..###..."]) },
    { id: "shore", kind: "reeds", zone: "shore", cells: patch(28, 76, [".####", "#####", "#####", "####."]) },
    { id: "lamp", kind: "lanterngrass", zone: "lamp", cells: patch(6, 44, [".#####", "######", "..####"]).filter(([x, z]) => "gm".includes(ground[z][x])) },
    { id: "hollow", kind: "glowfern", zone: "hollow", cells: patch(31, 39, ["######", "#######", "#######", "#######", ".#####."]) },
    { id: "falls", kind: "glowfern", zone: "hollow", cells: patch(35, 32, ["##", "##", "##"]) },
    { id: "bridge", kind: "lanterngrass", zone: "top", cells: patch(27, 24, ["##", "##"]).concat(patch(17, 23, ["##", "##"])).filter(([x, z]) => "gm".includes(ground[z][x])) },
    { id: "top", kind: "lanterngrass", zone: "top", cells: patch(12, 5, ["#####", "######", "######", "######", ".####"]).filter(([x, z]) => "gm".includes(ground[z][x])) },
  ],

  // where on the road you are: how strong its kith are, and which of the spawns below may come
  zones: [
    { id: "lane", x: 14, z: 86, w: 16, h: 24, levels: [2, 3], roam: 0 },
    { id: "meadow", x: 11, z: 66, w: 22, h: 20, levels: [2, 4], roam: 4 },
    { id: "shore", x: 26, z: 70, w: 16, h: 16, levels: [3, 4], roam: 2 },
    { id: "way-round", x: 3, z: 60, w: 8, h: 40, levels: [4, 5], roam: 2 },
    { id: "sit", x: 7, z: 50, w: 24, h: 13, levels: [3, 4], roam: 0 },
    { id: "lamp", x: 0, z: 26, w: 22, h: 24, levels: [4, 5], roam: 3 },
    { id: "hollow", x: 29, z: 28, w: 19, h: 24, levels: [5, 7], roam: 4 },
    { id: "top", x: 0, z: 0, w: 48, h: 28, levels: [5, 7], roam: 3 },
  ],

  // Weights are shares within a zone at that hour. time: "day" or "night"; without it, both. The levels are the zone's unless given.
  // What it teaches: a first friend nobody is weak or strong to (Puffinch, unless you lead with Burrling, and then it teaches you that), water beats fire and stone at the shore,
  // fire beats metal and plant by the lamp, wind beats venom in the Hollow.
  spawns: [
    { zone: "lane", species: 10, weight: 50 }, { zone: "lane", species: 25, weight: 30 }, { zone: "lane", species: 12, weight: 20 },
    { zone: "meadow", species: 10, weight: 35, time: "day" }, { zone: "meadow", species: 27, weight: 30, time: "day" }, { zone: "meadow", species: 12, weight: 25 }, { zone: "meadow", species: 16, weight: 40, time: "night" }, { zone: "meadow", species: 27, weight: 20, time: "night" }, { zone: "meadow", species: 14, weight: 15, time: "night" }, { zone: "meadow", species: 25, weight: 10, time: "day" },
    { zone: "shore", species: 25, weight: 60 }, { zone: "shore", species: 12, weight: 25 }, { zone: "shore", species: 29, weight: 15 },
    { zone: "way-round", species: 31, weight: 55 }, { zone: "way-round", species: 12, weight: 30 }, { zone: "way-round", species: 14, weight: 15 },
    { zone: "lamp", species: 31, weight: 35 }, { zone: "lamp", species: 27, weight: 30, time: "day" }, { zone: "lamp", species: 10, weight: 20, time: "day" }, { zone: "lamp", species: 29, weight: 11, time: "day" }, { zone: "lamp", species: 18, weight: 4, time: "day", rare: true }, { zone: "lamp", species: 16, weight: 45, time: "night" }, { zone: "lamp", species: 14, weight: 20, time: "night" },
    { zone: "hollow", species: 33, weight: 45 }, { zone: "hollow", species: 14, weight: 25 }, { zone: "hollow", species: 29, weight: 22, time: "day" }, { zone: "hollow", species: 18, weight: 8, time: "day", rare: true }, { zone: "hollow", species: 16, weight: 22, time: "night" }, { zone: "hollow", species: 35, weight: 8, time: "night", rare: true },
    { zone: "top", species: 10, weight: 30, time: "day" }, { zone: "top", species: 29, weight: 30 }, { zone: "top", species: 31, weight: 20 }, { zone: "top", species: 27, weight: 15, time: "day" }, { zone: "top", species: 18, weight: 5, time: "day", rare: true }, { zone: "top", species: 16, weight: 35, time: "night" }, { zone: "top", species: 35, weight: 5, time: "night", rare: true }, { zone: "top", species: 33, weight: 10, time: "night" },
  ],

  people: [
    { id: "tallow", name: "Tallow", sheet: "folk/tallow", x: 25.5, z: 97.5, face: "w", when: "stowaways", until: "first-light" },
    { id: "hodge", name: "Hodge Tolliver", sheet: "folk/hodge", x: 20.5, z: 84.5, face: "w", when: "stowaways", until: "good-morning-post" },
    { id: "tallow", name: "Tallow", sheet: "folk/tallow", x: 19.5, z: 56.5, face: "s", when: "first-light", until: "two-short.lamp" },
    { id: "tallow", name: "Tallow", sheet: "folk/tallow", x: 10.5, z: 41.5, face: "w", when: "two-short.lamp", until: "two-short" },
    { id: "tallow", name: "Tallow", sheet: "folk/tallow", x: 26.5, z: 6.5, face: "n", when: "two-short" },
    { id: "pip", name: "Pip Ottery", sheet: "folk/pip", x: 22.5, z: 74.5, face: "e", keeper: { team: [[25, 3], [10, 3]], sees: 0, prize: 60, flag: "beat:pip" }, walk: [[22.5, 74.5], [25.5, 74.5]] },
    { id: "wenna", name: "Wenna Marl", sheet: "folk/wenna", x: 34.5, z: 35.5, face: "s", keeper: { team: [[31, 5], [33, 6]], sees: 0, prize: 120, flag: "beat:wenna" } },
    { id: "etta", name: "Etta Quick", sheet: "folk/etta", x: 24.5, z: 21.5, face: "s", when: "first-light", until: "one-nil", keeper: { team: [[10, 5], [4, 7]], prize: 150, flag: "beat:etta" } },
    { id: "etta", name: "Etta Quick", sheet: "folk/etta", x: 22.5, z: 6.5, face: "n", when: "one-nil", until: "somebody-home" },
  ],
  stands: [{ id: "pin-cobblet", species: 12, level: 3, x: 25.5, z: 78.5, face: "s", when: "good-morning-post.watch", until: "good-morning-post.pin" }],

  finds: [
    { id: "d-log", x: 29.5, z: 100.5, item: "paper", count: 2 },
    { id: "d-boulder", x: 13.5, z: 81.5, item: "salve", count: 1, hidden: true },
    { id: "d-shore", x: 36.5, z: 82.5, item: "glimmer", count: 50 },
    { id: "d-far-bank", x: 44.5, z: 77.5, item: "cradle", count: 1 },
    { id: "d-meadow", x: 16.5, z: 69.5, item: "paper", count: 2, hidden: true },
    { id: "d-round", x: 6.5, z: 80.5, item: "patient", count: 1 },
    { id: "d-view", x: 30.5, z: 56.5, item: "salve", count: 1 },
    { id: "d-grotto", x: 3.5, z: 32.5, item: "dawn", count: 1 },
    { id: "d-hollow", x: 30.5, z: 37.5, item: "tonic", count: 1, hidden: true },
    { id: "d-falls", x: 38.5, z: 31.5, item: "moonlit", count: 2 },
    { id: "d-top", x: 11.5, z: 7.5, item: "glimmer", count: 80, hidden: true },
    { id: "d-bench", x: 40.5, z: 9.5, item: "glass", count: 1 },
  ],
  rests: [{ id: "sit", x: 18, z: 55.5, r: 2.5, name: "the Sit" }], // sit down here and everybody is as good as new
  lamps: [{ x: 18, z: 55.5, y: .6, radius: 5, flicker: true }],
  marks: { foot: [24, 101], pin: [25.5, 79.5], thicket: [21.5, 90], gatepost: [20.5, 86], sit: [18.5, 57], lamp: [9.5, 41.5], bridge: [24, 21], brambles: [24, 5], view: [39, 8.5] },
};
