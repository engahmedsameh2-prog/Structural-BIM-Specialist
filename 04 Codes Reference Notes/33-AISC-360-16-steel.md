# ANSI/AISC 360-16 — Specification for Structural Steel Buildings (with Commentary)

**Source files:** two uploads of the same standard, July 7 2016 edition (June 2019 reprint):
- `a360-16-spec-and-commentary_june-2019_linked.pdf` (677 pages)
- `a360-16w-rev-june-2019.pdf` (680 pages)

Treat them as one reference. 360-16 supersedes 360-10. **Current edition: AISC 360-22.** Seismic detailing lives in **AISC 341**; connection prequalification in **AISC 358**. KSA **SBC 306** is based on AISC 360.

LRFD and ASD are both permitted (B3.1 / B3.2). Units are dual (ksi / MPa). Metric tables carry an "M" suffix (e.g., J3.3M).

## Chapter map
| Ch | Topic |
|---|---|
| A | General: scope, seismic (→ AISC 341), referenced standards, materials (ASTM; heavy shapes; bolts; anchor rods; welding consumables; headed studs), design drawings and specs (A4) |
| B | Design requirements: loads (ASCE 7), LRFD/ASD, simple vs moment connections (B3.4), diaphragms, anchorage to concrete (→ ACI 318 ch. 17), stability, serviceability, integrity, ponding, fatigue, fire, corrosion; **B4 section classification (Table B4.1a/b)**; gross and net area; fabrication/erection; QC/QA; existing structures |
| C | **Stability** — Direct Analysis Method (C1–C3); alternatives in Appendix 7 |
| D | Tension members |
| E | Compression members (flexural, torsional and local buckling) |
| F | Flexure (F2 doubly symmetric compact I-shapes … F13) |
| G | Shear |
| H | Combined forces (H1 interaction) |
| I | Composite members (studs, filled/encased columns, composite beams) |
| J | **Connections**: welds (J2), bolts (J3), affected elements (J4), fillers, splices, bearing, column bases, anchor rods, concentrated forces (J10) |
| K | HSS and box connections |
| L | Serviceability |
| M | Fabrication and erection (shop drawings, cambering, painting) |
| N | Quality control and quality assurance (inspection tasks) |
| App. 1–8 | 1 inelastic analysis · 2 ponding · 3 fatigue · 4 fire · 5 existing structures · 6 member stability bracing · 7 alternative stability methods (ELM, first-order) · 8 approximate second-order analysis (B1–B2) |

## Values a detailer or modeller uses daily (verified in text)
- **Direct Analysis notional load (C2.2b):** Ni = **0.002 α Yi** (α = 1.0 LRFD, 1.6 ASD), applied at each level.
  - Stiffness reduction (C2.3): 0.8 overall; τb on flexural stiffness.
- **Local buckling λr (Table B4.1a), axial compression:**
  - Rolled I flanges: 0.56√(E/Fy)
  - Built-up I flanges: 0.64√(kcE/Fy)
  - Single angles: 0.45√(E/Fy)
  - Stems of tees: 0.75√(E/Fy)
  - Webs of doubly symmetric I-shapes: 1.49√(E/Fy)
  - Rectangular HSS walls: 1.40√(E/Fy)
  - Round HSS: D/t ≤ 0.11 E/Fy
- **Minimum fillet weld size (Table J2.4), by thinner part joined:**
  - ≤ 6 mm thick: 3 mm weld
  - 6–13 mm: 5 mm
  - 13–19 mm: 6 mm
  - > 19 mm: 8 mm
  - Single-pass welds. Maximum size per J2.2b. Weld strength per Table J2.5 (CJP tension controlled by base metal, with matching filler).
- **Bolt holes (Table J3.3M), standard / oversize:**
  - M16: 18 / 20
  - M20: 22 / 24
  - M22: 24 / 28
  - M24: 27 / 30
  - M27: 30 / 35
  - M30: 33 / 38
  - ≥ M36: d + 3 / d + 8
  - Short slot: e.g. M20 = 22 × 26; ≥ M36 = (d + 3) × (d + 10). Long slot: (d + 3) × 2.5d.
- **Minimum spacing (J3.3):** ≥ **2⅔ d** between hole centres (3d preferred); clear distance ≥ d.
- **Minimum edge distance from a standard hole (Table J3.4M):**
  - M16: 22
  - M20: 26
  - M22: 28
  - M24: 30
  - M27: 34
  - M30: 38
  - M36: 46
  - > M36: 1.25d
  - Less is allowed if J3.10 and J4 are satisfied, but never < d without EOR approval.
- **Other bolt topics in J3:** maximum spacing and edge distance (J3.5); bolt tension/shear (J3.6); combined (J3.7); slip-critical (J3.8); bearing and tearout (J3.10).

## Use in our work
- **Tekla / Revit steel connections:** check hole sizes, edge distances, minimum welds and spacing against J2–J3 tables, then raise RFIs where the shop drawings differ.
- **ETABS/SAP steel design to "AISC 360-16":** the stability method (DAM notional loads and stiffness reduction) must match Chapter C.
- **Shop drawing and QC flow** follows Chapters M and N, which link to the ISO 19650 review/approval states.
