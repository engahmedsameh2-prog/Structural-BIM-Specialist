# Teaching and practice references (Arabic / English) — summaries

These are **not codes**. They are lecture notes, books and courses. Use them to explain concepts and practical rules of thumb. **Always cite the actual code clause when giving a design value.**

## 1) م/ علي عبد الرحيم — practical structural design notes (Arabic, ECP-based)
**File:** `Ali_Abdelrahim_Design_Notes_AR.pdf` (194 pages; author e-mail eng.ali286@yahoo.com).

Practical Q&A-style notes, mostly to the **Egyptian code**, with some ACI comparisons. The sections below follow its contents.

**Solid slabs**
- Minimum reinforcement **5Ø10/m**.
- Slabs **> 16 cm** thick get a **top shrinkage mesh = 20% of the main steel**.
- Solid slab practical maximum panel area **≈ 36 m²**; beyond that, use another system.
- Min As = 0.15% b·d.
- Secondary steel; bathroom slab detail; thicknesses.
- What to do if deflection fails.
- Two-way slab reinforcement conditions; code notes.

**Flat slabs**
- Minimum thickness: ECP and ACI.
- Drop-panel conditions and dimensions.
- Minimum column size.
- Marginal beams: definition, depth, benefits.
- Openings.
- Bathroom detail at the drop panel.
- Punching: critical perimeter, concrete punching capacity, punching from axial load plus column moment.

**Hollow-block (hordi) slabs**
- Summary of conditions and thicknesses; rib reinforcement.
- Code dimension limits; projected-beam details.
- Empirical width of hidden beams by span.
- Cantilever notes.
- Standard block sizes (to know how many blocks are stacked).

**Beams**
- Side shrinkage bars; hanger bars for stirrups.
- Minimum steel (two formulas); minimum number of stirrup legs; maximum bars per layer.
- Notes written on structural drawings; beam depth; summary.

**Columns**
- Min and max spacing between stirrup legs; min and max spacing between bars.
- Extra ties if bars are more than 15 cm apart; cover.
- Short and long column minimum steel; maximum steel ratio.
- Minimum width in flat slabs; minimum bar count (circular / square); shear wall tie spacing.
- Tie rules and purpose; summary of steel ratios; bar diameters; minimum spacing.

**Foundations**
- Rafts: conditions and important notes.
- Smells (blinding / plain concrete under footings): purpose and thickness, and whether it counts in calculations.
- Isolated footings: conditions; minimum dimensions; minimum steel; allowable shear and punching stresses; reinforcement details.
- Strip footings: top steel and when it is used.
- The C1 factor for soil.
- Footings with horizontal load (wind/seismic); footings with moment; retaining footings.

**Reading a soil report**
- Founding level, safe bearing.
- Worked example of choosing the foundation type: building weight from ETABS, quick hand estimate.
- Gross vs net bearing capacity and when to use the gross.
- A raft with a basement increases bearing capacity.

**Use:** quick practical checks for Egyptian projects and for explaining ECP rules in Arabic. Verify every number against **ECP 203-2020** (OCR copy in this library).

## 2) د. سمير شحادة & م. إبراهيم الأسطل — Principles of Concrete Structure Design (Arabic)
**File:** `Samir_Shehada_RC_Design_Principles_AR.pdf` (42 pages).

A university course text (ACI-based). Covers:
- why steel is used in concrete
- concrete properties (tensile strength ≈ 8–15% of compressive)
- structural design steps (architect concept → structural design → drawings)
- design systems: plain, RC, prestressed, precast
- design vs analysis
- limit states
- what a code is and the types of codes
- loads; then flexure, shear and slab design to ACI

Good for explaining fundamentals in clear Arabic.

## 3) My ACI & ECP Diploma — Civil Academy (Arabic)
**File:** `ACI_ECP_Diploma_Civil_Academy_AR.pdf` (74 pages; about 19 pages are images).

Side-by-side **ECP 203-2018 vs ACI 318M-14** for:
1. beams (flexure stages: cracking → working → ultimate)
2. columns (tied and spiral)
3. shear
4. punching shear
5. foundations (isolated, combined, strip, raft, piles)

Useful as an ECP↔ACI bridge in Arabic.

## 4) Column design — ECP 203 vs ACI 318 vs BS 8110
**File:** `COLUMNDESIGNECP203VSACIVSBS8110.pdf` (37 pages).

By Structural Engineer **Hanna Fawzy**. One section is worked through all three codes, with ETABS checks: 250 × 500 mm, fcu 25 (f'c 20), fy 400, 6Ø16 (As = 1206 mm²).

**Short column, maximum axial load:**
| Code | Formula | Hand result | ETABS |
|---|---|---|---|
| ECP 203 | Pu = 0.35 fcu (Ac − As) + 0.67 fy As | **1404.6 kN** | — |
| ACI | φPn,max = 0.8 × 0.65 [0.85 f'c (Ag − As) + fy As] | **1345.2 kN** | 1292.6 kN |
| BS 8110 | 0.40 fcu Ac + 0.75 fy As | **1599.7 kN** | 1594.6 kN |

The author's conclusion: ACI is the most conservative and BS 8110 the least. A section that is safe by ACI is safe by ECP; this is not true for BS.

**Interaction diagram, ECP 203 (computed point by point):**
- **Point 1, pure axial:** 0.67 fcu/1.75 and fy/1.34 → 1544.8 kN.
- **Point 2:** the code maximum, 1406 kN.
- **Balanced point:** cb = 600/(fy/1.15 + 600) × d = 291.8 mm; ab = 0.8cb; Pb ≈ 647 kN; Mb ≈ 174.5 kN·m.
- **Pure bending:** a = 75 mm → Mu ≈ 86.6 kN·m.
- **Intermediate points:** use γc and γs varying with e/t: γc = 1.5(7/6 − e/3t), γs = 1.15(7/6 − e/3t).

ACI and BS diagrams come from ETABS. The author finds the ACI curve closer to ECP than BS 8110.

**Slender columns:**
- **ECP:**
  - Braced vs unbraced: buildings without shear walls are unbraced.
  - Braced: δ = λ² b / 2000 with λ = kHo/b (k = 1.0 is conservative).
  - Unbraced: δav = Σδ/n (approximate), or P-Δ analysis in ETABS (exact, per ECP 201-2012 second-order provisions).
  - Madd = P·δ.
- **ACI 318-19 §6.6.4.3:** a storey is non-sway if second-order end moments increase by ≤ 5%, or the stability index Q ≤ 0.05.
  - Worked check: Δ = 17.45 mm, P = 200 kN → PΔ/M1 = 0.63% < 5% → non-sway.
  - Example 2-2 uses PCA-style data (f'c 6000/4000 psi, 22 in. columns).

Pairs with the codes comparison deck (note 21).

## 5) Comparison between codes ECP / ACI / BS (duplicate uploads)
Two identical files (`COMPARISON_BETWEEN_CODES.pdf`, md5 9f6cfc6d). Summary and corrections are in **note 21**.

## 6) Design of Reinforced Concrete Structures — Dr. Mashhour A. Ghoneim, Vol. 1–3 (English, ECP-based)
**Files:** Vol 1 (219 pages), Vol 2 (327 pages), Vol 3 (425 pages). **Scanned, no text layer.**

The classic Cairo University textbook series to the Egyptian code. The usual contents per volume:
- **Vol 1:** materials, flexure, shear, bond and development, serviceability.
- **Vol 2:** slabs (solid, ribbed, flat), stairs, columns, frames.
- **Vol 3:** footings, retaining walls, water tanks, etc.

**OCR is done.** Detailed notes: **note 25 (Vol 1), note 26 (Vol 2), note 27 (Vol 3)**.

## 7) Detailing of Reinforcement in Concrete Structures — Eng. Mohamed Fouad El-Taib & Eng. Rehab M. Nassef Hamada (Ain Shams), Vol. 1–2
**Files:** Vol 1 (244 pages), Vol 2 (328 pages). Mostly drawings with little text.

A detailing atlas of RC element reinforcement drawings. **Highly relevant to shop drawings**: use it as a visual reference next to ACI 315.

## 8) د. ناصر أحمد خالد — Foundations notes (Arabic)
**File:** `Nasser_Khaled_Foundations_AR.pdf` (113 pages). Al-Khaldiya Engineering Consultants; Dr. Nasser Khaled, Foundations Dept., Housing & Building National Research Center (HBRC).

The embedded font is broken, so the original text is garbled. **OCR is done**: `Nasser_Khaled_Building_Execution_AR_ocr.txt` in the Desktop folder `05 OCR Searchable Codes`.

**The actual title is «تنفيذ المباني» (Building Construction Execution).** It is a site-execution guide, not a foundations book.

**Execution phases:**
1. **Preparatory:** site handover, soil investigation, clearing, stockpiling, overall and detailed schedules, site levels grid, access, site facilities and utilities.
2. **Structural:** setting out, excavation, soil replacement where the soil report requires it, plain and reinforced concrete, masonry, insulation layers.
3. **Installations and finishes:** plaster, joinery, aluminium, electrical, plumbing, tiling, cladding, paving, damp/thermal insulation.
4. Handover.

**Chapters:**
- execution sequence
- excavation
- foundations
- backfill
- plain concrete
- reinforced concrete: footings, ground beams, RC walls
- timber formwork
- reinforcement and steel fixing

**Use:** site/construction-sequence knowledge and QA checklists for supervision. Supports the "construction" side of BIM (4D sequencing).

## 9) G. G. Schierle — Architectural Structures (excerpts)
**File:** `Architectural_Structures_1681899428.pdf` (227 pages, English, IBC 2003-era).

Structures for architects: loads, statics, strength and stability, design methods, and horizontal and vertical systems. Full summary in **note 51**.

## 10) Mechanics of Materials
**File:** `Mechanics_of_material.pdf` (883 pages; scanned binder, no text).

Textbook covering stress, strain, axial, torsion, bending, shear, transformations, deflection and buckling. Low priority for the agent; OCR only if needed.
