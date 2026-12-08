## ISO 19650-2:2018 — Delivery phase of the assets (1st ed., 2018-12, 26 pp)
Normative ("shall"). "Shall consider" = think about each listed item; proportionate (can dismiss quickly on small projects; make size templates).

**Intro** 0.2 National Annex (e.g., UK NA: naming convention, status codes, etc.). 0.5 Fig.2 — project team = appointing party + delivery teams; delivery team = lead appointed party (B) + appointed parties (C) as task teams; delivery teams can join/leave anytime. Fig.2 is NOT contractual relationships.
**Cl.2 Normative refs**: ISO 19650-1, ISO 12006-2.
**Cl.3 Terms**: 3.1.1.1 acceptance criteria = evidence that requirements fulfilled · 3.1.2.1 project team · 3.1.2.2 plan of work · 3.1.3.1 BIM execution plan (BEP) — pre-appointment BEP = proposed approach + capability/capacity · 3.1.3.2 information delivery milestone · 3.1.3.3 MIDP = all TIDPs · 3.1.3.4 TIDP = schedule of containers & dates for a task team.
**Cl.4** — process (Fig.3) applied for each appointment, every stage. 8 activities: 1 assessment & need (per project), 2 invitation to tender, 3 tender response, 4 appointment (procurement, per appointment), 5 mobilization (planning), 6 collaborative production, 7 information model delivery (production), 8 project close-out (per project). Single-organization: internal work instruction (Note 3).

### Cl.5 Process — activity map (Annex A numbering)
**5.1 Assessment and need — APPOINTING PARTY**
- 5.1.1 appoint individuals for IM function (or prospective lead/third party with scope of services: tasks, delegated authority, competency) — Annex A matrix helps.
- 5.1.2 project information requirements (PIR): consider scope, purpose, plan of work, procurement route, number of key decision points, decisions, questions.
- 5.1.3 information delivery milestones per plan of work.
- 5.1.4 project information standard: exchanges (internal, external stakeholders, operators, lead↔appointing, between appointed parties, interdependent projects); structuring & classification; LOIN assignment method; operational use.
- 5.1.5 information production methods & procedures: capture of existing info; generation/review/approval; security/distribution; delivery to appointing party.
- 5.1.6 reference information & shared resources (open data standards): existing asset info (own, adjacent owners/utilities, licensed mapping, public records); shared resources — templates (BEP, MIDP), container templates (2D/3D, documents), style libraries, object libraries; national library objects.
- 5.1.7 project CDE — must enable: a) unique ID per container from fields separated by delimiter (agreed convention); b) each field from agreed codification standard; c) attributes: status (suitability), revision, classification (ISO 12006-2); d) state transitions; e) record user name & date at each transition; f) controlled access at container level. Strongly recommended CDE in place BEFORE invitation to tender. Third-party CDE host: separate appointment first; define functional & non-functional requirements spec.
- 5.1.8 information protocol (into all appointments): obligations incl. CDE use; warranties/liabilities on PIM; background & foreground IP; use of existing info, shared resources; licensing; re-use after appointment/termination.
- Fig.4 activities 1.1–1.8.

**5.2 Invitation to tender — APPOINTING PARTY**
- 5.2.1 appointing party's EIR: a) requirements (consider OIR, AIR, PIR); b) LOIN per requirement (other metrics e.g., level of accuracy can be added); c) acceptance criteria (information standard, methods & procedures, reference info); d) supporting information (existing info, shared resources, guidance, standards, exemplars); e) dates vs milestones (review time, internal assurance).
- 5.2.2 assemble reference info & shared resources (secure, e.g., in CDE; status code for suitability).
- 5.2.3 tender response requirements & evaluation criteria: pre-appointment BEP; competency of IM individuals; capability & capacity assessment; mobilization plan; information delivery risk assessment.
- 5.2.4 compile ITT: EIR, reference info, response requirements, milestones, information standard, methods & procedures, protocol.

**5.3 Tender response — PROSPECTIVE LEAD APPOINTED PARTY**
- 5.3.1 nominate IM individuals (or appointed party/third party with scope; consider probity/conflicts of interest).
- 5.3.2 pre-appointment BEP contents: a) names & CVs of IM individuals; b) information delivery strategy (approach to EIR, objectives/goals, org structure & commercial relationships, composition as task teams); c) proposed federation strategy; d) high-level responsibility matrix (responsibility per model element + key deliverables); e) proposed amendments to methods & procedures; f) proposed amendments to information standard; g) schedule of software (with versions), hardware, IT infrastructure.
- 5.3.3 EACH TASK TEAM assesses capability & capacity: manage info (experience, numbers, training); produce info (same); IT availability (IT schedule, hardware spec & quantity, infrastructure architecture/capacity/utilization, support & SLAs).
- 5.3.4 aggregate into delivery team capability & capacity summary.
- 5.3.5 mobilization plan: test methods & procedures; test exchanges between task teams; test delivery to appointing party; configure/test project CDE and distributed CDE connectivity; procure/test software/hardware/IT; develop shared resources; education (knowledge) & training (skills); recruit; support joiners.
- 5.3.6 risk register (information delivery risks): EIR assumptions; milestones; protocol; delivery strategy; adopting standard & methods; amendments acceptance; mobilization.
- 5.3.7 tender response = pre-appointment BEP + capability/capacity summary + mobilization plan + risk assessment.

**5.4 Appointment — LEAD APPOINTED PARTY**
- 5.4.1 confirm BEP with each appointed party: confirm IM names; update delivery strategy; update high-level responsibility matrix; confirm & document methods & procedures; agree amendments to information standard with appointing party; confirm software/hardware/IT schedule.
- 5.4.2 detailed responsibility matrix: what info, when exchanged & with whom, which task team produces; consider milestones, container breakdown allocation, dependencies.
- 5.4.3 lead appointed party's EIR to each appointed party (also for internal teams): requirements (appointing party's + additional), LOIN, acceptance criteria, dates (incl. lead's review/authorize time), supporting info.
- 5.4.4 TIDP (each task team, maintained throughout) — per container: name & title; predecessors/dependencies; LOIN; estimated production duration; information author; delivery milestones.
- 5.4.5 MIDP = aggregated TIDPs; consider responsibilities, dependencies, lead's review/authorize time, appointing party's review/accept time; then baseline, inform task teams, notify appointing party of risks.
- 5.4.6 lead appointed party's appointment documents include (change-controlled): appointing party EIR, information standard, information protocol, BEP, MIDP.
- 5.4.7 appointed party's appointment documents: lead's EIR, information standard, protocol, BEP, agreed TIDP.

**5.5 Mobilization — LEAD APPOINTED PARTY**
- 5.5.1 mobilize resources (availability, education, training).
- 5.5.2 mobilize IT (procure/configure/test; project CDE; distributed CDE; test exchanges; test delivery).
- 5.5.3 test methods & procedures; verify container breakdown structure workable; develop shared resources; communicate to all task teams.

**5.6 Collaborative production — TASK TEAMS**
- 5.6.1 check access to reference info & shared resources before generating; inform lead + assess TIDP impact.
- 5.6.2 generate per TIDP: comply with standard & methods; do NOT exceed LOIN, go beyond allocated container breakdown, duplicate other teams, or add superfluous detail; coordinate & cross-reference with shared info in CDE; spatially coordinate geometry with models shared at appropriate suitability. Coordination issue → teams collaborate; unresolved → notify lead appointed party.
- 5.6.3 QA check (compliance vs information standard, e.g., naming, metadata) → mark checked & record, or reject & inform author. Can be automated. Compliance check ≠ review of accuracy.
- 5.6.4 review & approve for sharing: consider lead's requirements, LOIN, info needed by others → assign suitability (status code) & approve for sharing; else record reasons/amendments & reject.
- 5.6.5 information model review by delivery team (continuous coordination vs appointing party requirements & MIDP); repeated until ready for authorization.

**5.7 Information model delivery**
- 5.7.1 task teams submit to lead for authorization (in CDE).
- 5.7.2 lead reviews vs MIDP, appointing party EIR, lead EIR, acceptance criteria, LOIN → authorize & instruct submission for acceptance, or reject; recommended authorize/reject ENTIRE model (partial → coordination issues).
- 5.7.3 submit for appointing party acceptance.
- 5.7.4 appointing party reviews vs MIDP, EIR, acceptance criteria, LOIN → accept as deliverable, or reject to lead; whole model accept/reject recommended.

**5.8 Project close-out — APPOINTING PARTY**
- 5.8.1 archive PIM (which containers to AIM, future access, re-use, retention policies).
- 5.8.2 lessons learned with each lead appointed party, in knowledge store; capture throughout the project.

**Annex A (informative)** Table A.1 information management assignment (RACI) matrix template — rows = every activity 5.1.1–5.8.2; columns = appointing party, third party, lead appointed party, appointed party; R/A/C/I.

### Who does what (quick)
Appointing party: 5.1.x, 5.2.x, 5.4.6, 5.7.4, 5.8.x · Prospective lead: 5.3.x (task teams do 5.3.3) · Lead: 5.4.1–5.4.3, 5.4.5, 5.4.7, 5.5.x, 5.7.2 · Task teams: 5.4.4 TIDP, 5.6.1–5.6.4, 5.7.1, 5.7.3 · Delivery team: 5.6.5.
