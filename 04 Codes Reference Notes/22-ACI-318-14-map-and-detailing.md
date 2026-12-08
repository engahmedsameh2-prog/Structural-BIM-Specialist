# ACI 318-14 — Building Code Requirements for Structural Concrete (+ Commentary 318R-14)

**Source files:**
- `ACI_318-14.pdf` — English, 524 pages, code and commentary side by side. Text-searchable; the primary reference.
- `الكود_الامريكي_ACI_318-14_باللغة_العربية.pdf` — Arabic translation, 801 pages (translated by Eng. Fawaz Al-Ansi, Abdulkarim Al-Mahbashi, Ali Al-Muairi, Hisham Al-Muairi, Saddam Al-Baadani, Ghaleb Al-Baadani). Use it to explain concepts in Arabic. **If the two differ, the English text governs.**

**Edition:** 318-14 reorganized the code **by member type**; ACI 318-19 keeps the same layout with updated provisions. Changes in 318-19 include:
- Grade 80/100 bars
- the ldh equation and the ψr / ψo / ψp factors
- the size effect in Vc
- the minimum shear rule

**SBC 304-2018** is based on ACI 318-14. This makes 318-14 directly relevant to KSA projects.

## Chapter map (where to look)
| Ch | Topic | Ch | Topic |
|---|---|---|---|
| 1 | General | 15 | Beam-column and slab-column joints |
| 2 | Notation and terminology | 16 | Connections between members (precast, brackets, corbels) |
| 3 | Referenced standards | 17 | Anchoring to concrete |
| 4 | Structural system requirements | 18 | Earthquake-resistant structures |
| 5 | Loads (combinations: 1.4D; 1.2D + 1.6L + 0.5Lr …) | 19 | Concrete: design and durability (exposure classes F/S/W/C) |
| 6 | Structural analysis (cracked I: 0.35 beams, 0.70 columns, 0.25 slabs; P-Δ) | 20 | Steel reinforcement properties, durability, **cover** |
| 7 | One-way slabs | 21 | Strength reduction factors φ |
| 8 | Two-way slabs (incl. flat plates, punching via 22.6) | 22 | Sectional strength (flexure, axial, shear, torsion, punching, bearing) |
| 9 | Beams | 23 | Strut-and-tie |
| 10 | Columns | 24 | Serviceability (deflections, crack control, s ≤ 15(40000/fs) − 2.5cc) |
| 11 | Walls | 25 | **Reinforcement details** (spacing, hooks, development, splices, ties, spirals) |
| 12 | Diaphragms | 26 | Construction documents and inspection |
| 13 | Foundations | 27 | Strength evaluation of existing structures |
| 14 | Plain concrete | App. A | — |

**Member chapters 7–13 share one subsection pattern:**
- x.1 scope
- x.2 general
- x.3 design limits (minimum thickness)
- x.4 required strength
- x.5 design strength
- x.6 reinforcement limits
- x.7 reinforcement detailing
- x.8 other methods

Example: beam detailing = **9.7**; column detailing = **10.7**.

## Key detailing values (verified in the text)
- **Cover, cast-in-place nonprestressed (Table 20.6.1.3.1):**
  - **Cast against and permanently in contact with ground:** 3 in. (75 mm)
  - **Exposed to weather or in contact with ground:**
    - No. 6–18: 2 in. (50 mm)
    - No. 5 and smaller: 1½ in. (40 mm)
  - **Not exposed — slabs, joists, walls:**
    - No. 14, 18: 1½ in. (40 mm)
    - No. 11 and smaller: **¾ in. (20 mm)**
  - **Not exposed — beams, columns, pedestals, tension ties:** 1½ in. (40 mm) to primary bars, stirrups, ties, spirals and hoops
- **Minimum clear spacing (25.2):**
  - Horizontal layer: max(1 in., db, 4/3 dagg).
  - Layers stacked directly above each other, with ≥ 1 in. between layers.
  - Columns: max(1.5 in., 1.5db, 4/3 dagg).
- **Standard hooks, tension development (Table 25.3.1):**
  - **Inside bend diameter:** 6db for No. 3–8; 8db for No. 9–11; 10db for No. 14–18.
  - **Extension:** 90° = 12db; 180° = max(4db, 2.5 in.).
- **Stirrup / tie / hoop hooks (Table 25.3.2):**
  - **Inside bend diameter:** 4db for No. 3–5; 6db for No. 6–8.
  - **Extension:**
    - 90°: 6db for No. 3–5; 12db for No. 6–8
    - 135°: max(6db, 3 in.)
    - 180°: max(4db, 2.5 in.)
  - Hooks must enclose longitudinal bars.
  - WWR bends: 4db for deformed wire > D6, otherwise 2db.
- **Development length in tension (Table 25.4.2.2), simplified:**
  - **"Good" cases:** clear spacing ≥ db, cover ≥ db and minimum stirrups; or clear spacing ≥ 2db and cover ≥ db.
    - No. 6 and smaller: ld = fy ψt ψe db / (25λ√f'c)
    - No. 7 and larger: ld = fy ψt ψe db / (20λ√f'c)
  - **Other cases:** 3fy ψt ψe / (50λ√f'c) × db (No. 6 and smaller); 3fy ψt ψe / (40λ√f'c) × db (No. 7 and larger).
  - Units are psi. ld ≥ 12 in. Modification factors are in Table 25.4.2.4:
    - ψt = 1.3 for top bars (> 12 in. of fresh concrete below)
    - ψe = 1.5 / 1.2 for epoxy-coated bars
    - λ = 0.75 for lightweight concrete
- **Hooked development ldh (25.4.3.1):** ldh = max[fy ψe ψc ψr db / (50λ√f'c), 8db, 6 in.]. Measured from the critical section to the outside of the hook.
- **Tension lap splices (Table 25.5.2.1):**
  - **Class A** = max(1.0ld, 12 in.): only when As,prov/As,req ≥ 2.0 **and** ≤ 50% of the bars are spliced within the lap length.
  - **Class B** = max(1.3ld, 12 in.): all other cases.
  - Different bar sizes: take the greater of ld of the larger bar and ℓst of the smaller bar (25.5.2.2).
  - WWR (deformed): max(1.3ld, 8 in.).
- **Compression laps (25.5.5.1):**
  - fy ≤ 60 ksi: 0.0005 fy db
  - fy > 60 ksi: (0.0009 fy − 24) db
  - ≥ 12 in. in all cases
- **Column ties (25.7.2):**
  - Every corner bar, and every alternate bar, is held by a tie corner with an included angle ≤ 135°.
  - No unsupported bar more than **6 in. (150 mm) clear** from a supported bar.
  - Tie spacing ≤ min(16db,long, 48db,tie, least column dimension).
  - Tie size: No. 3 for bars ≤ No. 10; No. 4 for No. 11, 14, 18 and bundles.
- **Bundled bars:** ≤ 4 bars per bundle; enclosed by ties; ld increased 20% for 3-bar bundles and 33% for 4-bar bundles.

## Related legacy files in the library
- `building_design_code_english.pdf` = **ACI 318-95 / 318R-95** (371 pages). Old chapter numbering: 7 = details, 12 = development, 21 = seismic. Useful to read ACI 315-99 references.
- `ACI_318-1963_Code.pdf` = **ACI 318-63** (working stress plus early ultimate strength). Historical only.

## How to use with the agent
- For any number in a design or detailing question, answer with the **section number** (e.g., "Table 25.3.2"). Then check whether the project is on 318-14, 318-19 or SBC 304, and say which.
