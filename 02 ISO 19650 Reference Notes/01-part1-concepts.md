## ISO 19650-1:2018 — Concepts and principles (1st ed., 2018-12, 34 pp)
Uses "should" = recommendation (no "shall" requirements). Requirements for delivery phase are in Part 2.

**Cl.1 Scope** — concepts/principles for information management at "BIM according to the ISO 19650 series" maturity; whole life cycle; any scale (proportionate).
**Cl.2** — no normative references.

**Cl.3 Terms (key ones)**
- 3.1.1 responsibility matrix (functions × tasks/deliverables; can show accountability/consult/inform)
- 3.2.2 appointment = agreed instruction for provision of information (formal or not)
- 3.2.3 appointed party = provider of information; a *lead* appointed party per delivery team
- 3.2.4 appointing party = receiver of information from lead appointed party (client/owner/employer)
- 3.2.5 client = actor initiating project and approving brief
- 3.2.6 delivery team = lead appointed party + its appointed parties (can be assembled by appointing party)
- 3.2.7 task team = individuals assembled for a specific task
- 3.2.11 delivery phase (design, construct, commission); 3.2.12 operational phase
- 3.2.13 trigger event → results in information exchange; in delivery = ends of stages
- 3.2.14 key decision point
- 3.3.2 information requirement = what, when, how, for whom
- 3.3.3 OIR · 3.3.4 AIR (operation) · 3.3.5 PIR (delivery) · 3.3.6 EIR (per appointment)
- 3.3.8 information model = set of structured + unstructured containers; 3.3.9 AIM (operational); 3.3.10 PIM (delivery; design intent model → virtual construction model)
- 3.3.11 federation = composite model from separate containers
- 3.3.12 information container = named persistent set of info (file, sub-directory, layer, chapter…); naming per agreed convention
- 3.3.13 status code = metadata describing suitability of content
- 3.3.14 BIM = shared digital representation of a built asset … reliable basis for decisions
- 3.3.15 CDE = agreed source of information … managed process (workflow = process, solution = technology)
- 3.3.16 level of information need = extent and granularity; purpose: prevent too much info
- 3.3.18 capability (skill/knowledge) · 3.3.19 capacity (resources)

**Cl.4** — AIM/PIM structured+unstructured; physical samples managed via cross-reference (e.g., sample numbers). 4.2: maturity Stages 1–3 (Fig.1); ISO 19650 = mainly Stage 2 = "BIM according to ISO 19650" (federated model). 4.3 Table 1 — four perspectives: asset owner, asset user, project delivery/asset management (e.g., BEP), society (permits).

**Cl.5 Information requirements & models** (Fig.2 hierarchy)
- 5.1 purposes of deliverables: asset register, compliance/H&S, risk mgmt, business questions (capacity/utilization, security, renovation incl. structural load bearing, CO2e/energy/waste impacts, operations, maintenance, replacement, decommissioning). Delivery-phase requirements expressed in project stages; operational in trigger events.
- 5.2 OIR (strategic business, asset mgmt, portfolio, regulatory, policy)
- 5.3 AIR — managerial/commercial (information standard, production methods & procedures) + technical; one set per trigger event; can be sub-divided down supply chain
- 5.4 PIR — one set per key decision point; repeat clients may have generic PIR
- 5.5 EIR — managerial/commercial + technical; align with trigger events (stage ends); cascaded and augmented down supply chain; all EIR = one coherent set covering PIR
- 5.6 AIM (equipment registers, maintenance costs, ownership…) · 5.7 PIM (geometry, equipment location, construction method, schedule, cost, installed systems) — PIM archived for audit.

**Cl.6 Information delivery cycle**
- 6.1 four principles: info for decisions all life cycle; progressive specification/delivery; pass requirements to most relevant party; exchange via CDE using open standards.
- 6.2 Fig.3: A = AIM→PIM at start, B = design intent → virtual construction model, C = PIM→AIM at end. Context: ISO 55000, ISO 21500, ISO 9001 (also ISO 8000, ISO/IEC 27000, ISO 31000).
- 6.3.1 requirements issued in procurement; prospective lead responds; documented information delivery risk assessment; Fig.4, Fig.5.
- 6.3.2 key decision point (diamond) → exchange (solid circle).
- 6.3.3 verification/validation at end and start of stages; acceptance procedures agreed BEFORE exchange; second check when appointed party changes or delay between stages.
- 6.3.4 info collated from whole delivery team; update delivery plan when new parties join.
- 6.3.5 Fig.9 summary.

**Cl.7 Functions** — functions ≠ job titles; not design responsibilities; multiple functions per person allowed in small projects. 7.2 asset information management (validate & authorize into AIM; from earliest stage; succession planning). 7.3 project information management (information standard, production methods & procedures, CDE). 7.4 task information management per task team.

**Cl.8 Capability & capacity** — reviewed before appointment; 8.2 minimum: commitment to comply; collaborative/container-based experience; IT access & experience; quantity of experienced, equipped personnel. Frameworks: reduced review.

**Cl.9 Container-based collaborative working principles** a) authors control and check own info, source approved info only; b) clear requirements; c) capability review pre-appointment; d) CDE; e) conforming technologies; f) information security over whole life.

**Cl.10 Information delivery planning**
- 10.1 each plan states how/when/what/who delivers/who receives/how coordinated; part before appointment, detail at mobilization; review IM solution before technical work starts (appointment amendments, processes, capacity, skills, technology); allow for training; each container linked to ≥1 requirement; delivery is completion criterion.
- 10.2 timing in plan.
- 10.3 responsibility matrix: axes = IM functions × tasks or deliverables.
- 10.4 federation strategy (functional/spatial/geometrical views) → information container breakdown structure; each container to only one task team; updated as teams appointed; consider security when circulating. See Annex A.

**Cl.11 Collaborative production**
- 11.1 avoid issues during production (not detect later). Clash types: hard, soft (maintenance/operating space), time. Generic objects before product selection, replaced by specific.
- 11.2 level of information need per deliverable by purpose: quality, quantity, granularity; geometrical + alphanumerical metrics; minimum needed — beyond is waste; alphanumerical granularity at least as important as geometry; risk of auto-imported object data raising LOIN.
- 11.3 information quality: agree information formats, delivery formats, model structure, classification, attribute names; classification per ISO 12006-2, object info per ISO 12006-3; consider automated checking.

**Cl.12 CDE**
- 12.1 states: WIP, Shared, Published (+ Archive journal/audit trail). Transitions need approval/authorization. Metadata: revision code (e.g., IEC 82045-1) + status code; use beyond status at user's risk. End of project: required containers PIM→AIM; rest retained read-only; retention period defined in EIR. Advantages: author retains responsibility, reduced time/cost, audit trail.
- 12.2 WIP — not visible to other task teams.
- 12.3 check/review/approve — by originating task team, vs delivery plan + standards/methods.
- 12.4 Shared — visible, not editable; edits → back to WIP; "client shared" = ready for authorization.
- 12.5 review/authorize — vs information requirements for coordination, completeness, accuracy → Published, else back to WIP.
- 12.6 Published — authorized for use (construction/operation); end PIM / AIM contain only Published + Archive.
- 12.7 Archive — journal of all shared & published + audit trail.

**Cl.13 Summary** — Fig.11 overview; process restarts at every appointment; requirements cascaded, deliverables collated by lead.

**Annex A (informative)** federation strategies: A.2 simultaneous working (rail tunnel cross-section Fig.A.1; building interlocking spaces by discipline Fig.A.2–A.3: yellow arch, blue structure, green/red/purple MEP); A.3 security (prison example Fig.A.4); A.4 transmission — e.g., max container size 250 MB.
