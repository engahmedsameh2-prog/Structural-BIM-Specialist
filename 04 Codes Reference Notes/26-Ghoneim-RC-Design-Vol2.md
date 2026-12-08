# Design of Reinforced Concrete Structures — Vol. 2 (Prof. Mashhour A. Ghoneim & Dr. Mahmoud T. El-Mihilmy, Cairo University, 2nd edition 2008)

**Source file:** `Design_of_Reinforced_Concrete_Structure_-_Volume_2_-_DR__Mashhour_A__Ghoneim.pdf` (327 pages, scanned).
**OCR:** `Ghoneim_RC_Vol2_ocr.txt` and a searchable PDF, in the Desktop folder `05 OCR Searchable Codes`.
**Basis:** ECP 203 (2007 edition). Where ECP 203-2020 differs, 2020 governs (see note 32; e.g. the 2020 deflection table is for fy = 420).

## Chapters
1. **Solid slabs**
   - one-way: definition, behaviour, effective span, minimum thickness, moments
   - two-way: elastic plate analysis, **ECP load distribution factors α/β**, minimum thickness, corner reinforcement
2. **Hollow-block slabs**
   - one-way: block arrangement, code provisions, ribs, **hidden beams**
   - two-way: ribs and projected beams
3. **Paneled beams** (grid floors): code provisions; simplified two-way method
4. **Flat slabs**
5. **Stairs**: cantilever type, slab type
6. **Short columns, concentric load**
   - tied and spiral columns; code provisions; splicing of verticals
   - composite columns (steel tube or encased shape)
   - column loads by the area and reaction methods
7. **Eccentric sections**: interaction diagrams, failure modes, development
8. **Slender columns**
9. **RC frames**
- Appendices: design aids

## Key ECP provisions as presented (2007 basis)
- **One-way slab L/t without deflection check (Table 1.1, fy = 400, spans < 10 m, cantilevers < 2 m):**
  | Member | Simply supported | One end continuous | Both ends continuous | Cantilever |
  |---|---|---|---|---|
  | Solid slabs | 25 | 30 | 36 | 10 |
  | Hidden beams and hollow blocks | 20 | 25 | 28 | 8 |
  - For other steel grades, divide by (0.40 + fy/650).
  - ⚠ ECP 203-2020 Table 4-10 gives 25 / 28 / 31 / 10 and 20 / 23 / 24 / 8 at fy = 420. **Use 2020.**
- **Absolute minimum one-way slab thickness:** L/30 (simple), L/35 (one end continuous), L/40 (both ends); **≥ 80 mm** for static loads, **≥ 120 mm** for dynamic loads. Cover ≥ 20 mm.
- A slab panel supported on two sides only acts **one-way**, whatever its aspect ratio.
- **Two-way slab load distribution:**
  - r = (mb × b) / (ma × a), where m = 1.0 (simple), 0.87 (one end continuous), 0.76 (both ends continuous).
  - wα = α·wsu (short direction), wβ = β·wsu (long direction), from Table 1.2.
  - Worked example: wu = 1.4(25t + flooring) + 1.6LL.
- **Hollow-block slabs (2.2.3):**
  - top slab ts ≥ max(50 mm, clear block spacing/10)
  - clear rib spacing e ≤ **700 mm**
  - rib width ≥ max(**100 mm**, t/3)
  - top-slab mesh ≥ **5Ø6/m perpendicular** to the ribs and **4Ø6/m parallel** to them
  - wet the blocks before casting
  - cross ribs are needed on longer spans
- **Paneled beams:** depth ≈ short span / 12–16. All beams have the same depth. Main steel runs in the short direction (d = t − cover). Long-direction steel sits on top (d = t − cover − Ø).
- **Tied columns (6.2.2):**
  - **Steel:** As,min = 0.8% of the **required** Ac, and ≥ 0.6% of the chosen Ac. As,max = **4% interior / 5% edge / 6% corner**.
  - **Bars and size:** minimum bar **Ø12**; minimum dimension **200 mm** (250 mm usual in practice). Add intermediate bars if the side is > 300 mm.
  - **Bar spacing:** ≤ 250 mm between tie-supported bars; an unsupported bar ≤ 150 mm from a supported bar.
  - **Ties:** spacing ≤ min(15 × smallest bar Ø, 200 mm); diameter ≥ max(Ø/4, 8 mm); volume ≥ 0.25% of the concrete volume per metre.
- **Spiral and composite columns:** spiral volume ratio from Eq. 6.25; minimum steel-tube wall thickness per ECP; capacity Eq. 6.24.

## Chapters 7–9 (OCR completed)
- **Eccentric sections (ch 7):**
  - interaction diagrams; failure modes (compression / balanced / tension)
  - building the diagram point by point
  - biaxial bending; design charts in the appendix
- **Slender columns (ch 8):**
  - definitions (8.1)
  - building classification into braced and unbraced (8.2–8.3)
  - ECP slenderness limits (8.4)
  - **additional moment** Madd = P·δ with δ = λ²t/2000 for braced columns (8.5)
  - unbraced columns using the average δ of the storey (8.6)
  - effective length factor k from **ECP Table 6-10** (e.g. k = 1.6 for an unbraced case in Example 8.x)
  - Same method as the Hanna Fawzy column example (note 50 §4).
- **RC frames (ch 9):**
  - frame analysis and design of girders and columns
  - frame corner and knee reinforcement details
  - Vol 3 ch 1 continues with special frames, arches and trusses.
- The worked examples include flat slabs (column-strip moments and moment transfer to the column, e.g. 0.9 × 0.5 × M), stairs (with torsion design), composite columns and spiral columns.
