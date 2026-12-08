# ACI 315-99 — Details and Detailing of Concrete Reinforcement

**Source file:** `ACI_315-99_Detailing.pdf` (44 pages, ACI Committee 315). Supersedes ACI 315-92; effective 31 Aug 1999.
**Status:** Superseded in 2018 by **ACI 315-18** (specification for details) + **ACI 315R-18** (guide for structural drawings / placing drawings). Section references to "ACI x.x" inside 315-99 point to the **ACI 318-95/99 numbering** (e.g. 7.1 hooks, 7.2 bends, 12.2 development, ch. 21 seismic). Current ACI 318-19 uses different numbers (25.3 hooks/bends, 25.4 development, 25.5 splices, ch. 18 seismic). Check numbers against 318-19 before using.

Units: inch-pound and hard SI given side by side. Do not mix hard-metric and inch-pound values (§Foreword).

## Structure
- **Part A — A/E responsibilities**
  - Ch 1: structural drawings
  - Ch 2: standards of practice
- **Part B — Detailer responsibilities**
  - Ch 3: placing drawings
  - Ch 4: fabricating practice standards
  - Ch 5: bar supports
  - Ch 6: computer-assisted detailing
  - Ch 7: locating bars given only by size/spacing
- **Part C — Figures and tables**
  - Table 1: standard hooks (A, G, J, H dimensions)
  - Fig 1–7: typical details (slabs, beams, columns, seismic)
  - Fig 8–9: fabrication tolerances
  - Fig 10: standard bar bends (types 1–32, S1–S6 stirrups, T1–T9 ties)
  - Fig 11–12: stirrups
  - Fig 13–14: column ties
  - Fig 15: wall corners
  - Fig 16: closed stirrup failure
  - Fig 17–18: seismic columns and walls
  - Fig 19: slab bar location

## Core principle — who decides what
- The **A/E** gives a clear statement of design requirements. They **must not** just refer the detailer to the code. They interpret the code and show it as specific details or notes (§1.1, §3.5.4).
- The **detailer** develops all dimensions and quantities to conform to the structural drawings and specs. Where something is omitted, ambiguous or incompatible, the detailer **requests** clarification. Any solution the detailer suggests is valid only after A/E review and approval (§1.1, footnote §3.7.3).
- The A/E should require placing drawings to be **submitted for approval** before fabrication (§1.1, §3.5.1).

## What the structural drawings must show (§1.3)
- **General:**
  - type and grade of steel, and any coatings
  - service live load, partition/ceiling/hanging loads, special dead loads
  - f'c and concrete dimensions
  - anchorage lengths
  - location and length of lap splices
  - type and location of mechanical and welded splices
  - cover
  - required joints
  - sleeves, plus any special bars around sleeves and openings
- **Beams/girders (§1.3.2):** schedule with:
  - mark and size
  - number and size of straight and bent bars
  - bending notes
  - stirrup number, size and spacing
  - top bar location
  - two-layer requirement
  - T-beam flange crack-control bars where needed
  - beam-column joint sections
- **Columns (§1.3.3):**
  - size
  - number, location, grade and size of bars
  - details where the section or reinforcement changes
  - **splice method always defined**: arrangement, type (lap / mechanical / welded), lap length, stagger
  - bar orientation when the bars are not two-way symmetrical

## Standards of practice (Ch 2)
- **Tolerances:** ACI 117 plus Fig 8–9. Stricter tolerances must be stated in the contract documents (§2.2).
- **Bar lengths:** all dimensions **out-to-out**. Bar length = sum of detailed dimensions including hooks A and G (§2.3, §3.7).
- **Clear spacing between parallel bars (§2.5.1):**
  - Buildings: max(1 db, 1⅓ × max aggregate, 1 in. / 25 mm)
  - Cast-in-place bridges: max(1.5 db, 1.5 × aggregate, 1.5 in. / 40 mm)
- **Bundled bars (§2.5.3, §2.6.6):**
  - Max 4 bars per bundle.
  - Clear space between bundles = diameter of a single bar of equivalent area. Bridges use 1.5 × that.
  - Bundles must be enclosed in ties; ties ≥ No. 4 (No. 13).
  - Use butt splices or separate splice bars.
- **Stirrups (§2.5.2, §2.8.3):**
  - The A/E specifies size, spacing, location and type (open, or closed stirrup-ties).
  - **Closed for shear:** overlapping 90° hooks, or spliced U-pairs.
  - **Closed for torsion:** overlapping **135°** hooks around a longitudinal bar. 90° hooks or laps fail under high torsion through cover spalling (Fig 16).
  - One longitudinal bar in each corner, diameter ≥ stirrup diameter, and ≥ No. 4.
  - Stirrup support bars must be specified by the A/E.
- **Columns:**
  - **Offset bends:** slope ≤ **1 in 6**. Add ties within **6 in. (150 mm)** of the bend; in practice 3 closely spaced ties, one of them a regular tie (§2.6.2).
  - **Section change < 3 in. (80 mm):** offset-bend the verticals. **≥ 3 in.:** stop the bars at the slab and use separate dowels (§3.7.7.2).
  - **Changing bars between floors:** area extended from below ≥ area required above. Terminated bars are cut **within 3 in. (75 mm) of top of floor** unless shown otherwise (§2.6.3).
  - Bars ending **< 6 ft (1800 mm)** above the footing top extend into the footing (§2.7.3).
  - **Spirals (§2.6.4, §3.7.8):**
    - pitch to nearest ¼ in. (5 mm)
    - clear spacing 1 in. (25 mm) ≤ s ≤ 3 in. (80 mm), and ≥ 1⅓ aggregate
    - **1½ extra turns** top and bottom
    - splice by **48 db** lap (≥ 12 in. / 300 mm) or weld
    - one-piece shipping height ≤ 25 ft (7.5 m)
    - spiral runs from top of floor/footing to the lowest horizontal bars above
  - **Minimum spiral diameters (formed / collapsible):**
    - 3/8 in. (10 mm): 9 / 14 in. (225 / 350 mm)
    - 1/2 in. (13 mm): 12 / 18 in. (300 / 450 mm)
    - 5/8 in. (16 mm): 15 / 24 in. (375 / 600 mm)
    - 3/4 in. (19 mm): 30 in. (750 mm) / —
  - **Ties:** one-piece patterns (Fig 13) for cages preassembled on site. Two-piece patterns (Fig 13–14) for field assembly around staggered butt splices.
  - Detailers lap column verticals using the **lap length for the bars in the column above** (§2.7.3).
- **Development and splices (§2.7):**
  - Lap location and length must be on the drawings; the code's strength depends on db, f'c, spacing, cover, position and stress type.
  - Splice at points of minimum stress (inflection); avoid splicing at critical tension.
  - Non-contact laps in flexural members: transverse spacing ≤ min(lap/5, 6 in. / 150 mm).
  - **No lap splices for No. 14 and No. 18 (43, 57)**, except compression to smaller dowels into footings. Use butt splices. AASHTO/AREMA allow no laps above No. 11.
  - If the footing is too shallow for dowel embedment, use **smaller and more** dowels of equal area. Hooks do **not** count for compression embedment.
  - **Separate dowels needed** where: the column changes ≥ 3 in.; placement is delayed; or between structural units.
  - **WWF laps:**
    - Deformed fabric: ≥ 1.3 ld, ≥ 8 in. (200 mm).
    - Plain fabric: ≥ one cross-wire spacing + 2 in. (50 mm), and ≥ 1.5 ld (≥ 6 in.) when As,prov/As,req < 2. When the ratio > 2: 1.5 ld (≥ 2 in.).
  - **Butt splices:** mechanical or welded; end-bearing for compression only. Welding per **AWS D1.4**. Typical weld prep: square-cut lower bar, double-beveled upper bar.
- **Joints (§2.8):**
  - **Frame corners:** no kinks; bend centre inside the joint; A/E shows nonstandard radii.
  - **Wall corners:** horizontal bars extended and developed past the corner. Details differ for loads that **open** vs **close** the corner (Fig 15).
  - **Structural integrity:** continuous bars or Class A laps; hooks at discontinuous supports; perimeter beams have continuous top and bottom bars inside closed stirrups (ACI 7.13 at that edition).
- **Seismic (§2.10)** — numbers follow ACI 318-95/99 ch. 21; verify against 318-19 ch. 18.
  - **Materials:**
    - f'c ≥ 3000 psi (20 MPa); lightweight concrete ≤ 4000 psi (30 MPa).
    - Longitudinal bars ASTM **A706**. A615 is allowed if actual fy ≤ specified fy + 18 ksi (120 MPa) and fu ≥ 1.25 × actual fy.
  - **High-risk beams:**
    - ≥ 2 continuous bars top and bottom.
    - M+ at the joint face ≥ ½ M−; anywhere along the span, M+ and M− ≥ ¼ M− (face).
    - Top bars spliced near midspan; **bottom bars not spliced at columns**.
    - Exterior joints: 90° hooks to the far face of the core; ldh ≥ max(8 db, 6 in., fy·db / (65√f'c)).
    - Hoops over 2h from each face; elsewhere stirrups ≤ d/2.
  - **Moderate-risk beams:**
    - M+ ≥ ⅓ M− at the face; all sections ≥ ⅕.
    - Stirrups over 2h: first at **2 in. (50 mm)**, then ≤ min(d/4, 8 db,long, 24 db,stirrup, 12 in.); remainder ≤ d/2.
  - **High-risk columns:**
    - Hoops closed with 135° hooks and **6 db (≥ 3 in. / 75 mm)** extensions.
    - Crossties engage peripheral bars.
    - Spacing ≤ min(b/4, 4 in. / 100 mm) over lo = max(h, clear height/6, 18 in. / 450 mm), and through the joint.
    - Outside lo: ≤ min(6 db, 6 in.).
    - Laps **only in the centre half** of the column, as tension splices.
    - Mechanical/welded splices staggered ≥ 24 in. (600 mm) on alternate bars.
    - No bar offsets inside the joint.
  - **Moderate-risk columns:**
    - so ≤ min(8 db, 24 dtie, ½ min dimension, 12 in.) over lo = max(clear/6, max dimension, 18 in.).
    - First tie at ≤ so/2.
  - **Walls:**
    - Two curtains if Vu > 2Acv√f'c (psi).
    - ρ ≥ 0.0025 each way; s ≤ 18 in. (450 mm).
    - Boundary element if stress > 0.2 f'c; continue until < 0.15 f'c.
  - **Joints:** beam bar force at 1.25 fy; column hoops continue through the joint.
  - **Flat slabs (moderate):**
    - Moment-transfer steel (≥ ½ of the column strip) within c2 + 3h (edge/interior) or c2 + 1.5h (corner).
    - ≥ ¼ of column strip top bars continuous.
    - Continuous bottom bars ≥ ⅓ of column strip top.
    - ≥ ½ of midspan bottom bars continuous.
- **Coated bars (§2.11):**
  - Epoxy (ASTM A775) marked **(E)** or *; galvanized (ASTM A767, Class 1 = 3.5 oz/ft² / 1070 g/m²) marked **(G)**.
  - Use coated tie wire and dielectric supports, coated for 2 in. (50 mm) from contact.
  - Never mix galvanized with uncoated bars or dissimilar metals.
  - Maximize straight bars; minimize bar sizes.
  - Field cutting is not recommended.

## Placing drawings (Ch 3)
- **Definition:** working drawings showing the number, size, length and location of bars for fabrication and placing. They can include plans, details, elevations, schedules, material lists and bending details.
- The contract documents plus addenda are the **sole authority** (§3.2). The contractor supplies field conditions, construction joints and the pour sequence (§3.3).
- **Layout (§3.4.1):** plan at top-left, elevations and details below/right, **schedules and bending details at top-right**, north arrow beside every plan.
- **Fabricator workflow (§3.5.1):**
  1. placing drawings
  2. submit for approval
  3. bar lists
  4. fabricate
  5. coat
  6. bar supports
  7. tag, bundle and deliver
- Detail and deliver **by units** (footings, walls, columns, each floor, roof). Keep units as large as practical.
- **Marks (§3.5.2):**
  - Keep the structural-drawing marks. Add a suffix for variants (2B3 → 2B3A); joists J → R for ribs.
  - **Buildings:** only **bent bars get marks**; a straight bar is identified by its size and length.
  - **Highways:** every bar is marked.
- **Beams (§3.5.5):** show:
  - overall bar length
  - hook height where it controls
  - lap lengths
  - offsets
  - bar position relative to supports when not symmetrical
- **Slabs:** identical panels share a letter. In skewed panels, fan the bars to spacing at midspan. Show extra bars at openings.
- **Columns:** schedule form; plan sketches of bar arrangements; lap length and location; mechanical splice locations; offset bars.
- **Dowels:** detail and order with the element **cast first** (§3.5.8, §3.7.9). Typical places:
  - footing → column
  - footing → wall
  - wall intersections
  - stairs → walls
  - construction joints
  - non-offsettable column bars
- **Highway drawings (§3.6):**
  - Combined structural/placing drawings.
  - Station or bridge number on all tags.
  - Cover must say whether it is measured to the main bars or to the stirrups.

## Fabrication rules (§3.7, Ch 4)
- **Minimum inside bend diameters (ACI 318, in that edition's numbering) (§3.7.1):**
  - No. 3–5 (10–16 mm): 6 db; ties and stirrups **4 db**
  - No. 6–8 (19–25 mm): 6 db (ties and stirrups too)
  - No. 9–11 (29–36 mm): 8 db
  - No. 14, 18 (43, 57 mm): 10 db
  - WWF stirrups: 4 db for deformed wire > D6; 2 db for other wire. Bends < 8 db must be ≥ 4 db from a welded intersection.
- **Standard hooks (§3.7.2):**
  - 180° + max(4 db, 2½ in. / 60 mm)
  - 90° + 12 db
  - **Stirrups/ties:**
    - 90° + 6 db for No. 3–5
    - 90° + 12 db for No. 6–8
    - or 135° + 6 db
  - **Seismic hoops:** 135° + max(6 db, 3 in. / 75 mm)
  - Table 1 hook allowances A/G are rounded to 1 in. (25 mm) for end hooks and ¼ in. (5 mm) for stirrups and ties. Mark J, A, G or H when it controls.
- **Stirrup hooks** turned outward into thin slabs need cover; otherwise turn them inward and tell the A/E (§3.7.3).
- **Radius bending (§3.7.5):** prefabricate when the radius or length is below the table values:
  - No. 3: 5 ft
  - No. 4: 10 ft
  - No. 5: 15 ft
  - No. 6–7: 40 ft
  - No. 8: 60 ft
  - No. 9: 90 ft
  - No. 10–11: 110 ft
  - No. 14: 180 ft
  - No. 18: 300 ft
  - No. 14/18 bent to R ≤ 20 ft get **+18 in. (450 mm)** at each end, flame-cut on site.
- **Truss bars (§3.7.6):** standard slant 45°; slants rounded to ½ in. (10 mm).
- **Spirals:** height tolerance ±1½ in. (40 mm). Spacers no longer than spiral + one pitch.
- **Bar list order (§3.7.10):**
  - straight → bent (including stirrups and ties) → spirals
  - grade always shown
  - largest size first, longest first
- **Bending extras (§4.2):**
  - **Light:** all No. 3, stirrups, ties and hoops; bars with > 6 bends in one plane; bars bent in more than one plane; radius bends (R ≥ 12 in. / 300 mm).
  - **Heavy:** No. 4–18 with ≤ 6 bends in one plane, and single-radius bends.
  - **Special:** closer tolerances, multi-plane radius bends, etc.
- Bars are sold by **theoretical weight** from out-to-out lengths.

## Bar supports (Ch 5)
- If the specs only say "accurately placed and adequately supported", the contractor chooses the supports (§5.1.1). If the type is specified, the detailer shows the type, location and quantity (§5.1.2).
- **Types:** wire (per CRSI Manual of Standard Practice), precast concrete blocks, all-plastic.
  - Heavy multi-layer bars need more chairs.
  - Blocks look different on sandblasted or bush-hammered faces.
- **Side-form spacers:** not detailed unless required. Beam bolsters run transverse to the beam.
- **On-ground elements:**
  - Supports are detailed for **top bars only** in slabs on grade, grade beams, footings and mats **≤ 4 ft (1.2 m)** thick, at an average of ≤ 4 ft each way.
  - Bottom-bar supports only if specified.
  - Mats > 4 ft: by special arrangement.
- Bar supports are **not** for buggy runways.

## Computer detailing (Ch 6) — relevance to BIM
- **Label system:** each placing operation gets a label number shown on the drawing and in the computer output. This is the ancestor of rebar tags and schedules in Revit/ASD.
- Approved placing data generates the shop orders: weigh, sort by grade, tag colour, bend type, size and length.

## Ch 7 — bars given only as size/spacing
- Drawings often say "No. 4 @ 12 in." per running foot. If the first-bar position or the total count is given, follow it. Otherwise the detailer applies the recommended starting positions (Fig 19), typically the first bar at ≤ ½ spacing from the support face or edge.

## Use in our workflow (BIM / shop drawings)
- Use as a **checklist for RFIs**: every item in §1.3 that is missing from the IFC/design drawings becomes an RFI to the A/E, not a detailer assumption.
- Revit rebar shapes ↔ Fig 10 bar types (out-to-out dimensions, hook allowances).
- Bar marks: mark bent bars only (buildings).
- Schedules: follow the §3.7.10 sort order for the BBS.
