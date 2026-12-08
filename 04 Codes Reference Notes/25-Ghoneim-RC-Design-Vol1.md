# Design of Reinforced Concrete Structures — Vol. 1 (Dr. Mashhour A. Ghoneim et al., 2nd edition)

**Source file:** `Design_of_Reinforced_Concrete_Structure_-_Volume_1_-_DR._Mashhour_A._Ghoneim.pdf` (219 pages, scanned).
**OCR:** `Ghoneim_RC_Vol1.txt` and a searchable PDF, in the Desktop folder `05 OCR Searchable Codes`. The English text OCRs well.
**Basis:** "the latest edition of ECP 203" at the time of the 2nd edition (ECP 203-2007 era). The authors recommend using the code alongside the book.
**Audience:** undergraduate and graduate courses, and practising engineers. Many worked examples, plus appendices of design aids (charts and tables).

## Contents
1. **Reinforced concrete fundamentals**
   - RC behaviour; concrete properties (compressive and tensile strength, E, biaxial strength, shrinkage, creep)
   - reinforcing steel
   - **limit states design**: strength reduction factors, load classification, load combinations
2. **Singly reinforced sections**
   - flexure theory and assumptions; stress-strain curves; equivalent rectangular block
   - analysis; **maximum steel (cmax/d)**; balanced / under- / over-reinforced sections; **minimum steel**
   - design by first principles; design aids (Examples 2.1–2.15)
3. **Doubly reinforced beams and T-beams**
   - analysis and maximum steel
   - T- and L-sections; flange width; design curves (charts C1-J, RT-J) (Examples 3.x)
4. **Shear in RC beams**
   - elastic vs cracked shear; slender beam behaviour with and without stirrups
   - **ECP procedure**: critical sections, upper limit qu,max, concrete share qcu, stirrups
   - code requirements for shear reinforcement (Examples 4.1–4.4)
5. **Bond, development length and splicing**
   - average vs true bond; **Ld per ECP 203**
   - bar cut-offs, moment of resistance diagram, **curtailment rules**
   - bent-up bars; anchorage of web reinforcement
   - **lap, welded and mechanical splices**
6. **Design of simple and continuous beams**
7. **Truss models** for RC beam behaviour
8. **Torsion**
- **Appendices:** design aids

## Key ECP values used in the book (2007-era; check against ECP 203-2020)
- **cmax/d, the maximum neutral axis depth (Table 2.1):**
  | fy (N/mm²) | cmax/d |
  |---|---|
  | 240 | 0.50 |
  | 280 | 0.48 |
  | 360 | 0.44 |
  | 400 | **0.42** |
  | 450 | 0.40 |
  - For comparison, the balanced cb/d is about 0.74 for fy = 240.
  - Example: Rmax ≈ 0.187 for fy 400.
- **Minimum flexural steel (ECP 4.2.1.2.g, Eq. 2.29):**
  - As,min = smaller of (0.225√fcu / fy)·b·d and 1.3·As,req.
  - It must also be ≥ 0.25% b·d for mild steel and ≥ 0.15% b·d for high-grade steel.
  - For fcu ≥ 25 the third condition never governs, so it simplifies to Eq. 2.30.
- Worked examples follow a fixed step order: assume d → compute Mu,max (c/d ≤ cmax/d) → As → check As,min and As,max.

## Vol. 2 and Vol. 3
- **Vol 2** (327 pages): OCR running.
- **Vol 3** (425 pages): OCR queued.

Their notes will be added here once OCR finishes.
