# ISO 19650 — Study reference & index (Structural BIM Specialist project)
Built from Ahmed's uploaded set (ISO_19650.rar): ISO 19650-1:2018, -2:2018, -3:2020, -4:2022, -5:2020, -6:2025 + UK BIM Framework Guidance Parts A–F (2020–2021). One doc per source in this folder. Notes paraphrase the sources with clause numbers; for exact wording, open the original PDF (upload the PDFs to the project knowledge so they can be searched).

## How to answer from this reference
1. Find the clause in the quick-lookup below or in the part's doc.
2. Quote clause number + part + edition. Distinguish ISO requirement ("shall", Parts 2/3/4/5/6) from recommendation ("should", Part 1) and from UK guidance (not normative).
3. If the topic is UK National Annex detail (container naming fields, status/revision code tables), note the NA itself is NOT in the uploaded set — only quoted via Guidance C/E/F. Projects outside the UK (KSA/UAE) usually define their own codes in the project information standard / BEP — check the project's EIR/BEP first.

## Documents
| Doc | Covers |
|---|---|
| 01-part1-concepts.md | Terms, OIR/AIR/PIR/EIR, AIM/PIM, delivery cycle, functions, LOIN, CDE states, federation (Annex A) |
| 02-part2-delivery.md | The 8-activity delivery process 5.1–5.8 clause by clause, BEP/TIDP/MIDP contents, who does what |
| 03-part3-operation.md | Operational phase, trigger events, AIM aggregation, branches M/N/P, AIM content examples |
| 04-part4-exchange.md | Exchange process, Decision A/B, review criteria 7.1–7.6, open formats |
| 05-part5-security.md | Sensitivity assessment, triage ST1–ST4, security strategy, SMP, breach plan, appointments |
| 06-part6-health-safety.md | H&S schema (context/risk/incident/treatment), IDs, risk metrics, IFC Pset_Risk |
| 07-guidance-A-function.md | IM function, accountability vs responsibility, resources table & map |
| 08-guidance-B-open-data.md | Open data, IFC/IDM/MVD/BCF/bSDD mapped to 19650-2 clauses |
| 09-guidance-C-cde.md | CDE workflow, metadata, Uniclass, revision P01.01/C01, status codes S0–S7/A/B/CR, worked example |
| 10-guidance-D-requirements.md | Writing OIR/AIR/PIR/EIR, four facets, LOIN (EN 17412-1), worked examples incl. lifting EIR |
| 11-guidance-E-tender.md | Information protocol, information standard, BEP |
| 12-guidance-F-delivery-planning.md | Responsibility matrices, TIDP, MIDP, structural information release schedule example |

## Quick lookup (topic → where)
- Definitions (appointing/lead/appointed party, task team, container, federation, CDE, LOIN, status code): **19650-1 Cl.3**; BEP/MIDP/TIDP/acceptance criteria: **19650-2 3.1**; AM/FM: **19650-3 3.1**; provider/receiver/reviewer (reviewer can be AI/rules engine): **19650-4 3.2**; security terms: **19650-5 Cl.3**; hazard/risk treatment: **19650-6 Cl.3**.
- Hierarchy OIR→AIR / PIR→EIR: **19650-1 5.1–5.7, Fig.2**; how to write them: **Guidance D §1**.
- CDE states WIP/Shared/Published/Archive & transitions: **19650-1 12.1–12.7**; CDE must-haves (unique ID, status, revision, classification ISO 12006-2, transitions, user+date log, container-level access): **19650-2 5.1.7**; ops CDE adds time in journal: **19650-3 5.1.9**.
- Status codes S0, S1–S4, S6, S7, A/An, B/Bn, CR and revision P01.01 → C01: **Guidance C §5–6** (from UK NA Table NA.1 / NA.4.3).
- Level of information need: **19650-1 11.2**, **19650-2 5.1.4 c, 5.2.1 b, 5.4.3 b, 5.4.4**; framework detail **Guidance D §2** (BS EN 17412-1); don't exceed it: **19650-2 5.6.2 b**.
- Federation strategy & container breakdown: **19650-1 10.4 + Annex A** (250 MB example); in BEP: **19650-2 5.3.2 c**.
- Responsibility matrix: **19650-1 10.3**; high-level **19650-2 5.3.2 d**; detailed **5.4.2**; vs Annex A assignment (RACI) matrix — different: **Guidance F 3.5.1**.
- Pre-appointment BEP contents a–g: **19650-2 5.3.2**; confirmed BEP: **5.4.1**; practical: **Guidance E §4**.
- TIDP fields (name/title, dependencies, LOIN, duration, author, milestones): **19650-2 5.4.4**; MIDP: **5.4.5**; how-to: **Guidance F §4**.
- Appointment documents: lead **19650-2 5.4.6** (EIR, info standard, protocol, BEP, MIDP); appointed **5.4.7** (lead EIR, standard, protocol, BEP, TIDP).
- Mobilization (resources, IT, test methods): **19650-2 5.5**; ops readiness: **19650-3 5.5.4**.
- Generate info / don't exceed LOIN / spatial coordination / clash escalation: **19650-2 5.6.2**; QA check (≠ review): **5.6.3**; review & approve for sharing (assign suitability): **5.6.4**; model review: **5.6.5**.
- Authorization by lead (whole model) **19650-2 5.7.2**; acceptance by client **5.7.4**; archive & lessons learned **5.8**.
- Clash types hard/soft/time: **19650-1 11.1**.
- Exchange checks (CDE metadata, schema conformance, continuity, no data loss, consistency/no clashes/gaps, completeness vs LOIN): **19650-4 7.1–7.6**; exceptions (photos, scans, certificates): **6.4**; open formats: **Annex A**; BCF for issues: **5.4.3**.
- Information protocol: **19650-2 5.1.8**; incorporation clause & Appointor/Appointee: **Guidance E §1**.
- Information standard contents: **19650-2 5.1.4**; **Guidance E §2**.
- Security triage & sensitive assets (crowded places, critical infrastructure, airports): **19650-5 4.3, 4.7**; SMP contents **7.1.3**; sharing with authorities (redact, non-interactive PDF): **Annex C.2**.
- H&S risk IDs (PR101-AAA-0003-Risk), schema, treatment categories, 5-level risk scale, IFC Pset_Risk: **19650-6 4.3–4.4, Annexes B–D**; structural topics (temporary works, structural safety, lifting): **19650-6 5.4.3 NOTE**.

## Structural BIM engineer — what applies to me (as appointed party / task team)
- Read the EIR (lead's EIR to us, 19650-2 5.4.3), project information standard (naming, codes, LOIN, classification) and methods & procedures before modelling (5.6.1).
- Contribute to tender: task team capability & capacity assessment (5.3.3) — people, training, IT (Revit/ETABS versions, hardware).
- Produce/maintain our **TIDP** (5.4.4) — e.g., structural GA models, RC/steel drawings, rebar schedules, IFC exports, each with dependencies (arch grids/levels), LOIN, duration, author, milestone/status (S1/S3/S4/S6 → A).
- During production (5.6.2): model only to required LOIN, only our allocated containers (federation strategy), no duplication of others' elements, coordinate with shared models of appropriate suitability; resolve clashes with other task teams, escalate unresolved to lead.
- Before sharing: QA check (naming/metadata vs standard, 5.6.3) then technical review + assign status (5.6.4). Use 19650-4 Cl.7 as checklist (IFC validity, units, continuity of IDs/levels/grids, no gaps/overlaps, required parameters filled).
- Exports (IFC, PDF) get their own container IDs, updated with the native model (Guidance C §7).
- Coordination models may remain preliminary (P revisions); drawings/schedules issued for construction must be Published (A status, C revision) (Guidance C 5.3, 6.1).
- Issues via BCF (19650-4 5.4.3; Guidance B).
- Sensitive assets (airports, stadia, malls): follow security management plan & need-to-know access; don't publish model images without approval (19650-5 7.2, Annex C.4).
- Designer H&S: record structural risks (temporary works, erection sequence, lifting, unintended collapse) in the H&S register / Pset_Risk (19650-6).
