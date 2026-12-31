"""The colour zones of a Keeper portrait. The ramps are the studio's own, from game/tools/draw/form.py: first the fixed outline,
then the 8 exact colours that the game swaps. Everything else here is fixed too: outlines, white of the eye, dusk and lantern light."""
_ = lambda s: ['#' + c for c in s.split()]
ZONES = dict(
  skin=_('2f1620 5a2c32 7a4039 985945 b3714f cb8b62 dea57a ecbd92 f8dab2'),
  hair=_('190d15 2c181d 432628 5b3830 744b34 8d5f3b a67645 bf8f56 d8ac70'),
  beard=_('190d16 2d191f 44272a 5c3932 754c36 8e603d a77747 c09058 d9ad72'),
  eyes=_('0b0d14 141b28 22303f 33495c 476479 5f8096 7d9cae a0b9c6 c8dae0'),
  main=_('0b1022 131b38 1b294f 253a68 324e80 456796 5f83ab 7f9fbe a5bed2'),
  trim=_('15111b 221d29 322c3a 443d4a 585059 6e6568 867c79 a0968e bcb2a6'),
  leather=_('190e16 2b1a22 42282a 5a3830 744b38 906144 ac7a52 c79666 e0b683'),
  metal=_('10131f 1c2332 2e3848 445061 5f6d7d 7f8e9b a3b1ba c7d2d6 eaf3f0'))
FIXED = dict(none=['#000000'], brass=['#1d0f0d', '#42250f', '#6f4517', '#9c6a20', '#c8932f', '#e9bd52', '#fbe08e', '#fff8d4'], white=['#2a1c26', '#51424a', '#827270', '#b0a096', '#d8c9b6', '#f3e8d2'], lamp=['#7a4a2c', '#b87a42', '#e6ae66', '#f9d79a', '#fff0c8'], rim=['#1f3350', '#33527a', '#5479a3', '#83a8c6', '#b9d5e2'],
  bg=['#0a0c17', '#0d1423', '#151b2b', '#1c2537', '#263246', '#324156', '#405267'], glow=['#4d3529', '#7c4a35', '#b87436', '#e6a84e', '#fbd98a'])
ALL = {**FIXED, **ZONES}
SOFT = [k for k in ZONES if k != 'eyes']   # painted on a scale of 0 to 8, whatever the number of tones
