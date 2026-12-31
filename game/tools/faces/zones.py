"""The colour zones of a Keeper portrait: 8 exact tones each, dark to light, no colour in two zones. Everything else is fixed."""
ZONES = dict(
  skin=['#1d0f1c', '#43202b', '#733836', '#a05740', '#c67c55', '#df9f6e', '#f2c08b', '#fcdfb2'],
  hair=['#0f0a12', '#231720', '#412723', '#62402b', '#855434', '#a87142', '#cb9558', '#ecc07f'],
  beard=['#100a13', '#241721', '#422724', '#63402c', '#865435', '#a97143', '#cc9559', '#edc080'],
  eyes=['#0d0b12', '#17212b', '#263945', '#38535f', '#50707a', '#6f929a', '#98b5b8', '#c8dcd8'],
  main=['#070a18', '#101738', '#1b2b58', '#294478', '#3d6099', '#5a80b2', '#85a5c8', '#b4cade'],
  trim=['#151019', '#2a2230', '#453a46', '#62555c', '#80726f', '#a09188', '#c2b5a3', '#e2d8c2'],
  leather=['#140a10', '#2e181c', '#532b24', '#74432c', '#98603a', '#bb814d', '#dba86b', '#f3d098'],
  metal=['#0a0c16', '#1e2336', '#38415a', '#57637a', '#7c889a', '#a5b0ba', '#d2d7d4', '#fbf8e6'])
FIXED = dict(none=['#000000'], white=['#2a1c26', '#51424a', '#827270', '#b0a096', '#d8c9b6', '#f3e8d2'], rim=['#1f3350', '#33527a', '#5479a3', '#83a8c6', '#b9d5e2'],
  bg=['#0a0c17', '#0f1320', '#151b2b', '#1c2537', '#263246', '#324156', '#405267'], glow=['#4d3529', '#7c4a35', '#b87436', '#e6a84e', '#fbd98a'])
ALL = {**FIXED, **ZONES}
SOFT = [k for k in ZONES if k != 'eyes']   # painted on a scale of 0 to 8, whatever the number of tones
