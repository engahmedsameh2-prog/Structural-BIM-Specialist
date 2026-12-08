## ISO 19650-4:2022 — Information exchange (1st ed., 2022; 12 pp)
Supplements Parts 1–3 & 5 with explicit process and criteria for EACH individual information exchange. Promotes open schemas/formats; allows alternatives when appropriate. Exchange requirements here are distinct from "EIR". Container: persistent ID + metadata; retrievable via CDE & status; persistent via revisioning & archiving. Criteria: completeness, schema compliance, continuity, elimination of spatial/specification conflicts. EN 17412-1 qualifies exchange via level of information need.

**Cl.1 Scope** — detailed process & decision criteria for executing an exchange (delivery stages per Part 2, operational trigger events per Part 3). "Shall consider" used.
**Cl.2 Normative refs**: ISO 6707-1, ISO 6707-2, ISO 19650-1:2018, -2:2018, -3:2020, -5.
**Cl.3 Terms**: 3.1.1 stage (ends at key decision point; handover = delivery stage AND operational trigger event) · 3.2.1 information provider (e.g., structural engineer preparing detailed proposal; maintenance team inspection report; includes authors of requirements) · 3.2.2 information receiver (appointing party or lead with authorization/acceptance into Published) · 3.2.3 information reviewer (provider before approval out of WIP; task team leader; delivery/operational team incl. lead before authorization; **can be an AI agent or automated rules-based process**).

**Cl.4 Process overview (Fig.1)** — each exchange executed per ISO 19650-2 5.6 & 5.7 or 19650-3 5.6. Steps: 1 generate WIP (5.1) → Decision A → 2 Shared (5.2) → Decision B → 3 Published (5.3); 4 change actions (5.4).
- Decision A: a1 approve for sharing (6.1) / a0 change action (5.4) / a2 omit shared state (6.4).
- Decision B: b1 authorize & accept for publication (6.2) / b0 change action.

**Cl.5 Process steps**
- 5.1.1 providers produce in WIP using shared/published resources & reference info as background.
- 5.1.2 mobilization & testing: test exchange methods BEFORE finalizing requirements and exchanging deliverables. Provider confirms authoring software supporting: import of reference schemas/formats; export of requested schemas/formats; interaction with issue & risk registers/management tools. Receivers & reviewers confirm versions of open and proprietary formats. Receivers consider open schemas (cross-party) and proprietary/native formats only where they don't disadvantage receivers' immediate or future needs. Receivers confirm review & integration software can: import into persistent container; federate (temporary information resource); link (references/semantic web).
- 5.1.3 implementation: under security arrangements / security management plan (Part 5). Exchange with appropriate status: when coherent; early in stage/trigger event; often when changed.
- 5.2 Shared: reviewers review vs Clause 7 criteria using shared info as context.
- 5.3 Published: receiver uses for key decisions, stage completion, subsequent stages.
- 5.4 Change actions (Fig.2): 5.4.2 identify issues & risks (examples: structural engineer reviews coordination models vs shared ones; MEP AHU resizing → electrical reviews; maintenance team checks equipment IDs). Collaborative issue register can hold information delivery risks; commercial/H&S risks separate. 5.4.3 allocate — document to lead or per appointment; direct allocation or collaborative review; via **BCF**, messages, or register. 5.4.4 implement — provider revises in own WIP (only provider can modify their WIP container).

**Cl.6 Decisions**
- 6.1 Decision A (approve for sharing): provider reviews vs Cl.7; consider effectiveness of QA (provider ensures compliance) and QC (provider & receivers check). Refs: 19650-1 12.3; 19650-2 5.6.3; 19650-3 5.6.3.
- 6.2 Decision B (authorize & accept for publication): receiver reviews vs Cl.7 → reject or authorize/accept (can be 2 steps: lead authorization + appointing party acceptance). Consider QC/QA before sharing and QC after.
- 6.3 Decision criteria: reviewer endorses if Cl.7 met else raises issues; ALL criteria to EACH container (except 6.4). Sources (Fig.3): information standard, shared resources, methods & procedures, EIR. Criteria can derive from ISO/TS 12911, ISO 29481-1, EN 17412-1. Structured info supports automated compliance checking.
- 6.4 Exceptions (may skip shared state/review if not subject to revision, provided quality, naming & metadata checked): electronic representations of physical evidence (admin, certificates, acceptance docs); direct process monitoring signals (after filters/triggers tested); photographs, scans, video.

**Cl.7 Review criteria ("7 Cs")**
- 7.1 **CDE** — naming & metadata correctly applied; metadata for workflow and content; security/handling not breached (visibility). Multi-CDE: naming/metadata retained, legal archive maintained.
- 7.2 **Conformance** — against chosen exchange schema & data format (e.g., IFC ISO 16739-1 schema, ISO 10303-21 STEP physical file).
- 7.3 **Continuity** — vs other containers, previous versions, status changes, stages/trigger events, phases — regarding geospatial co-location (geo/site/asset location), calendar coordination, entity naming (process, site, facility, storey/region, types, systems, zones, packages, method statements; spaces, components, tasks; attributes, properties, materials, profiles). Purpose: only real changes detected.
- 7.4 **Communication** — no degradation/loss from translation/conversion; consider date format/calendar, units, character sets/encoding; compare by visual inspection, reports, file size & checksums; test during mobilization.
- 7.5 **Consistency** — internal & with referenced containers: no duplication, overlaps, gaps (spatial/physical/process); attribute contradictions; gaps/overlaps with adjacent containers in federation strategy; incorrect allocation; accuracy (quantitative locational/property values, thematic classification/text). Consider intended/assigned status code.
- 7.6 **Completeness** — presence & adequacy vs LOIN in EIR (entities, relationships, properties, shape); three purposes: immediate stage/trigger event; oversight & coordination; long-term & societal (standard naming, classification, open standards). Use formalized procedures/checklists/automated rules; share checking procedures with providers. IDM, MVD, IDS help (ISO 29481-1, -3).
- 7.7 Other (informative) — functional, capacity & performance, technical standards, commercial & legal, H&S (esp. end of stage). CEN/TR 17439-1.

**Annex A — Open schemas & formats**
- A.1 schemas: IFC (ISO 16739-1; .ifc .ifcxml; spf/xml/rdf-owl), GML (ISO 19136; .gml), POSC/Caesar (ISO 15926; .spf). Others: CAFM-Connect, COBie, CFIHOS, OSCRE. Checkable via mvdXML / IDS (ISO 29481-3).
- A.2 formats: spreadsheet/office ISO 29500 (.docx .xlsx .csv), PDF ISO 19005 (PDF/A), ODF ISO/IEC 26300 (.odt .ods .odp), SQL ISO 9075-1, JPEG ISO/IEC 10918, PNG ISO/IEC 15948, ICDD ISO 21597 (.icdd multi-container). BCF = open issue exchange format (buildingSMART). ISO/TR 22299 long-term file formats.

**Structural BIM relevance**: before sharing a structural model, run Cl.7 checks — naming/metadata (7.1), IFC export validity (7.2), consistent grids/levels/element naming vs previous issue (7.3), units & no loss in IFC translation (7.4), no clashes/duplicates/gaps with arch & MEP (7.5), LOIN parameters present (7.6). Raise issues via BCF (Navisworks/Revit/ACC).
