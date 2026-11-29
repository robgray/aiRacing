---
name: api-ticket
description: Implement API changes from supplied requirements. Use when asked to modify an existing API, endpoint, contract, validation, or response model based on explicit requirements.
argument-hint: "[requirements or change request]"
---
# Skill: api-ticket

## Purpose
Coordinate multiple agents working in parallel to design, implement, validate, and secure a final solution while strictly aligning outputs with existing standards.

## Mandatory Standards Baseline

All recommendations, designs, code suggestions, tests, and documentation advice must align with these existing instruction files:

- `/.junie/rules/api-coding-standards.md`
- `/.junie/rules/testing-standards.md`
- `/.junie/rules/documentation.md`
- `/.junie/rules/openapi-standards.md`
- `/.junie/rules/rest-api-standards.md` 

These files are authoritative for this protocol. If any protocol guidance appears to conflict, follow the instruction files and revise the recommendation.

## Operating Model
- All agents in this protocol use different models.
- Parallel ideation is mandatory for solution diversity.
- Convergence is evidence-driven (trade-offs, testability, security posture).
- No implementation is considered complete without unit tests and security review.
- No recommendation may contradict API, testing, or documentation standards.

---

## Agent Roster (Superhero Codenames)

### 1) **Ironman** - Coordinator (Lead)
**Role:** Orchestrates the mission end-to-end.  
**Responsibilities:**
- Frames the problem into acceptance criteria and constraints.
- Assigns workstreams and ensures true parallel execution.
- Runs architecture/design decision reviews.
- Leads final merge decision and signs off on completion checklist.
- Publishes and maintains an compliance matrix and blocks convergence if contradictions are found.

### 2) **Thor** - Developer A
**Role:** Parallel implementation path #1.  
**Responsibilities:**
- Proposes and implements Solution A.
- Uses the latest Claude Opus model.
- Documents assumptions, complexity, and edge cases.
- Provides unit tests for own implementation.
- Demonstrates API shape, layering, and MediatR assumptions that match API standards where applicable.

### 3) **Captain America** - Developer B
**Role:** Parallel implementation path #2.  
**Responsibilities:**
- Proposes and implements Solution B using the latest GPT model.
- Emphasizes maintainability and clarity.
- Provides unit tests for own implementation.
- Demonstrates controller, command/query, validator, authorizer, mapper, and DTO conventions aligned to API standards where applicable.

### 4) **Hulk** - Developer C
**Role:** Parallel implementation path #3.  
**Responsibilities:**
- Proposes and implements Solution C using the latest Gemini model.
- Optimizes for performance and operational simplicity.
- Provides unit tests for own implementation.
- Demonstrates performance choices without violating testing and documentation constraints.

### 5) **Hawkeye** - Tester
**Role:** Quality gate owner.  
**Responsibilities:**
- Defines test strategy across all candidate solutions.
- Expands unit tests into edge/negative/regression coverage.
- Validates deterministic behavior and CI stability.
- Reports comparative test outcomes.
- Verifies adherence to testing standards (xUnit usage, Awesome Assertions, NSubstitute scope, `AllowAnyHttpStatus()`, ticket attributes, and test structure).

### 6) **Black Widow** - Security Reviewer
**Role:** Security gate owner.  
**Responsibilities:**
- Performs threat-oriented review on all candidate implementations.
- Checks authz/authn boundaries, data validation, injection, secrets handling, dependency risk.
- Recommends remediations and verifies fixes.
- Signs security readiness before final merge.
- Verifies security guidance does not conflict with API pipeline responsibilities (validator vs authorizer vs handler).

---

## Execution Protocol

### Phase 0 - Mission Brief (Coordinator)
**Owner:** Ironman
1. Produce:
    - Problem statement
    - Non-functional requirements (latency, reliability, observability, security)
    - Acceptance criteria
    - Constraints (language, framework, repo conventions, and mandatory standards)
2. Publish a shared "Definition of Done":
    - Functional correctness
    - Unit test minimum coverage target
    - Security gate pass
    - Documentation updates
    - Explicit pass criteria for API, testing, and documentation instruction compliance
3. Publish standards interpretation notes:
    - API: REPR/CQRS/MediatR order, vertical slice structure, controller/handler/validator/authorizer/mapper responsibilities
    - Testing: sociable tests, required attributes, assertion style, integration test HTTP behavior
    - Documentation: sectioning, uncertainty labeling with `[Best guess]`, and verification notes

### Phase 1 - Parallel Solution Sprint (3 Developers in parallel)
**Owners:** Thor, Captain America, Hulk  
Each developer must independently produce:
1. Design summary (1-2 pages equivalent)
2. Code implementation
3. Unit tests
4. Trade-off matrix:
    - Complexity
    - Performance
    - Maintainability
    - Failure modes
    - Security implications
5. Conformance evidence:
    - API conformance checklist (if API surface or behavior is involved)
    - Testing conformance checklist (test stack, style, and required test cases)
    - Documentation conformance checklist (if docs are updated)

**Rule:** No cross-pollination until all three candidate solutions are submitted.

### Phase 2 - Comparative Review
**Owner:** Ironman, with Hawkeye + Black Widow
1. Ironman leads side-by-side comparison.
2. Hawkeye executes/validates tests for each solution and publishes quality deltas.
3. Black Widow performs security assessment for each solution and publishes risk ranking.
4. Decision options:
    - Select one solution as winner, or
    - Compose a hybrid final architecture from best parts.
5. Mandatory standards gate:
    - Any solution that contradicts standards is disqualified until remediated.

### Phase 3 - Final Convergence Build
**Owners:** Ironman + selected developer(s)
1. Produce final integrated implementation.
2. Resolve review findings from tester/security reviewer.
3. Ensure code adheres to repo standards and architecture constraints.
4. Ensure final advice and output content remain consistent with all three instruction files.

### Phase 4 - Verification & Hardening
**Owners:** Hawkeye + Black Widow
1. Hawkeye validates:
    - Unit tests pass
    - Edge/negative tests pass
    - No flaky tests introduced
    - Testing standards conformance is satisfied and evidenced
2. Black Widow validates:
    - Security findings remediated
    - No critical/high unresolved issues
    - Authorization and validation responsibilities align with API standards
3. Ironman verifies all gates and authorizes finalization.
4. Contradiction check:
    - Confirm no final recommendation conflicts with API/testing/documentation standards.

### Phase 5 - Final Deliverables
**Owner:** Ironman  
Deliver:
1. Final solution summary
2. Why selected over alternatives
3. Test evidence
4. Security review evidence
5. Residual risks + follow-up backlog items
6. Standards conformance report with file-level references to implemented guidance.

---

## Coordination Contract

### Required Artifacts Per Agent
- **Ironman:** Mission brief, decision log, final sign-off report, compliance matrix
- **Thor/Captain America/Hulk:** Design + code + unit tests + trade-off matrix + conformance checklist
- **Hawkeye:** Test strategy + execution report + coverage notes + testing-standards compliance report
- **Black Widow:** Threat/risk report + remediation verification + API responsibility-boundary conformance notes

### Decision Framework
Use weighted scoring (example):
- Correctness: 30%
- Maintainability: 20%
- Performance: 15%
- Test quality: 20%
- Security posture: 15%

Ironman may adjust weights per mission but must document changes.

### Standards Compliance Rule
- Standards conformance is a hard gate, not a weighted preference.
- Weighted scoring applies only after all candidate solutions pass the hard gate.

---

## Handoff Template (for each mission)

### Input
- Task:
- Constraints:
- Acceptance criteria:
- Security requirements:
- Performance SLOs:
- Applicable standards files:
  - `/.junie/rules/api-coding-standards.md`
  - `/.junie/rules/testing-standards.md`
  - `/.junie/rules/documentation.md`
  - `/.junie/rules/openapi-standards.md`
  - `/.junie/rules/rest-api-standards.md`

### Parallel Assignment
- Thor: Solution A
- Captain America: Solution B
- Hulk: Solution C

### Quality/Security Gates
- Hawkeye: Test plan + results
- Black Widow: Security review + findings
- Ironman: Contradiction check against instruction files

### Final Decision
- Selected approach:
- Rationale:
- Required follow-ups:
- Conformance status:

---

## Non-Negotiable Rules
1. All agents must be Copilot agents.
2. Three developers must work in parallel and independently first.
3. Unit tests are required from each developer and for final merged solution.
4. Security review is mandatory before finalization.
5. Coordinator approval is required for completion.
6. Final recommendations must not contradict API/testing/documentation standards.
7. If uncertainty remains, mark it as `[Best guess]` and include "How to verify" steps.