"""Son secim beyni: butun kararlar + deneyim etkisi (17 agirlik). Simulator ve Unity bunu kullanir."""
import json, pickle
import numpy as np
from rsmodel.engine import load_set
from rsmodel.policy import augment, fit_linear, AUG_FEATS
slot = {L.id: L.lv for L in load_set('../../Assets/_Game/Levels/redesign.json')}
C = pickle.load(open('data/choices.pkl', 'rb'))
dec = [(augment(c['feats'], slot[c['level']], c['attempt']), c['chosen']) for c in C]
w = fit_linear(dec)
json.dump(dict(feats=AUG_FEATS, w=w.tolist(), l2=0.5, n_decisions=len(dec)), open('out/policy_aug_final.json', 'w'), indent=1)
for k, v in zip(AUG_FEATS, w): print(f'{k:22s} {v:+.3f}')
