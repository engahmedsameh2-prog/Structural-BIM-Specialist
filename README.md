# Structural BIM Specialist

A practical AI-assisted structural BIM workflow for coordinating Revit, ETABS, structural calculations, BIM information management, and engineering documentation.

## Vision

The project aims to reduce repetitive structural engineering work while keeping engineering judgment, model validation, and final approval in the hands of the professional. It combines Claude-driven orchestration with native engineering tools such as Autodesk Revit and CSI ETABS.

## Key capabilities

- **AI-to-Revit bridge:** A user-enabled Autodesk Revit add-in receives JSON job files, runs approved actions in the active model, and writes structured results.
- **Dynamic C# scripting:** Supports compiling and executing controlled C# scripts inside Revit through the add-in bridge.
- **Model automation:** Creates structural elements, manages foundations and rebar workflows, and exports model information.
- **ETABS workflow support:** Scripts and PowerShell utilities help extract, organize, and review design tables and model outputs.
- **BIM information management:** Includes ISO 19650 reference notes and BEP/TIDP/MIDP workflow templates.
- **Engineering knowledge base:** Organized notes covering ECP, ACI, AISC, SBC, detailing, loading, and structural design topics.

## Repository structure

- `Econstruct_test/_src/` — Revit C# add-in source and Claude bridge implementation.
- `Econstruct_test/jobs_pending/` — Example JSON action payloads for the bridge.
- `ETABS_outputs/` — ETABS extraction scripts and representative table workflows.
- `02 ISO 19650 Reference Notes/` — Original study notes covering ISO 19650 and BIM delivery concepts.
- `04 Codes Reference Notes/` — Technical summaries and code-comparison notes.
- `01 Templates/` — BEP and TIDP/MIDP templates.

Large proprietary project models, native CAD/Revit files, publisher-owned standards, and OCR copies of standards are intentionally excluded.

## AI workflow

1. A JSON job is written to the local Claude Bridge jobs directory.
2. The Revit add-in detects the job while Revit is idle.
3. The requested action runs inside the active Revit document.
4. A JSON result is written to the local results directory and the source job moves to the completed directory.

The bridge is disabled by default and is only activated explicitly inside Revit.

## Technology

- C#
- Autodesk Revit API
- CSI ETABS
- JSON
- PowerShell
- ISO 19650 and BIM document coordination

## Status

Active development. Core areas include Revit integration, AI-assisted model operations, ETABS extraction, engineering standards research, and BIM document coordination.
