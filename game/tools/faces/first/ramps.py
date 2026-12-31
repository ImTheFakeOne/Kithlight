"""Ramps, dark to light. Shadows lean cool, lights lean warm. Tone 0 is the outline."""
BASE = dict(
  steel=['#0d0f1a', '#252a3c', '#485167', '#7d899b', '#bfcad0', '#f8fcf3'],
  iron=['#0b0a12', '#1f1c28', '#38343f', '#5d5659', '#93897f', '#d8cfb8'],
  hide=['#1b0e13', '#3a1e1d', '#643624', '#96582f', '#c88a4c'],
  brass=['#2c170f', '#6d4118', '#b17b26', '#e8bb4c', '#fff1ac'],
  copper=['#2a1015', '#66291f', '#a94d2b', '#dc8147', '#ffd09a'],
  red=['#210d18', '#481724', '#75272b', '#a3433a', '#c96a4e'],
  linen=['#2b2430', '#5b4f55', '#92836f', '#c4b48d', '#ebdfb6'],
  fire=['#5e1f16', '#b4471c', '#ee8b2b', '#ffc955', '#fff2b8', '#fffdf0'],
  eye=['#120b14', '#3c4a58', '#a89c94', '#d9cdbb', '#4a2c1c'])
def ramps(**own): return {**BASE, **own}
def keys(**more):
    """Letters for the hand-typed pixels: digits are skin, a b c d e hair, k black of the eye, i iris, w and W the white in shade and light."""
    k = {str(i): ('skin', i) for i in range(6)}; k.update({'abcde'[i]: ('hair', i) for i in range(5)}); k.update(k=('eye', 0), i=('eye', 1), w=('eye', 2), W=('eye', 3), n=('eye', 4)); k.update(more); return k
