# Comparison between codes — ECP (2007) vs ACI 318 vs BS 8110

**Source file:** `Comparison_ECP_ACI_BS.pdf` (70 slides). Prepared by a company structural department team; checked by Eng. Wael Mohamed Abdul Maqsoud.
**Nature:** secondary, slide-level summary. It is **not a code**. The ACI edition is not stated (the formulas look like ACI 318-08/11 era, psi units). The BSI column is BS 8110 (withdrawn in the UK in 2010 and replaced by Eurocode 2). Several cells are empty, garbled or questionable (flagged ⚠ below). **Always confirm against the code itself before use.**

The slides' own intro: differences come from safety factors, material quality control, etc. A design that is safe under one code is not "unsafe" under another; study the differences to design smartly.

## Columns
| Item | ECP 203-2007 | ACI | BS 8110 |
|---|---|---|---|
| Axial capacity | Pu = 0.35 fcu Ac + 0.67 Asc fy (includes a 10% reduction for accidental moment; γc = 1.5, γs = 1.15) | φPn from load → design | — |
| Column vs wall limit | t ≤ 5b | t ≤ 4b | t ≤ 4b |
| Shape in slenderness | considered | considered | not considered |
| As,min | 0.6% Ag (as shown on the slide) ⚠ (ECP gives a min tied to the required area; check the code) | 1% Ag | 0.4% Ag |
| As,max | 4% interior / 5% edge / 6% corner | 8% Ag | 6% Ag |
| Max bar spacing | 250 mm | 6 in. (150 mm) clear ⚠ | ~155 mm |
| Min bar spacing | — | — | — |
| Bracing classification | braced / unbraced | sway / non-sway | braced / unbraced |
| Slenderness limits | λ (He/t) max: rectangular braced 30, unbraced 23; circular 25, 18 | kLu/r ≤ 22 (sway); ≤ 34 − 12(M1/M2) ≤ 40 (non-sway) | Le/h with β tables; L0 ≤ 60b; unbraced L0 ≤ 100b²/h |
| Neglect slenderness | braced λ < 15, unbraced λ < 10 | below the limits above | — |
| Effective length (ECP) | Braced: He = H0[0.7 + 0.05(α1 + α2)] ≤ H0, and He = H0[0.85 + 0.05 αmin] ≤ H0 (take the smaller). Unbraced: He = H0[1 + 0.15(α1 + α2)] ≥ H0, and He = H0[2 + 0.3 αmin] ≥ H0. α = Σ(EcIc/H0) / Σ(EcIb/Lb) | r = 0.3h (rectangular), 0.25D (circular) | Le = β L0 |
| Cover (ACI, not exposed) | — | 40 mm (primary bars, ties, stirrups, spirals) | — |

Slide conclusion (example): the column was unsafe by ECP (bigger safety factors) but safe by ACI and BS; As(BS) < As(ACI).

## Beams — shear
| Item | ECP | ACI | BS 8110 |
|---|---|---|---|
| Critical section | d/2 from the support face | d from the face (beams) ⚠ (the slide prints d/2) | d/2 per the slide (BS uses the face, with enhancement within 2d) ⚠ |
| Max shear | qmax = 0.7√(fcu/γc) ≤ 4 N/mm² | Vs ≤ 8√f'c bw d (psi) | vmax = 0.8√fcu ≤ 5 N/mm² |
| Concrete | qcu = 0.24√(fcu/γc) | φVc = φ·2√f'c bw d (psi) | vc = 0.79 (100As/bd)^⅓ (400/d)^¼ / γm |
| Steel | (qu − qcu/2) = Ast fy / (γs b s); qu < qcu → min stirrups (5Ø8/m); qu > qmax → enlarge section | Vu < φVc/2 → none; Vu < φVc → minimum; else design | Asv/sv = 0.4bv / 0.95fyv when V ≤ Vc + 0.4bvd; else (V − Vc)/(0.95 fyv d) |
| Max stirrup spacing | min(d/2, 200 mm) | d/2 | 0.75d (flanged members: 4 × web); 0.5d when V > 1.8Vc |
| Min stirrup spacing | 100 mm | practical 3–4 in. | — |
| Bent-up bar angle | 45° | ≥ 30° | ≥ 45° |
| Max stirrup fy | 400 MPa | 60 ksi ≈ 420 MPa | 460 MPa |
| Slabs and footings | no shear reinforcement (concrete only) | shear reinforcement allowed | allowed |

## Beams — flexure
- **ECP:**
  - Section check: d = C1 √(Mu × 10⁵ / (b fcu)), with C1 between **2.65 (min, else unsafe) and 4.85 (max)**.
  - Steel: As = Mu / (fy d J), J from tables.
- **ACI:**
  - Rn = Mu / (φ b d²), φ = 0.9; Rn = ρ fy (1 − 0.5 ρ fy / (0.85 f'c)).
  - ρmin = 3√f'c / fy (≥ 200/fy, psi).
  - ρmax shown as 0.319 β1 f'c / fy ⚠ (that is the old 0.75ρb-era value; ACI 318-19 uses εt ≥ 0.004 / tension-controlled 0.005).
  - **β1:** 0.85 for f'c ≤ 4000 psi; then −0.05 per 1000 psi; min **0.65** (the slide prints "≤ 8000" ⚠, it should read ≥ 8000).
- **BS:**
  - K = M / (b d² fcu) ≤ K′ = 0.156, else add compression steel.
  - As = M / (0.87 fy z), z ≈ 0.95d max.

| Item | ECP | ACI | BS |
|---|---|---|---|
| εcu | 0.003 | 0.003 | 0.0035 |
| Stress block depth | 0.8c | β1·c (0.85c for normal strength) | 0.9c |
| L-beam flange | min(kL/10 + b, 6ts + b) | b + min(L/12, 6ts) | b + L/10 |
| T-beam flange | min(kL/5 + b, 16ts + b) | min(L/4, 16ts + b) | b + L/5 |
| As,min | 1.1 b d / fy, or 1.3 As,req (whichever is smaller) | 3√f'c bw d / fy ≥ 200 bw d / fy (psi) | 0.13–0.15% b h (HTS, table) |
| Empirical moment coefficients allowed if | spans differ ≤ 20%; LL ≤ 1.5 DL ⚠ (slide prints ">") | LL ≤ 3DL | LL ≤ DL |
| Min clear bar spacing | max(agg + 5 mm, Ømax, 25 mm) | max(1 in., db, 4/3 agg) | agg + 5 mm, Ømax |
| Neglect axial force if | N ≤ 0.04 fcu b t | e = M/N small (≤ 1 in. or 0.05h) | N ≤ 0.1 fcu b t |
| One-way slab interior +M | wL²/12 | wL²/16 | 0.063FL (slide: 0.09FL) |
| Design concrete strength | 0.67 fcu / γc | 0.85 f'c | 0.67 fcu / γm |
| Ec | 4400√fcu (MPa) | 57000√f'c (psi) = 4700√f'c (MPa) | 5.5√(fcu/γm) kN/mm²; ≈ 4200–4490√fcu |
| Steel grades | deformed fy ≤ 400 MPa; mild 240/280 | fy ≤ 80 ksi (550 MPa) | mild 250, HY 460 (cold-drawn mesh ≤ 300) |

## Slabs
- **Types:**
  - ECP and BS: solid, flat, hollow-block.
  - ACI: one-way; two-way (beam-supported, flat plate, flat slab, waffle).
- **One-way minimum thickness:**
  | Support condition | ECP | ACI (fy 420, normal weight) |
  |---|---|---|
  | Simply supported | L/30 | L/20 |
  | One end continuous | L/35 | L/24 |
  | Both ends continuous | L/40 | L/28 |
  | Cantilever | L/10 | L/10 |
- **Two-way minimum thickness:**
  - ECP (short span, centre to centre): L/35 / L/40 / L/45.
  - ACI flat plates (long clear span): ln/36 (fy 280), ln/33 (fy 420), ln/28 (fy 520).
- **Drop panel:**
  - ECP: t ≥ 1.25 ts; size between lshort/3 and lmin/2.
  - ACI: t ≥ 1.25 ts ⚠ (ACI 318: projection ≥ h/4); extends ≥ l/6 each side (the slide shows l/3 total).
  - BS: ≥ l/3.
- **Marginal (edge) beam depth:** ECP ≥ 3ts; ACI ≥ 2.5ts (per slide); BS ≥ 1.5ts.
- **ACI effective flange for slab-beam:** b + hw ≤ b + 4ts (edge); b + 2hw ≤ b + 8ts (interior).
- **Openings in flat slabs:**
  - ECP (from the slide): column strip ∩ column strip ≤ l1/16; column strip ∩ middle strip ≤ l1/8.
  - BS 8110:
    - in the column-strip area, ≤ 0.4l
    - where two column strips overlap, ≤ 1/10 of the column-strip width
    - where a column strip meets a middle strip, ≤ ¼ of the column-strip width
- **Punching:**
  | Item | ECP | ACI | BS 8110 |
  |---|---|---|---|
  | Demand | qpu = β Qpu / (bo d); β = 1.15 interior, 1.30 edge, 1.50 corner | Vu ≤ φVn | v = β V / (u d); β = 1.15 / 1.25 / 1.40 |
  | Capacity | qcpu = 0.316 × min[(0.5 + a/b), (0.2 + αd/bo), 1.0] × √(fcu/γc) | Vc = min of 3 (psi): (2 + 4/β)λ√f'c bo d; (αs d/bo + 2)λ√f'c bo d; 4λ√f'c bo d. αs = 40 / 30 / 20 (interior / edge / corner) | vc from Table 3.8; vmax = 0.8√fcu |
  | Critical section | d/2 | d/2 two-way; d for one-way (beam) shear | first at 1.5d |
  | If unsafe | thicken, or add a drop panel (concrete only, no shear steel) | raise f'c, thicken or drop panel, or shear reinforcement (bars, wires, steel shapes, headed studs): Av = (Vu − φVc) s / (φ d fyt) | v ≤ 1.6vc, 1.6–2vc, > 2vc → shear links per formula |

## Hollow-block / joist slabs
- **Pans (BS):** 500–750 mm wide. Ribs at ≤ 1.5 m centres and ≤ 4 × rib width apart.
- **Block depths (ECP):** 6, 8, 10, 12, 14, 16, 20 cm. Tapered ribs allowed. BS: rib width set by cover, spacing and fire.
- **Cross ribs:** one at midspan for 6–9 m spans; two at third points for spans over 9 m (slide places this under ECP).
- **Topping:**
  - ACI (permanent fillers): ≥ clear rib spacing / 12 and ≥ 40 mm.
  - BS: ≥ 20 mm or 1/10 clear rib spacing.
  - BS topping mesh: ≥ 0.12% of topping each way, wire spacing ≤ ½ rib c/c.
- **Fire cover (per slide):** 20 mm for 1 h, 25 mm for 2 h (slab).

## Footings
| Item | ECP | ACI | BS |
|---|---|---|---|
| Thickness | assume, then check shear | assume, then check shear (slide shows "33 in." ⚠) | — |
| Minimum cover | 75 mm | 70 mm (≈ 3 in. against earth) | 50 mm submerged or exposed to air; 70 mm wet/dry ⚠ |
| Wide-beam shear | qu = Qu / (b d) ≤ qsu = 0.15√(fcu/γc) | Vu ≤ φ 2λ√f'c bw d | vc from table |
| Punching | as for slabs | as for slabs | as for slabs |

## Cover — ACI (slides)
- Not exposed to weather or ground: 40 mm (primary bars, ties, stirrups, spirals).
- Shells and folded plates: No. 19 and larger 20 mm; No. 16 and smaller 13 mm.

## Practical takeaways for us (KSA / Gulf projects)
- SBC 304 is essentially ACI 318 adopted in SI. Use the **ACI column** of this comparison only as orientation, then confirm in ACI 318-19 / SBC 304.
- Main differences engineers trip on when moving from ECP to ACI:
  - characteristic fcu (cube) vs f'c (cylinder), f'c ≈ 0.8 fcu
  - φ factors vs γ material factors
  - ρmin rules
  - ACI permits shear and punching reinforcement in slabs and footings
  - two-way minimum thickness uses the **long clear** span in ACI vs the short c/c span in ECP
