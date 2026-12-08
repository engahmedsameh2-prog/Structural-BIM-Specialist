# U.S. National CAD Standard (NCS) v4.0

**Source file:** `NCS_V4.pdf` (978 pages, © NIBS 1999–2007).
**Status:** v4.0 is old. Later versions are NCS v5 (2011) and v6 (2014), and NCS is now maintained alongside the US National BIM Standard (NBIMS-US).

**Contents:**
- **AIA CAD Layer Guidelines**
- **Uniform Drawing System (UDS)**, CSI, Modules 1–8:
  1. drawing set organization
  2. sheet organization
  3. schedules
  4. drafting conventions
  5. terms and abbreviations
  6. symbols
  7. notations
  8. code conventions
- **Plotting Guidelines:** black/white/grey, line widths, colour
- Tri-Service Center / SMACNA / BIM references

## Layer naming (AIA CAD Layer Guidelines, CLG-5)
- **Format:** `Discipline-Major-Minor-Minor-Status`, e.g. `A-WALL-FULL-DIMS-N`.
  - **Mandatory:** Discipline designator and Major group (4 characters).
  - **Optional:** up to two Minor groups (4 characters each) and a Status (1 character).
  - Fields are separated by "-".
- **Discipline designator:**
  - Level 1 = 1 character + "-" (e.g. `S-`)
  - Level 2 = 2 characters (e.g. `SF` structural framing)
- **Status codes:**
  - N new
  - E existing
  - D demolish
  - F future
  - T temporary
  - M move
  - X not in contract
  - 1–9 phase numbers
- **Structural examples from the layer list:**
  - `S-COLS` columns, `S-COLS-CONC`, `S-COLS-STEL`
  - `S-BRCG-STEL-HORZ` (and other bracing layers)
  - `S-FNDN` foundations
  - beams, slabs, walls, grids and annotation follow the same pattern
- Keep one consistent format and length per project. This gives conceptual conformance with **ISO 13567** (CAD layer naming).

## Sheet identification (UDS Module 1)
- **Format:** `AANNN`, e.g. `S-101`. It has three parts:
  - **Discipline designator** (`S-`, `SF`, …)
  - **Sheet type designator**, 1 digit:
    - 0 general
    - 1 plans
    - 2 elevations
    - 3 sections
    - 4 large-scale views
    - 5 details
    - 6 schedules and diagrams
    - 7–8 user defined
    - 9 3D representations
  - **Sequence number**, 2 digits
- Two levels: Level 1 for most projects; Level 2 for complex ones.
- The hyphen is a required placeholder. An underscore is allowed where the operating system rejects hyphens.
- **Set order:** General, then disciplines in a fixed sequence (Hazardous materials, Survey, Geotechnical, Civil, Landscape, Structural, Architectural, Interiors, Equipment, Fire protection, Plumbing, Process, Mechanical, Electrical, Telecom, Resource, Other, Contractor/shop drawings, Operations).
- **Sheet layout:** a module grid with a title block, a drawing area and a notes column.

## How it fits our BIM work
- On US-led or Gulf projects that use "NCS / AIA layers": DWG exports from Revit use the **layer export table** mapped to NCS names, e.g. `S-COLS`, `S-BEAM`, `S-SLAB`, `S-GRID`, `S-ANNO-TEXT`.
- Sheet numbers in the BEP information standard can follow `S-101`, while ISO 19650 container IDs (`PRJ01-ABC-ZZ-01-DR-S-0101`) stay as file names. **Record the mapping in the BEP §8.1.**
- UK / ISO 19650 projects use **ISO 13567 / BS 1192 / Uniclass** layer names instead. State which applies in the BEP.
