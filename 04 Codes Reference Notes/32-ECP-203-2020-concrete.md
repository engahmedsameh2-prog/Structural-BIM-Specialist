# ECP 203-2020 — Egyptian Code for Design and Construction of Concrete Structures (الكود المصري لتصميم وتنفيذ المنشآت الخرسانية)

**Source file:** `ECP203-2020.pdf` (489 pages, scanned; HBRC). **This is the current edition.** It replaces ECP 203-2007 / 2018. The El-Taib detailing books and older Arabic notes cite 2007.

**OCR:** full Arabic text in `ECP203-2020_ocr.txt`, plus the searchable PDF in 3 parts, in the Desktop folder `05 OCR Searchable Codes`. Prose OCRs well. **Table numbers are unreliable in OCR.** The values below were **read visually from the page images**. For any other number, check the page image.

## Chapters
1. Scope and design basis
2. Concrete materials and mixes: aggregates, admixtures, workability, characteristic strength fcu, mix design, **durability (chlorides, sulphates, w/c)**
3. General considerations in section design: design methods, ultimate and serviceability limit states, stability, safety basis
4. **Limit states design**: flexure; axial + moment (including biaxial); composite sections; discontinuity regions; shear; shear friction; torsion; slabs and footings; punching; bearing; **development length, embedment and splices (4-2-5)**; bar curtailment; deflection; **cracking**
5. Prestressed concrete: materials, allowable stresses, minimum bonded steel, anchorage zones, analysis, punching, details
6. **Structural analysis of members**: slabs (spans, thickness, uniform and concentrated loads, yield-line); **flat slabs** (dimension limits, analysis, column heads); **columns** (slender braced/unbraced); walls; footings and pile caps; precast; strut-and-tie / nodes
7. **Structural detailing**: dimensions, laps, beam/column/slab details, seismic details (with figures)
8. Quality control: non-conformity, NDT, cores, hot-weather concrete
9. Execution: site preparation, materials, batching plants and small mixers, placing, curing, formwork, etc.

## Durability (Ch 2, Table 2-2): max chloride ions at 28 days (% of cement mass)
| Exposure | Min fcu | Max w/c | RC | Prestressed |
|---|---|---|---|---|
| Dry and/or protected from moisture | 21 MPa | — | 1.0 | 0.06 |
| Exposed to moisture, no external chlorides | 21 MPa | — | 0.30 | 0.06 |
| Exposed to moisture **and** external chlorides | 43 MPa | 0.40 | 0.15 | 0.06 |

Total SO₃ in concrete ≤ 4% of cement mass.

## Development length (4-2-5-1)
- **Formula:** Ld = (α β η · fy/γs) / (4 fbu) × Ø, with **fbu = 0.30 √(fcu/γc)** (Eq. 4-67).
- **α — bar end shape, tension / compression (Table 4-7):**
  - straight: 1 / 1
  - U-hook, L-hook, 135° hook, closed loop: **0.75** / 1
- **Welded transverse bars along Ld (Table 4-7):**
  - none: 1.0
  - one welded transverse bar: 0.70
  - two welded transverse bars: 0.50
- **Hook bend diameter D:** 4Ø for 240 steel; 6Ø for Ø ≤ 25 mm; 8Ø for Ø > 25 mm (high-grade steel).
- **β:** bar surface factor (Table 4-8).
- **η = 1.3** for horizontal tension bars with > 300 mm of concrete cast below; **1.0** otherwise.
- **Minimum Ld:** smooth bars with hooks ≥ max(35Ø, 400 mm); **deformed bars ≥ max(40Ø, 300 mm)**.
- **Bundled bars:** use an equivalent diameter, **Øe = 1.40Ø** (2 bars) or **1.70Ø** (3 bars). Use Øe for cover, spacing and crack checks.
- **Flexural members:** Ld may be reduced by As,req / As,prov, unless another clause forbids it.

## Splices (4-2-5-4)
- Avoid splices as far as possible. Splice only per approved shop drawings or under supervision, and never in zones of maximum stress.
- **Bar cut-off (Fig 4-27):**
  - Extend ≥ Ld past the theoretical point.
  - Bars at inflection points and simple supports: L ≥ αMu/Qu.
  - L ≥ Ld + 0.30d.
  - End anchorage L = 12Ø or d.
- **Lap splices:**
  - Contact or non-contact laps allowed. Non-contact clear gap ≤ min(150 mm, ⅕ of the lap length).
  - **Tension in flexure:** lap = Ld if staggered so lap axes are ≥ **1.3 × lap** apart (Fig 4-28).
  - Lap = **1.3Ld** if As,prov < 2 × As,req, or if > 50% of the bars are spliced at the section.
  - **Compression:** all bars may be spliced at one section; lap = Ld (compression).
  - **Compression lap with fy > 420 MPa:** ≥ (0.13fy − 24)·db. Use the larger of the compression lap and the compression Ld of the larger bar.
  - **Axial-tension members:** no laps. Use welded or mechanical splices, staggered ≥ **750 mm**, meeting 4-2-5-4-2.

## Deflection — span/depth limits without a deflection calculation (Table 4-10)
Values below are **L/t**, for **fy = 420 MPa**, beams and one-way slabs with L ≤ 6 m and cantilevers ≤ 2 m. For other steel multiply by **(0.40 + fy/700)** (Eq. 4-81). T-sections get a further reduction from Fig 4-32 (b/B).

| Member | Simply supported | One end continuous | Both ends continuous | Cantilever |
|---|---|---|---|---|
| Solid slabs | 25 | 28 | 31 | 10 |
| Ribbed slabs and hidden beams | 20 | 23 | 24 | 8 |
| Beams | 12 | 14 | 16 | 5 |

Does **not** apply to members supporting elements that deflection can damage, or to spans > 6 m, cantilevers > 2 m, heavy loads or irregular buildings. Check deflection in those cases.

## Exposure classes for the tension face (Table 4-11)
1. **Protected:** interior elements of ordinary buildings; permanently submerged elements in non-aggressive water (or permanently dry); well-insulated roofs.
2. **Unprotected:** elements in open air (bridges, poorly insulated roofs); first row of buildings near the shore; elements exposed to humidity (open halls, garages).
3. **Harmful exposure:** high humidity; repeated wetting/drying; **water tanks**; mildly aggressive vapours, gases or chemicals.
4. **Corrosive:** steel-corroding fumes, gases or chemicals; tanks, sewers and structures exposed to **seawater**.

## Maximum crack width wk,max (Table 4-12)
| Class | 1 | 2 | 3 | 4 |
|---|---|---|---|---|
| wk,max (mm) | 0.30 | 0.20 | 0.15 | 0.10 |

- **β (design / mean crack width):** 1.7 for load-induced cracks; 1.3 for restraint cracks in sections ≤ 300 mm; 1.7 for > 800 mm (interpolate between).
- **β1:** 0.8 deformed bars, 0.5 smooth. **β2:** 1.0 short-term, 0.5 sustained or repeated loads.
- **k1:** 0.8 deformed, 1.6 smooth. **k:** 0.8 for general restraint; rectangular sections 0.8 at h ≤ 300 mm, 0.5 at h ≥ 800 mm.
- Crack spacing srm = 50 + 0.25 k1 k2 Ø/ρr.
- **Crack check may be skipped** for ordinary buildings in classes 1 and 2 with live load ≤ 5 kN/m², for solid slabs ≤ 160 mm thick, and similar cases (4-2-3-4).

## Minimum concrete cover (Table 4-13), mm
| Class | All other elements, fcu ≤ 25 | All other elements, fcu > 25 | Walls & solid slabs, fcu ≤ 25 | Walls & solid slabs, fcu > 25 |
|---|---|---|---|---|
| 1 | 25 | 20 | 20 | 20 |
| 2 | 30 | 25 | 25 | 20 |
| 3 | 35 | 30 | 30 | 25 |
| 4 | 45 | 40 | 40 | 35 |

- Cover is **never less than the largest bar diameter** used.
- Increase cover where Ch 9 requires it (fire, etc.).
- Cover is measured to the outermost tension steel.
- Effective tension area for crack checks: hc,ef = 2.5(c + Ø/2), with the (h − x)/3 and t/2 limits (Fig 4-24).

## Using it in the agent
- Egyptian projects: quote the **ECP 203-2020** clause and table number.
- The El-Taib detailing books (note 24) and the Ali Abdelrahim notes (note 50) use ECP 203-**2007**. Where they differ (e.g., cover table values, lap rules), the **2020 values govern**.

## Ch 6 — Slabs (read visually from the page images)
- **One-way solid slabs (6-2-1-2):**
  - Bottom steel extended into the supports ≥ ⅓ of the midspan positive steel.
  - Distribution steel ≥ ⅕ of the main steel, with ≥ 4 bars/m.
  - Minimum main bar: Ø6 straight, Ø8 for bent bars. Smaller is allowed for mesh or precast.
  - **Slabs thicker than 160 mm:** top mesh each way ≥ 20% of the main steel, and ≥ 5Ø8/m.
- **Two-way solid slabs (6-2-1-3):**
  - Rectangular panels supported on four sides with r ≤ 2 are two-way.
  - Minimum thickness: **a/35** simply supported; **a/40** continuous on one side; **a/45** continuous on two sides (a = short effective span).
- **Hollow-block / ribbed slabs (6-2-2):**
  - **Dimensions:** clear rib spacing e ≤ **700 mm**; rib width b ≥ max(100 mm, t/3); topping ≥ max(50 mm, e/10).
  - **One-way ribbed (6-2-2-2):**
    - Distribution steel perpendicular to the ribs per the code minimum.
    - Steel parallel to the ribs ≥ **3Ø6/m**: one Ø6 between every two ribs plus one over each rib.
    - **LL ≤ 3 kN/m² and spans > 5 m:** ≥ 1 transverse rib at midspan, with bottom steel ≥ the main ribs' and top steel ≥ half of that.
    - **LL > 3 kN/m²:** one transverse rib for spans 4–7 m; **three** for spans > 7 m.
  - **Two-way ribbed (6-2-2-3):**
    - Hidden beams in the slab thickness: design like flat slabs.
    - Projected (deeper) beams: load distribution by Table 6-2 if LL ≤ 5 kN/m², Table 6-3 if > 5.
- **Flat slabs — minimum thickness (Table 6-3, Ln = longer clear span), given as Ln/x:**
  | fy (N/mm²) | No drops: exterior, no edge beam | No drops: exterior, with edge beam | No drops: interior | With drops: exterior, no edge beam | With drops: exterior, with edge beam | With drops: interior |
  |---|---|---|---|---|---|---|
  | 350 | 32 | 35 | 35 | 35 | 38 | 38 |
  | **420** | **30** | **33** | **33** | **33** | **36** | **36** |
  | 500 | 28 | 31 | 31 | 31 | 34 | 34 |
  - Edge beams count only if their depth is **≥ 3 × slab thickness**.
- **Columns in flat slabs:** least dimension ≥ max(**span/20** in the direction considered, **storey height/15**, **300 mm**). Smaller sizes need detailed punching and moment-transfer calculations (6-2-5-8-1). Column-head slope ≤ 45°.

## Ch 6 — Column detailing (6-4-7)
- **Minimum longitudinal steel, tied columns:** 0.80% of the **required** Ac, and ≥ 0.60% of the actual Ac, when λ is within the Table 6-7 limit. Beyond that:
  - rectangular: 0.25 + 0.015λb (%)
  - circular: 0.25 + 0.052λD (%)
- **Spiral columns:** ≥ 1% of the gross area, or 1.2% of the core area, whichever is larger.
- **Maximum steel (% of Ac):** **4% interior, 5% edge, 6% corner**; ≤ **8% at lap zones**.
- **Bar layout:**
  - At least one bar in each corner.
  - Minimum longitudinal bar **Ø12**.
  - **Minimum dimension 200 mm** (rectangular side or circular diameter).
  - Only corner bars allowed if the side ≤ **300 mm**. Otherwise add intermediate bars at ≤ **250 mm**, and keep any untied bar ≤ **150 mm** from a tied bar (Fig 6-17).
  - Circular columns: ≥ **6 bars**.
- **Ties:**
  - Spacing ≤ min(**15 × smallest longitudinal Ø**, **200 mm**).
  - Diameter ≥ max(¼ of the largest bar, **8 mm**).
  - Volume ≥ **0.25%** of the concrete volume.
  - Ties and spirals continue through beam-column joints.
- **Spirals:** pitch ≤ **80 mm** and ≥ **30 mm**. End anchorage: 3 extra turns, or a 100 mm / 10Ø tail into the core. Spiral bar ≥ **Ø8**.
- **Column concrete grade more than 40% above the slab concrete:** either cast a column-grade zone ≥ 600 mm around the column, or design with the lower grade (effective strength ≈ 75% column + 35% slab for confined columns).
- **Column bases:** transfer forces by bearing plus dowels. Dowels and laps must develop the required bearing/tension (4-2-4 / 7-3-3).
- **Composite columns:** see 6-4-8.

## Ch 9 — Execution
- **Minimum cover (9-8):** per 4-2-3-3-b (Table 4-13). For fire, use Tables 2-25 to 2-29.
- **Dimensional tolerances (9-9-2):**
  - grid and axis dimensions: **±5 mm** per bay or per 6 m
  - overall building dimension: **±25 mm** (up to 35 m)
  - plumbness per Table 9-1

## Ch 6-8 — Seismic provisions (read visually)
- **Materials (6-8-1):**
  - Actual-to-design yield ratio should not exceed 1.20.
  - Concrete **≥ 25 N/mm²**.
  - Effective (cracked) stiffness per 6-1-j.
- **Critical zones (Fig 6-35):**
  - beams: 2d from each column face
  - columns: lo at each end
  - shear walls: lw or hw/6 above the base, but ≤ 2lw
- **Seismic frames, general (6-8-2-1):**
  - Beam axis offset from the column centre ≤ ¼ of the column dimension (Fig 6-36).
  - Beam width ≤ min(column width + beam depth, 2 × column width).
- **Ductility classes:**
  - **Limited ductility** frames (6-8-2-2) and **sufficient ductility** frames (6-8-2-3) use the matching R from **ECP 201** (note 31).
  - If the frame does not meet the limited-ductility requirements, design for seismic loads with **60%** of the limited-ductility R.
- **Limited ductility — flat slabs (6-8-2-2-1):**
  - The column strip carries all moment transferred to the column.
  - γf·Mu (6-2-5-7) is resisted within c2 + 3t.
  - Reinforcement in that effective width ≥ ½ of the column-strip reinforcement.
- **Limited ductility — beams:**
  - **Hoops in the critical zone:** spacing ≤ min(d/4, 8 × smallest longitudinal Ø, 24 × hoop Ø, 200 mm).
  - **Outside the critical zone:** ≤ min(d/2, 200 mm).
- **Limited ductility — columns (6-8-2-2-3):**
  - **Hoops in the critical zone:** spacing so ≤ min of:
    - 8 × smallest longitudinal Ø (fy 420), or 6Ø (fy 500)
    - 24 × hoop Ø
    - ½ the smallest column dimension
    - **150 mm**
  - First hoop at ≤ so/2 from the beam face. Elsewhere spacing ≤ 2so and ≤ 200 mm.
  - ≥ **3 longitudinal bars per face**.
  - Design column shear for the maximum flexural capacity at both ends (Fig 6-39), using the axial load that gives the largest moment capacity.
- **Sufficient ductility — columns (6-8-2-3-3):**
  - **Size:** least dimension ≥ **300 mm**, preferably with short/long side ≥ 0.40.
  - Column dimension in the beam direction ≥ **20 × the largest beam bar Ø** passing through the joint.
  - **Strong column / weak beam:** if Pu > 0.04 Ag fcu, require **ΣMc ≥ 1.2 ΣMg** at each joint (Eq. 6-62).
    - Mc = column capacities at the joint faces, at the axial load that gives the lowest capacity.
    - Mg = beam capacities at the faces. For T-beams, include slab bars within 3 × slab thickness each side of the beam, provided they are properly anchored.
  - If this is not met at a limited number of joints, those columns may be ignored for stiffness and strength, but must still meet the ductile-hoop rules of 6-8-2-3-3.

## Ch 7 — Typical detailing figures
**Fig 7-4-b-1 / b-2 — flat slab reinforcement without and with drop panels (mesh):** minimum bar lengths measured from the support face, as fractions of the clear span Ln.

| Bar | Description | Length |
|---|---|---|
| a | minimum length | 0.14 Ln |
| b | minimum length | 0.20 Ln |
| c | minimum length | 0.22 Ln |
| d | minimum length | 0.30 Ln |
| e | minimum length | 0.33 Ln |
| f | maximum length | 0.20 Ln |
| g | maximum length | 0.24 Ln |

- **Column strip:** 100% of the top bars over the support; ≥ 50% of the bottom bars continuous; all bars in the column zone continuous (min 2 bars, clause 4-2-2-3-6).
- **Middle strip:** 50% of the bottom bars full length.
- **Edges:** min 24Ø or 300 mm anchorage at the edge; bottom bars lapped ≥ 75 mm past the support line.
- At discontinuous edges, extend top and bottom bars to the edge with full development.
