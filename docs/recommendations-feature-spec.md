# Client Recommendations: models, flow, screens and ordered feature list

Prepared Dec 7, 2026 (CT) for Jeffrey Palermo, Clear Measure. Taken from the reviewed and applied sandbox build "Recommendations - Jeffrey" (as built Dec 4, 2026). It describes the domain only and names no technology.

---

## 1. Purpose

Clear Measure assesses each contract client and gives them a set of recommendations, picked from a shared library. The app tracks every recommendation from draft through the client's decision and implementation, so hundreds of clients stay reportable and nothing goes stale unnoticed. It is a guided workflow, not a record editor. A Closed Won opportunity starts an assessment, the assessment produces recommendations, and every link between them is filled in automatically. Nobody links records by hand.

---

## 2. Domain model

Conventions:
- **Req** means required.
- **Auto** means the system sets the value and users never type it. Only the Administrator can override an Auto value.
- **Inherited** means the value is copied down the hierarchy and kept in sync.

### 2.1 User
| Field | Type | Req | Notes |
|---|---|---|---|
| Name | text | yes | |
| Profile | choice: Administrator, Standard, Sales, Project Managers, Non-Sales | yes | See section 6.6 |
| Manager | link to User | no | The role hierarchy. Managers can edit their reports' records |
| Active | yes/no | yes | |

### 2.2 Account (the client)
These are the fields the app needs. Accounts carry many sales fields that this feature doesn't touch.

| Field | Type | Req | Notes |
|---|---|---|---|
| Account Name | text | yes | |
| Account Stage | choice | yes | Only **A40-Client** counts as a contract client. Other stages seen in the data: A20-Sales Pre-Qualified, A30-Sales Qualified, A50-Former Client, A80-Partners (and more) |
| Client Success Manager | link to User | no | The default owner of the client's recommendations. Editable |
| Recommendation Health | choice: Green, Amber, Red | Auto | Set by the daily job (F10) |
| Current Recommendations | whole number | Auto | Count where Current = yes and Stage is not Draft |
| Open Recommendations | whole number | Auto | Count where Current = yes and Stage is Recommended, Accepted, In Progress or Blocked |
| Accepted Recommendations | whole number | Auto | Count where Current = yes and Stage is Accepted, In Progress, Blocked, Completed or Abandoned |
| Completed Recommendations | whole number | Auto | Count where Current = yes and Stage = Completed |
| Blocked Recommendations | whole number | Auto | Set by the daily job |
| Overdue Recommendations | whole number | Auto | Set by the daily job |
| Stale Recommendations | whole number | Auto | Set by the daily job |
| Last Assessment Date | date | Auto | The latest Assessment Date on the account |
| Recommendations Refreshed | date and time | Auto | When the daily job last ran for this account |

The four counts (Current, Open, Accepted, Completed) are live. Blocked, Overdue, Stale and Health are refreshed daily. The design also asks for "Accepted %" (Accepted ÷ Current) and "Completed %", calculated for display.

### 2.3 Opportunity (Deal)
Sales owns this record. The app reads it and creates only implementation opportunities.

| Field | Type | Req | Notes |
|---|---|---|---|
| Deal Name | text | yes | |
| Account | link to Account | yes | |
| Stage | choice | yes | **Closed Won** and **Closed Won (Green)** both count as closed-won. **Proposal/Price Quote** is the stage given to implementation opportunities the app creates |
| Closing Date | date | yes | |
| Amount | money | no | |
| Owner | link to User | yes | |
| Assigned CM Project Owner | link to User | no | When set, it becomes the assessment owner |
| Description | long text | no | |

### 2.4 Recommendation Library item
| Field | Type | Req | Notes |
|---|---|---|---|
| Library Item Name | text | yes | The standard title |
| Library ID | text, unique | yes | Coded by pillar: P1-001, P2-004 and so on |
| Pillar | choice: Pillar 1, Pillar 2, Pillar 3, Pillar 4, Pillar 5 | yes | **Placeholders.** Real names are pending |
| Default Priority | choice: High, Medium, Low | no | Medium is used when it's empty |
| Active | yes/no | no | Only active items can be picked. Retired items stay for history |
| Standard Description | long text | no | The standard wording, copied into each recommendation |
| Record Owner | link to User | yes | |
| Open Recommendations | whole number | Auto | Current, Stage is Recommended, Accepted, In Progress or Blocked |
| Awaiting Decision | whole number | Auto | Current, Stage = Recommended |
| Accepted Current | whole number | Auto | Current, Stage is Accepted, In Progress, Blocked, Completed or Abandoned |
| Completed Current | whole number | Auto | Current, Stage = Completed |

These were removed as unused: Version (always 1), Library Owner (it duplicated Record Owner), and Record Image.

### 2.5 Assessment
| Field | Type | Req | Notes |
|---|---|---|---|
| Assessment Name | text | yes | Auto-filled as "*Client* *Type* *yyyy-MM*" (for example "Bluebonnet Freight Systems Initial 2025-11") and editable |
| Assessment Status | choice: Planned, In Progress, Delivered | yes | Changes only through the Assessment process (section 3.1). Starts at Planned |
| Account | link to Account | Auto, Inherited | Always the Origin Deal's account. Must be A40-Client |
| Origin Deal | link to Opportunity | yes | The Closed Won opportunity that bought this assessment. Only closed-won deals qualify |
| Assessment Date | date | yes once started | Asked at "Start assessment". Filled with today on delivery if it's still empty |
| Assessment Owner | link to User | yes | Defaults to the deal's Assigned CM Project Owner, otherwise the deal owner |
| Assessment Type | choice: Initial, Reassessment, Other | Auto | Initial if the account has no earlier assessment, otherwise Reassessment |
| Previous Assessment | link to Assessment | Auto | The account's latest earlier assessment |
| Recommendation Count | whole number | Auto | The number of recommendations on this assessment |
| Library Picks | many-to-many with Library item (active only) | no | Ticking items creates Draft recommendations (F3). Hidden once Delivered |
| Notes | list of Note | | Replaces the old Assessment Notes field |
| Attachments | list of files | | Replaces the old Source File field, such as the original spreadsheet |

These were removed as unused: Assessed By (it duplicated the owner), Source File, Assessment Notes, and Record Image.

### 2.6 Library Pick (link between an Assessment and a Library item)
| Field | Type | Req | Notes |
|---|---|---|---|
| Assessment | link to Assessment | yes | |
| Library Item | link to Library item | yes | One pick per item per assessment |

### 2.7 Client Recommendation
| Field | Type | Req | Notes |
|---|---|---|---|
| Recommendation Number | auto number "REC-n" | Auto | |
| Recommendation Title | text | yes | Inherited from the library item, if there is one. Typed only for a custom item |
| Stage | choice: Draft, Recommended, Accepted, In Progress, Blocked, Completed, Rejected, Abandoned | yes | Defaults to Draft. Changes only through guided actions (section 3.2) |
| Assessment | link to Assessment | yes | A recommendation exists because of an assessment. Pre-filled, never typed |
| Account | link to Account | Auto, Inherited | Always the Assessment's account |
| Origin Deal | link to Opportunity | Auto, Inherited | Always the Assessment's Origin Deal |
| Library Item | link to Library item | Auto | Empty for custom items |
| Pillar | choice (same as the library) | yes | Inherited from the library item, typed only for custom items |
| Priority | choice: High, Medium, Low | no | Pre-filled from Default Priority, otherwise Medium. Editable |
| Recommendation Owner | link to User | yes | Set at creation to the account's Client Success Manager, otherwise the Assessment Owner. Editable |
| Recommendation Description | long text | no | Pre-filled from Standard Description. Editable (the section heading reads "What we recommend") |
| Date Recommended | date | Auto | |
| Decision Date | date | Auto | |
| Rejection Reason | long text | yes when Rejected | Shown only when Rejected. Sample values: "Budget not approved this year", "Team capacity" |
| Implementation Owner | choice: Client In-House, Clear Measure | yes when Accepted | |
| Target Date | date | yes when Accepted | |
| Completed Date | date | Auto | |
| Implementation Deal | link to Opportunity | Auto | Filled only by "Propose Clear Measure implementation" (F8). Shown only when the Implementation Owner is Clear Measure |
| Days In Status | whole number | Auto | Whole days since Last Status Change, recalculated continuously |
| Next Review Date | date | no | Editable. Snooze sets it |
| Snoozed Until | date | Auto | Set only by Snooze (F7) |
| Stale Reason | text | Auto | Set by the daily job, for example "In Progress 34 days", "Blocked 15 days", "No decision 52 days", "Review date passed" or "Client departed 2026-12-04" |
| Current | yes/no | Auto | Defaults to yes. Set to no when the record is superseded or the client departs |
| Superseded By | link to Client Recommendation | Auto | The newer record from a reassessment |
| Last Status Change | date and time | Auto | |
| Notes | list of Note | | Replaces the old Recommendation Notes and Implementation Notes fields |
| Follow-up tasks | list of Task | | |

These were removed: Recommendation Notes (its 36 values were moved into Notes), Implementation Notes (always empty), and Record Image. The old **Implementation Status** field (Not Started, In Progress, Blocked, Completed, Abandoned) was merged into Stage. Don't build it.

### 2.8 Note
| Field | Type | Req | Notes |
|---|---|---|---|
| Parent | an Assessment or a Client Recommendation | yes | |
| Text | long text | yes | Required with the Blocked, Abandon and Reopen actions |
| Author, Created | User, date and time | Auto | |

### 2.9 Task (follow-up)
| Field | Type | Req | Notes |
|---|---|---|---|
| Subject | text | yes | "Review recommendation: *Title*" |
| Due Date | date | yes | The creation day + 3 days |
| Owner | link to User | yes | The Recommendation Owner |
| Related Recommendation | link to Client Recommendation | yes | |
| Description | text | no | The Stale Reason |
| Status | open or closed | yes | |

No notification email is sent when the daily job creates a task.

### 2.10 Relationships

```mermaid
erDiagram
    USER ||--o{ ACCOUNT : "is Client Success Manager of"
    ACCOUNT ||--o{ OPPORTUNITY : has
    OPPORTUNITY ||--o| ASSESSMENT : "Origin Deal of (one per deal)"
    ACCOUNT ||--o{ ASSESSMENT : "inherited"
    ASSESSMENT |o--o{ ASSESSMENT : "Previous Assessment"
    ASSESSMENT ||--o{ LIBRARY_PICK : picks
    LIBRARY_ITEM ||--o{ LIBRARY_PICK : "picked in"
    ASSESSMENT ||--o{ RECOMMENDATION : produces
    LIBRARY_ITEM |o--o{ RECOMMENDATION : "source of"
    ACCOUNT ||--o{ RECOMMENDATION : "inherited"
    OPPORTUNITY ||--o{ RECOMMENDATION : "Origin Deal (inherited)"
    RECOMMENDATION |o--o| OPPORTUNITY : "Implementation Deal (created by F8)"
    RECOMMENDATION |o--o| RECOMMENDATION : "Superseded By"
    RECOMMENDATION ||--o{ TASK : "follow-up"
    RECOMMENDATION ||--o{ NOTE : has
    ASSESSMENT ||--o{ NOTE : has
    USER ||--o{ RECOMMENDATION : owns
    USER ||--o{ ASSESSMENT : owns
```

The same relationships in words:
- An Account has many Opportunities.
- A Closed Won Opportunity has at most one Assessment, linked through its Origin Deal.
- An Account has many Assessments. The link is inherited from the Origin Deal.
- An Assessment can point to the Previous Assessment on the same account.
- An Assessment has many Library Picks, and each pick points to one Library item.
- An Assessment has many Client Recommendations.
- A Client Recommendation points to at most one Library item. Custom items have none.
- A Client Recommendation's Account and Origin Deal always equal its Assessment's.
- A Client Recommendation can point to one Implementation Deal, which F8 creates on the same account.
- A Client Recommendation can be Superseded By a newer Client Recommendation for the same client and library item.
- A Client Recommendation has many Notes and follow-up Tasks.
- Each client has at most one **Current** recommendation per library item.

---

## 3. Status lifecycles

### 3.1 Assessment process (field: Assessment Status)
| Action | From | To | Who | Asks for | After |
|---|---|---|---|---|---|
| (created by Start assessment, F1) | none | Planned | anyone | nothing | Name, Account, Origin Deal, Type, Previous and Owner are filled |
| Start assessment | Planned | In Progress | Assessment Owner | Assessment Date (required) | |
| Deliver to client | In Progress | Delivered | Assessment Owner | nothing (optional message) | **Allowed only when Recommendation Count ≥ 1.** Runs F5: every Draft becomes Recommended |
| Reopen | Delivered | In Progress | **Administrator only** | Note (required) | Library Picks reappear, so new picks can be added and delivered |

```mermaid
stateDiagram-v2
    [*] --> Planned : Start assessment on a Closed Won deal (F1)
    Planned --> InProgress : Start assessment (Assessment Date)
    InProgress --> Delivered : Deliver to client (needs 1+ recommendation, runs F5)
    Delivered --> InProgress : Reopen (Administrator, note)
    Delivered --> [*]
    InProgress : In Progress
```

### 3.2 Recommendation lifecycle (field: Stage)
Draft sits outside the guided lifecycle. Drafts belong to their assessment and move only when the assessment is delivered. The guided actions apply only to records where **Current = yes and Stage is not Draft**. Superseded records (Current = no) are read-only history.

| Action | From | To | Who | Asks for (only these) |
|---|---|---|---|---|
| (Deliver to client on the assessment, F5) | Draft | Recommended | system | nothing. Date Recommended = today |
| Client accepts | Recommended | Accepted | owner | Implementation Owner (required), Target Date (required) |
| Client declines | Recommended | Rejected | owner | Rejection Reason (required) |
| Reopen | Rejected | Recommended | owner | Note (required) |
| Start work | Accepted | In Progress | owner | Target Date (pre-filled) |
| Blocked | In Progress | Blocked | owner | Note (required) |
| Unblock | Blocked | In Progress | owner | nothing |
| Complete | In Progress | Completed | owner | nothing |
| Abandon | Accepted, In Progress, Blocked | Abandoned | owner | Note (required) |

These are not stage changes but are available while a record is open:
- **Propose Clear Measure implementation** (F8). Shown when the Implementation Owner is Clear Measure and Stage is Accepted, In Progress or Blocked.
- **Snooze 30 days** (F7).

The end states are Completed and Abandoned. Rejected can be reopened. "Open" always means Recommended, Accepted, In Progress or Blocked.

```mermaid
stateDiagram-v2
    [*] --> Draft : picked from library (F3) or custom item (F4)
    Draft --> Recommended : assessment delivered (F5)
    Recommended --> Accepted : Client accepts (Implementation Owner, Target Date)
    Recommended --> Rejected : Client declines (Rejection Reason)
    Rejected --> Recommended : Reopen (note)
    Accepted --> InProgress : Start work
    InProgress --> Blocked : Blocked (note)
    Blocked --> InProgress : Unblock
    InProgress --> Completed : Complete
    Accepted --> Abandoned : Abandon (note)
    InProgress --> Abandoned : Abandon (note)
    Blocked --> Abandoned : Abandon (note)
    Completed --> [*]
    Abandoned --> [*]
    InProgress : In Progress
```

### 3.3 Current flag (applies to any Stage)
| Event | Current | Superseded By | Stale Reason |
|---|---|---|---|
| Record created | yes | empty | empty |
| A reassessment picks the same library item for the same client (F3) | **no** on the older record | the new record | unchanged |
| The client leaves A40-Client (client departure rule) | **no** on every current record | unchanged | "Client departed *yyyy-MM-dd*" |

---

## 4. End-to-end process flow

```mermaid
flowchart TD
    A[Sales moves Opportunity to Closed Won] --> B[User clicks Start assessment on the opportunity]
    B -->|F1: one per deal| C[Assessment: Planned<br/>Account, Origin Deal, Type, Previous, Owner filled]
    C --> D[Start assessment: enter Assessment Date<br/>Status In Progress]
    D --> E[Tick items in Library Picks]
    E -->|F3| F[One Draft recommendation per new pick<br/>everything inherited, owner = CSM]
    D --> G[Add custom item: Title, Pillar, Priority, Description]
    G -->|F4| F
    F --> H{At least one recommendation?}
    H -->|yes| I[Deliver to client<br/>Status Delivered]
    I -->|F5| J[Every Draft becomes Recommended<br/>Date Recommended = today]
    J --> K{Client decision}
    K -->|Client accepts| L[Accepted<br/>Implementation Owner + Target Date]
    K -->|Client declines| M[Rejected<br/>Rejection Reason]
    M -->|Reopen| J
    L -->|Implementation Owner = Clear Measure| N[Propose Clear Measure implementation<br/>F8 creates follow-on opportunity]
    L --> O[Start work: In Progress]
    O <--> P[Blocked / Unblock]
    O --> Q[Completed]
    L & O & P --> R[Abandoned]
    S[Daily 6:00 AM CT: F10] -.-> T[Stale Reason, follow-up Tasks,<br/>account Blocked/Overdue/Stale/Health]
    T -.-> U[Needs review queue: Snooze 30 days F7 or act]
    V[Next Closed Won deal for the same client] --> W[Start assessment: Reassessment]
    W -->|F3 on re-picked items| X[Older current record: Current = no,<br/>Superseded By = new record]
```

Steps:
1. **The deal closes.** Sales moves an opportunity to Closed Won or Closed Won (Green). This is the normal sales process, unchanged.
2. **Start the assessment.** The user clicks **Start assessment** on the opportunity, and F1 creates the Assessment (Planned). Account, Origin Deal, Type, Previous Assessment, Owner and Name are filled in automatically. If one already exists, the user is pointed to it. A non-closed deal or a deal with no account is refused with a message.
3. **Run it.** On the assessment, **Start assessment** asks only for the Assessment Date, and the status becomes In Progress.
4. **Pick recommendations.** The user ticks library items (active only, grouped by pillar) under **Pick from library**. F3 creates one Draft recommendation per new pick, with everything inherited. Picking the same item again creates nothing new. On a reassessment, the client's earlier current record for that item is superseded.
5. **Custom item (optional).** The user adds a recommendation that isn't in the library by entering only Title, Pillar, Priority and Description. F4 fills in the rest.
6. **Deliver.** **Deliver to client** is allowed once there is at least one recommendation. F5 moves every Draft to Recommended and stamps Date Recommended. The Pick from library section hides.
7. **Record the client's decision.** On each recommendation, the user chooses **Client accepts** (asks for Implementation Owner and Target Date) or **Client declines** (asks for Rejection Reason). Decision Date is stamped.
8. **Implement and track.** The actions are Start work, Blocked (note), Unblock, Complete and Abandon (note). Every move stamps Last Status Change and resets Days In Status. Completing a recommendation stamps Completed Date.
9. **Clear Measure delivers.** When the Implementation Owner is Clear Measure, **Propose Clear Measure implementation** creates a follow-on opportunity on the same account and links it as the Implementation Deal.
10. **Daily review.** At 6:00 AM CT, F10 flags stale items, creates follow-up tasks for newly stale items, and refreshes each client's Blocked, Overdue, Stale and Health values. Owners work the **Needs review** queue: they act on an item or **Snooze 30 days**.
11. **Reassess.** The client's next Closed Won assessment deal starts a Reassessment linked to the previous one. Re-picked items supersede the older current records, so history stays and counts stay right.
12. **Client departs.** When an account leaves A40-Client, all of its current recommendations become non-current, with a "Client departed" reason.

---

## 5. Screens

These rules apply to every screen:
- A dense layout with minimal white space.
- Empty fields are hidden.
- Sections that don't apply are hidden.
- Auto fields are read-only.
- No screen lets a user pick an Account, Opportunity, Assessment, Pillar (for library items) or any stamped date.
- Every count drills down to the records behind it, and every client name opens the client account.

The top navigation is **Home · Clients · Assessments · Recommendations · Library · Dashboards**.

### S1. Home: my work
- **Purpose:** the starting point for a Client Success Manager or owner.
- **Shows:** four queues, with counts:
  - **My open items:** Current, owner = me, Stage open. Columns: Title, Account, Stage, Target Date, Days In Status.
  - **Awaiting client decision:** Current, Stage = Recommended. Columns: Title, Account, Pillar, Priority, Date Recommended, Days In Status, Owner.
  - **In implementation (by target date):** Current, Stage in Accepted, In Progress or Blocked, sorted by Target Date ascending. Columns: Target Date, Title, Account, Stage, Implementation Owner, Days In Status.
  - **Needs review:** Current, Stale Reason not empty, not snoozed. Columns: Account, Title, Stage, Stale Reason, Owner.
- **Actions:** open an item, or Snooze one from Needs review.
- **Navigates to:** S8 Recommendation, S3 Client account.

### S2. Clients list
- **Purpose:** a portfolio view of contract clients without opening each one.
- **Shows:** A40-Client accounts with Client Success Manager, Health, Current, Open, Accepted, Completed, Blocked, Overdue, Stale and Last Assessment Date. Filter by CSM and Health.
- **Navigates to:** S3.

### S3. Client account
- **Purpose:** to prepare for a client call (CSM or executive).
- **Shows:**
  - A header with the Account Name, Account Stage and Client Success Manager.
  - Tiles: Current recommendations, Accepted (% of current), Completed, Blocked, Overdue, and Health.
  - A "Recommendation rollup by pillar" table covering current items only: Current, Accepted, Accepted %, Completed, In Progress and Blocked.
  - An **Assessments** list: Name, Status, Date, Origin Deal, Recommendation Count.
  - A **Client Recommendations** list: Title, Pillar, Stage, Target Date, Owner.
  - Opportunities.
  - The recommendation section appears only when the stage is A40-Client.
- **Actions:** edit Client Success Manager (the only editable recommendation field here).
- **Navigates to:** S5 Assessment, S8 Recommendation, S4 Opportunity.

### S4. Opportunity (deal) panel
- **Purpose:** where an assessment begins.
- **Shows:** deal basics, plus three lists:
  - **Assessments:** Name, Status, Date, Recommendation Count. This list has no "New", because the button is the path.
  - **Recommendations from this deal:** linked through Origin Deal. Columns: Title, Stage, Target Date.
  - **Implementation recommendations:** linked through Implementation Deal.
- **Actions:** **Start assessment** (F1), visible when Stage is Closed Won or Closed Won (Green). It shows the result message.
- **Navigates to:** S5.

### S5. Assessment workspace
- **Purpose:** to run one assessment from Planned to Delivered on one screen.
- **Shows:**
  - A header with Assessment Name, a status path (Planned → In Progress → Delivered), Account, Origin Deal, Assessment Date, Owner, Type, Previous Assessment and Recommendation Count.
  - A **Pick from library** card (the S6 picker), shown until Delivered.
  - The **Client Recommendations** list: Title, Pillar, Priority, Stage, Owner, Target Date.
  - Notes and attachments.
- **Actions:**
  - Start assessment.
  - **Add recommendations from library** (re-runs F3).
  - **Add custom item** (S7).
  - **Deliver to client**, disabled with a reason until there is at least one recommendation.
  - Reopen (Administrator only).
  - Add a note or attachment.
- **Navigates to:** S8, S3, S4, and the Previous Assessment.

### S6. Library picker (inside S5)
- **Purpose:** to pick instead of retyping.
- **Shows:** active library items grouped by pillar: Pick, Library ID, Library Item Name, Default Priority. A pillar filter (All, Pillar 1–5). A "Selected: N" panel.
- **Actions:** tick or untick items, then confirm ("Create N drafts"). Items already on this assessment show as already added.
- **Navigates to:** back to S5 with the new Drafts listed.

### S7. Add custom recommendation (dialog from S5)
- **Asks only for:** Recommendation Title, Pillar, Priority and Recommendation Description.
- The Assessment is fixed. Everything else is inherited (F4).

### S8. Recommendation
- **Purpose:** one screen per recommendation that tells the user what happens next.
- **Shows:**
  - A header strip with Title, a Stage chip with the lifecycle path, Account, Pillar, Priority, Owner, Days In Status, Assessment, Library Item and Origin Deal.
  - Body cards:
    - **What we recommend:** the Description.
    - **Decision:** Date Recommended, Decision Date, and Rejection Reason (only when Rejected). Hidden while Draft.
    - **Implementation:** Implementation Owner, Target Date, Completed Date, and Implementation Deal (only when the owner is Clear Measure). Shown only for Accepted, In Progress, Blocked, Completed or Abandoned.
  - **Follow-up**, collapsed: Next Review Date, Snoozed Until, Stale Reason, Current, Superseded By.
  - **Record info**, collapsed: Recommendation Number, Last Status Change, created and modified.
  - Notes, open and closed follow-up tasks, and a timeline.
- **Actions:**
  - Only the transitions valid for the current Stage (section 3.2), each opening S9.
  - Propose Clear Measure implementation.
  - Snooze 30 days.
  - Edit Priority, Owner, Description and Next Review Date. Title and Pillar are editable only on custom items.
  - Superseded records show a banner linking to the newer record and offer no actions.
- **Navigates to:** S5, S3, S4 (Origin or Implementation Deal), S13 library item, and the newer record.

### S9. Transition dialog
- **Purpose:** to ask only what the chosen action needs (see the "Asks for" column in section 3.2), then save.
- **Shows:** validation messages inline.

### S10. Recommendations board and views
- **Purpose:** to work across clients.
- **Shows:** the board **Recommendations by stage**: Current = yes, with columns Recommended, Accepted, In Progress, Blocked, Completed, Rejected and Abandoned. Cards show Title, Account, Pillar and Target Date. There are filters for Pillar, Priority, Client Success Manager, Owner and Account, plus the saved views from S1.
- **Actions:** dragging a card opens the S9 dialog for that transition. Invalid moves are refused.
- **Navigates to:** S8.

### S11. Assessments board and list
- **Shows:** the board **Assessments by status** (Planned, In Progress, Delivered). Cards show Name, Account and Recommendation Count. The view **Open assessments** (Status not Delivered) shows Name, Account, Origin Deal, Date, Owner and Recommendation Count.
- **Navigates to:** S5.

### S12. Needs review queue
- **Purpose:** daily follow-up per owner (it shows as "Needs review: *owner*").
- **Shows:** Client, Recommendation, Stage, Days stale (Days In Status), Next Review Date, Reason flagged. It defaults to my items.
- **Actions:** Snooze 30 days (single or bulk), Open item.
- **Navigates to:** S8, S3.

### S13. Recommendation Library
- **List:** Library ID, Name, Pillar, Default Priority, Active, Open, Awaiting Decision, Accepted Current, Completed Current. Grouped by pillar.
- **Item detail:**
  - **Library item:** Name, Library ID, Pillar, Default Priority, Active, Owner.
  - **Standard wording.**
  - **Usage across clients:** the four counts.
  - **Client Recommendations** list: Account, Stage, Target Date, Owner. Every count drills down to these clients.
- **Actions:** the Administrator can create and edit items and switch them active or inactive. Everyone else has view only.
- **Navigates to:** S8, S3.

### S14. Dashboard "Recommendation status"
See section 7. Every component drills down to records, and every client name opens S3.

### S15. Reports
The R7, R8, R9 and status summary reports, plus the portfolio reports in section 7, each with drill-down.

---

## 6. Business rules and automations

### 6.1 Hierarchy and inheritance (nothing is linked by hand)
- **Contract clients only.**
  - Assessments and recommendations exist only on accounts with Account Stage A40-Client.
  - Pickers never offer other accounts.
  - Any other save is refused with "Assessments are for contract clients only." or "Recommendations are for contract clients only (Account Stage A40-Client)."
- **Assessments come only from closed-won opportunities.** Origin Deal is required, and only Closed Won or Closed Won (Green) deals qualify.
- **A recommendation always belongs to an assessment.** The Assessment is required. Account and Origin Deal always equal the Assessment's and can't drift.
- **The Implementation Deal is never picked by hand.** It always belongs to the same account, because F8 creates it there.
- **One current record per client per library item.**

### 6.2 Automations F1–F10
| # | Name | Trigger | Business rule |
|---|---|---|---|
| F1 | Start assessment | The user clicks Start assessment on an opportunity | Refuses unless the deal is Closed Won or Closed Won (Green) and has an Account. Refuses a second assessment for the same deal and points to the existing one. Otherwise creates the Assessment: Account and Origin Deal from the deal; Previous Assessment = the account's latest assessment by date; Type = Initial if there is none, otherwise Reassessment; Name = "*Client* *Type* *yyyy-MM*"; Status = Planned; Owner = the deal's Assigned CM Project Owner, otherwise the deal owner. Returns a confirmation message |
| F2 | Assessment inherits from deal | An assessment is created, or its Origin Deal changes, by any path | A safety net. The Account is always reset to the Origin Deal's account. If Previous Assessment is empty, it is set to the latest earlier assessment on that account (by date, not itself), and Type is set to Initial or Reassessment. An empty Status becomes Planned |
| F3 | Add recommendations from library | Library Picks change on an assessment that isn't Delivered, or the user clicks "Add recommendations from library" | Refuses if the assessment has no Account or is Delivered ("Start a reassessment to add recommendations"). For each picked, **active** library item not already on this assessment, creates one Draft recommendation with Assessment, Account, Origin Deal, Library Item, Title, Pillar, Description (Standard Description), Priority (Default Priority, otherwise Medium) and Current = yes. Owner = the account's Client Success Manager, otherwise the Assessment Owner. Running it again creates nothing new ("Nothing new to add…"). **On a Reassessment**, the client's earlier current record for each newly added library item gets Current = no and Superseded By = the new record. Reports "N recommendation(s) added as Draft; M earlier one(s) superseded" |
| F4 | Recommendation inherits from assessment and library | Every create and every edit of a recommendation | Account and Origin Deal are always copied from the Assessment, and Origin Deal is cleared if the assessment has none. When a Library Item is set, Title and Pillar are always copied from it, and Description and Priority are filled only if empty. **On create only:** Owner = the account's Client Success Manager, Stage = Draft if empty, Current = yes if empty |
| F5 | Deliver to client | The Assessment Status becomes Delivered by any path, including the Deliver to client action | Every **Draft** recommendation on the assessment becomes **Recommended**, with Date Recommended = today. The Assessment Date is filled with today if it is empty. It can run more than once safely: only Drafts move. The action is allowed only when Recommendation Count ≥ 1 |
| F6 | Stage date stamps | Any change of Stage | **Last Status Change** = now, on every change, which resets Days In Status to 0. **Date Recommended** = today when Stage becomes Recommended, only if empty. **Decision Date** = today when Stage becomes Accepted or Rejected, only if empty. **Completed Date** = today when Stage becomes Completed, only if empty. Users never type these dates. The stale flag clears when the item moves (see section 6.3) |
| F7 | Snooze 30 days | The user clicks Snooze on a recommendation (single, or bulk from Needs review) | Snoozed Until and Next Review Date are set to today + 30 days, and Stale Reason is cleared. Message: "Snoozed until *date*. It drops off the Needs review list until then." |
| F8 | Propose Clear Measure implementation | The user clicks it on a recommendation whose Implementation Owner is Clear Measure and whose Stage is Accepted, In Progress or Blocked | Refuses if an Implementation Deal already exists or the owner isn't Clear Measure. Creates an opportunity on the same account: Name "*Client* - *Recommendation Title*", Stage Proposal/Price Quote, Closing Date today + 30, Owner = the Recommendation Owner, Description "Implementation of recommendation *REC-n* from assessment *name*". Links it as the Implementation Deal. This is the only way that field gets a value |
| F9 | Migration backfill (one time) | Run by hand when legacy data is loaded. Dry run first, then the real run. Safe to rerun | Sets each recommendation's Account and Origin Deal from its Assessment, and each Assessment's Account from its Origin Deal. Merges the old two-field status into Stage: Accepted + Not Started (or empty) → Accepted; Accepted + In Progress → In Progress; Accepted + Blocked → Blocked; Accepted + Completed → Completed; Accepted + Abandoned → Abandoned. Doesn't trigger other rules, so historical dates stay as loaded. Reports the counts changed |
| F10 | Daily rollup and stale check | Every day at **6:00 AM America/Chicago** | For each A40-Client account, looks at its **Current** recommendations in open stages (Recommended, Accepted, In Progress, Blocked). **Blocked** = count in Blocked. **Overdue** = Stage not Recommended and Target Date before today. **Stale** (skipped while Snoozed Until is in the future), first match wins: In Progress for 30 or more days → "In Progress *n* days"; Blocked for 14 or more days → "Blocked *n* days"; Recommended for 45 or more days → "No decision *n* days"; Next Review Date before today → "Review date passed". It writes the Stale Reason (and clears it when no longer stale). When an item **newly** goes stale (its stored reason was empty), it creates a follow-up Task: "Review recommendation: *Title*", due in 3 days, owned by the Recommendation Owner, with the reason as the description, and no email. **Health:** Red if Blocked ≥ 2 or Stale ≥ 3; Amber if Blocked, Stale or Overdue > 0; otherwise Green. It writes Blocked, Overdue, Stale, Health and Recommendations Refreshed on the account |

### 6.3 Other rules
- **Client departure.** When an account's stage changes from A40-Client to anything else, every Current recommendation on it gets Current = no and Stale Reason "Client departed *yyyy-MM-dd*". History is kept, and library and portfolio counts stay correct.
- **Stale flag clears when the item moves.** The design says "updating clears the flag", and the original F6 cleared Stale Reason on a stage change. At the latest, F10 recomputes it the next morning.
- **Required fields by stage:**
  - Accepted needs Implementation Owner and Target Date.
  - Rejected needs Rejection Reason.
  - Blocked, Abandon and Reopen need a note.
  - Starting an assessment needs the Assessment Date.
  - Pillar, Stage and Assessment are always required on a recommendation.
  - Library ID (unique) and Pillar are required on a library item.
- **Visibility rules:**
  - The Decision section shows when Stage is not Draft.
  - Rejection Reason shows only when Rejected.
  - The Implementation section shows for Accepted, In Progress, Blocked, Completed or Abandoned.
  - Implementation Deal shows only when the Implementation Owner is Clear Measure.
  - Pick from library shows while the Assessment Status is not Delivered.
  - The account recommendation section shows only for A40-Client accounts.
- **Defaults:** Stage starts at Draft, Current at yes, Assessment Status at Planned, and Priority at Medium when the library gives none.
- **The Library ID is coded by pillar** (P*n*-*nnn*). Retired items are set inactive, never deleted. For example, P1-006 "Retired: replaced by P1-001 static analysis".
- **Every action reports its result in plain words.** These are the messages quoted in the F1–F10 table.

### 6.4 Definitions used everywhere
| Term | Definition |
|---|---|
| Current | Current = yes. Every view and report filters on it unless stated |
| Open | Current and Stage in Recommended, Accepted, In Progress, Blocked |
| Delivered to client (a recommendation) | Current and Stage is not Draft |
| Awaiting decision | Current and Stage = Recommended |
| Accepted | Current and Stage in Accepted, In Progress, Blocked, Completed, Abandoned |
| In implementation | Current and Stage in Accepted, In Progress, Blocked |

### 6.5 Records are created and edited as the person acting
The automations record the user who triggered them as the creator and modifier. They never record a system account. When the account has no Client Success Manager, new recommendations belong to the Assessment Owner, not to whoever ran the action.

### 6.6 Roles and permissions
- **Everyone sees everything.** Recommendations, Assessments and the Library are readable by all users.
- **Owners edit their own records.** A user can edit the assessments and recommendations they own, and managers above them in the hierarchy can edit those too.
- **Module rights by profile:**

| Profile | Recommendation Library | Assessments | Client Recommendations |
|---|---|---|---|
| Administrator | View, Create, Edit, Delete | View, Create, Edit, Delete | View, Create, Edit, Delete |
| Standard, Sales, Project Managers, Non-Sales | View only | View, Create, Edit (no Delete) | View, Create, Edit (no Delete) |

- **Read-only for everyone except the Administrator:**
  - Recommendation: Account, Library Item, Origin Deal, Implementation Deal, Date Recommended, Decision Date, Completed Date, Last Status Change, Snoozed Until, Stale Reason, Current, Superseded By.
  - Assessment: Account, Assessment Type, Previous Assessment, Recommendation Count.
  - Account: Recommendation Health, Blocked, Overdue and Stale Recommendations, Recommendations Refreshed.
- **Stage and Assessment Status change only through the guided actions.** Reopening a Delivered assessment is for the Administrator only.

---

## 7. Reports and dashboards

All of these count **Current** records only, and every number drills down to the records behind it and from there to the client account.

### 7.1 Dashboard "Recommendation status" (Jeffrey's request)
1. **Status breakdown:** a donut chart of Current recommendations by Stage.
2. **Open recommendations total:** a headline count. It is 250 in the sample data.
3. **Open recommendations by target date:** a table with Target Date (earliest first, empty last), Title, Account, Stage, Owner and Days In Status.
4. **Top library items by clients delivered:** a bar chart, highest first.
5. **Recommendations by client:** a bar chart, highest first.

### 7.2 Reports
| Report | Filter | Layout | Purpose |
|---|---|---|---|
| **R7 Recommendations by client** | Current, Stage not Draft | Grouped by Account and sorted by count, high to low. Columns: Title, Library Item, Pillar, Stage, Target Date, Account Stage, Owner | Recommendation counts by client |
| **R8 Clients per recommendation** | Current, Stage not Draft | Rows: Library ID, then Library Item Name. Columns: Stage counts, with a row total. Drill-down columns: Account Name, Account Stage, Target Date, Owner | For each library item, how many clients it was delivered to (the row total) and where each stands. Each client has at most one current record per item, so counts are clients |
| **Library usage** (from the library rollups) | Current | Per library item: Open, Awaiting Decision, Accepted Current, Completed Current | "Open at N clients". For example, **P1-001 "Adopt static code analysis" is open at 13 clients** (9 awaiting decision, 4 in implementation). Without the Current filter it would wrongly read 18 |
| **R9 Open recommendations by target date** | Open | List sorted by Target Date ascending. Columns: Target Date, Title, Account, Stage, Owner, Days In Status | Feeds the dashboard table |
| **Recommendation status summary** | Current | Grouped by Stage, one level only | Feeds the donut chart |
| R1 Open recommendations by library item | Open | Grouped by Library ID and Name. Columns: Account, Stage, Owner, Days In Status | Portfolio |
| R2 Open by pillar and client | Open, A40-Client | A grid of clients by Pillar | Pillar-by-client heat map |
| R3 Aging of open items | Open | Grouped by Stage, with the average Days In Status | Aging |
| R4 Acceptance by client | Current, Stage not Draft | Grouped by Account, then Stage | Acceptance % per client |
| R5 Clear Measure pipeline | Current, Implementation Owner = Clear Measure | Account, Title, Stage, Target Date, Implementation Deal name, stage and amount, with the amount summed | Follow-on pipeline |
| R6 Review queue by owner | Current, Stale Reason not empty | Grouped by Owner. Columns: Account, Title, Stale Reason, Days In Status, Next Review Date | Stale follow-up |

---

## 8. THE ORDERED FEATURE LIST

Build the features in this order. Each one depends only on features above it.

### Reference data and library

**1. Users, profiles and the role hierarchy**
- **Goal:** know who is acting and what they may do.
- **Scope:**
  - Users with Profile (Administrator, Standard, Sales, Project Managers, Non-Sales), Manager and Active.
  - The current-user context.
- **Acceptance:**
  - Each user has one profile.
  - The manager chain can be walked up.
  - Inactive users can't be chosen as owners.
- **Depends on:** none.

**2. Reference lists**
- **Goal:** one source for every fixed value.
- **Scope:**
  - Pillar (Pillar 1–5, **placeholders until the design review**).
  - Priority (High, Medium, Low).
  - Stage (8 values, in the order Draft, Recommended, Accepted, In Progress, Blocked, Completed, Rejected, Abandoned).
  - Assessment Status (Planned, In Progress, Delivered).
  - Assessment Type (Initial, Reassessment, Other).
  - Implementation Owner (Client In-House, Clear Measure).
  - Recommendation Health (Green, Amber, Red).
  - Account Stage, with A40-Client flagged as "contract client".
  - The opportunity stages Closed Won and Closed Won (Green) flagged as "closed-won", and Proposal/Price Quote as the stage for new implementation opportunities.
- **Acceptance:**
  - The Administrator can rename pillar labels without changing stored records.
  - Values appear in the stated order.
- **Depends on:** 1.

**3. Recommendation Library**
- **Goal:** standard, reusable recommendations.
- **Scope:**
  - Library item model (section 2.4) without the usage counts.
  - Library list grouped by pillar, and item detail (S13 without usage).
  - Create and edit for the Administrator only. Everyone else has view only.
  - Active and inactive. No delete.
- **Acceptance:**
  - Library ID is required and unique.
  - Pillar is required.
  - Default Priority is optional.
  - A non-administrator sees no New or Edit.
  - Inactive items stay visible but marked.
- **Depends on:** 1, 2.

### Clients and opportunities

**4. Accounts (clients)**
- **Goal:** the client record that everything rolls up to.
- **Scope:**
  - Account Name, Account Stage, and Client Success Manager (a link to an active user).
  - A "contract client" filter (A40-Client).
  - Clients list (S2) and client account page (S3), without the counts at first.
- **Acceptance:**
  - Only A40-Client accounts appear in the Clients list.
  - Client Success Manager is editable.
  - The recommendation section is hidden for non-A40 accounts.
- **Depends on:** 1, 2.

**5. Opportunities**
- **Goal:** the closed-won deal that starts an assessment.
- **Scope:**
  - Opportunity model (section 2.3).
  - Opportunity panel (S4) without its actions.
  - A link to its Account.
- **Acceptance:**
  - The opportunity shows its stage.
  - A closed-won check returns true for Closed Won and Closed Won (Green) only.
- **Depends on:** 2, 4.

### Assessments

**6. Assessment record and hierarchy**
- **Goal:** one assessment per closed-won deal, tied to the client.
- **Scope:**
  - Assessment model (section 2.5).
  - Origin Deal required and limited to closed-won deals.
  - Account inherited from the Origin Deal and read-only.
  - A40-Client enforced.
  - One assessment per deal.
  - Notes and attachments.
- **Acceptance:**
  - An assessment can't be saved without a closed-won Origin Deal.
  - Its Account always equals the deal's account.
  - A non-A40 account is refused with "Assessments are for contract clients only."
  - A second assessment on the same deal is refused.
- **Depends on:** 4, 5.

**7. F1 Start assessment**
- **Goal:** create the assessment from the deal in one click.
- **Scope:** the **Start assessment** action on S4 and every rule of F1, including the Name format, Type and Previous Assessment, the owner choice, and the messages.
- **Acceptance:**
  - On a Closed Won deal, it creates a Planned assessment with every field filled.
  - Clicking again shows "already has assessment…".
  - On an open deal it refuses with the stage named.
  - On a deal with no account it refuses.
  - A second client deal produces a Reassessment linked to the earlier assessment.
- **Depends on:** 6.

**8. F2 Assessment inheritance safety net**
- **Goal:** keep assessments consistent however they were created.
- **Scope:** recompute Account, Type, Previous Assessment and default Status on create and whenever Origin Deal changes.
- **Acceptance:** changing the Origin Deal to another client's deal moves the Account to match, and Type and Previous follow the history.
- **Depends on:** 6.

**9. Assessment process (Planned → In Progress → Delivered, Reopen)**
- **Goal:** a guided path for the assessment.
- **Scope:**
  - The section 3.1 actions, with their prompts and checks.
  - The status path on S5.
  - Reopen for the Administrator only, with a note.
  - Status isn't editable directly.
- **Acceptance:**
  - Start asks only for the Assessment Date.
  - Deliver stays disabled (with a reason) until there is at least one recommendation.
  - Reopen is refused for non-administrators.
- **Depends on:** 6.

### Recommendations

**10. Client Recommendation record**
- **Goal:** the tracked unit.
- **Scope:**
  - Recommendation model (section 2.7), with Recommendation Number REC-n.
  - Assessment required.
  - Account, Origin Deal and Library Item read-only.
  - Notes and follow-up tasks lists.
  - The contract-client check.
- **Acceptance:**
  - A recommendation can't be saved without an Assessment, Pillar or Stage.
  - Non-administrators can't edit the Auto fields.
  - A recommendation on a non-A40 account is refused.
- **Depends on:** 3, 6.

**11. F4 Inheritance from assessment and library**
- **Goal:** recommendation data never drifts from the hierarchy.
- **Scope:** every rule of F4 on each create and edit.
- **Acceptance:**
  - A deliberately wrong Title on a library-based record is restored on save.
  - Account and Origin Deal match the Assessment after every save.
  - Owner = CSM on create only.
- **Depends on:** 10.

**12. Library picks and F3 Add from library**
- **Goal:** create Drafts by ticking library items.
- **Scope:**
  - The Library Pick link.
  - The S6 picker (active items, grouped by pillar, pillar filter, already-added marking).
  - The **Add recommendations from library** action.
  - Every rule of F3 except superseding.
- **Acceptance:**
  - Ticking 3 items creates 3 Drafts with Assessment, Account, Origin Deal, Library Item, Title, Pillar, Description, Priority, Owner and Current filled.
  - Running it again creates none.
  - Inactive items are skipped.
  - A Delivered assessment refuses.
  - Owner falls back to the Assessment Owner when there is no CSM.
- **Depends on:** 9, 11.

**13. Custom recommendation**
- **Goal:** add an item that isn't in the library.
- **Scope:** the S7 dialog (Title, Pillar, Priority, Description), with F4 filling the rest.
- **Acceptance:** the new Draft has the Assessment's Account and Origin Deal, Owner = CSM, Stage = Draft and Current = yes.
- **Depends on:** 11.

**14. Reassessment and supersede**
- **Goal:** history stays, and only one current record exists per client per item.
- **Scope:**
  - The F3 supersede step for Reassessments.
  - The Superseded By link.
  - The superseded banner on S8.
  - Superseded records are read-only.
- **Acceptance:** re-picking a library item on a Reassessment sets the older current record to Current = no, with Superseded By pointing at the new one. Counts by library item are unchanged in the number of clients.
- **Depends on:** 12.

### Lifecycle

**15. F5 Deliver to client**
- **Goal:** delivery moves Drafts to Recommended.
- **Scope:** every rule of F5, run whenever the status becomes Delivered.
- **Acceptance:**
  - After delivery, every Draft on the assessment is Recommended, with today's Date Recommended.
  - The Assessment Date is filled if it was empty.
  - Running delivery again changes nothing.
  - The Pick from library section hides.
- **Depends on:** 9, 12.

**16. Recommendation lifecycle actions**
- **Goal:** a guided Stage, with no free editing.
- **Scope:**
  - Every transition in section 3.2 with its prompts.
  - The S8 stage path and action buttons.
  - The S9 dialogs.
  - Draft and non-current records excluded.
- **Acceptance:**
  - Each action asks only for its listed fields.
  - Invalid moves are impossible.
  - Completed and Abandoned offer no further actions.
  - Rejected offers only Reopen.
- **Depends on:** 15.

**17. F6 Stage date stamps**
- **Goal:** users never type lifecycle dates.
- **Scope:**
  - Last Status Change on every move.
  - Date Recommended, Decision Date and Completed Date, each only if empty.
  - Days In Status calculated from Last Status Change.
  - The stale flag clears when the item moves.
- **Acceptance:** Accept → Start work → Blocked → Unblock → Complete fills Decision Date, Completed Date and Last Status Change, and Days In Status reads 0 after each move.
- **Depends on:** 16.

**18. Section and field visibility on the recommendation**
- **Goal:** a minimal, relevant screen.
- **Scope:**
  - The visibility rules in section 6.3.
  - Empty fields hidden.
  - Follow-up and Record info collapsed.
- **Acceptance:**
  - A Draft hides Decision and Implementation.
  - A Completed record shows both.
  - Rejection Reason appears only when Rejected.
  - Implementation Deal appears only for Clear Measure.
- **Depends on:** 16.

### Automations

**19. F8 Propose Clear Measure implementation**
- **Goal:** a follow-on opportunity with no lookup picking.
- **Scope:** the action, its visibility condition and every rule of F8.
- **Acceptance:**
  - On an Accepted recommendation owned by Clear Measure, it creates an opportunity at Proposal/Price Quote on the same account and links it.
  - Running it a second time refuses.
  - For Client In-House it isn't shown, or it refuses.
  - The opportunity appears in S4's "Implementation recommendations".
- **Depends on:** 5, 16.

**20. F7 Snooze 30 days**
- **Goal:** defer review on purpose.
- **Scope:** single and bulk snooze, and every rule of F7.
- **Acceptance:**
  - Snoozed Until and Next Review Date are set to today + 30.
  - Stale Reason is cleared.
  - The item leaves Needs review until that date.
- **Depends on:** 10.

**21. Follow-up tasks**
- **Goal:** a concrete to-do for each stale item.
- **Scope:** the Task model (section 2.9), open and closed task lists on S8, and a "my tasks" list on S1.
- **Acceptance:** tasks link to their recommendation and owner, and closing one moves it to closed.
- **Depends on:** 10.

**22. Live rollups**
- **Goal:** counts without opening records.
- **Scope:**
  - Assessment Recommendation Count.
  - Library Open, Awaiting Decision, Accepted Current and Completed Current.
  - Account Current, Open, Accepted, Completed and Last Assessment Date.
  - Uses the definitions in section 6.4.
- **Acceptance:** with the sample data, P1-001 shows Open 13, Awaiting 9, Accepted Current 7 and Completed Current 3. Open across all items sums to 250, the same as across all accounts.
- **Depends on:** 10, 14.

**23. F10 Daily rollup and stale check (6:00 AM CT)**
- **Goal:** catch stale items and score client health.
- **Scope:** every rule of F10, plus Recommendations Refreshed.
- **Acceptance:**
  - Thresholds: In Progress ≥ 30 days, Blocked ≥ 14, Recommended ≥ 45, review date passed.
  - Snoozed items are skipped.
  - A task is created only for newly stale items and sends no email.
  - Health follows the Red, Amber and Green rule.
  - With the sample data, the first run matches section 9's figures.
- **Depends on:** 17, 20, 21, 22.

**24. Client departure**
- **Goal:** departed clients drop out of live counts.
- **Scope:** the rule in section 6.3, triggered when an account leaves A40-Client.
- **Acceptance:** moving a test account to A50-Former Client sets all its current recommendations to Current = no, with "Client departed *date*". The library and portfolio counts drop by that client.
- **Depends on:** 22.

**25. Permissions and read-only fields**
- **Goal:** the right people edit the right things.
- **Scope:** section 6.6 in full: public read, edit by owner and their managers, the module rights table, read-only Auto fields, and the Administrator-only actions.
- **Acceptance:**
  - A Standard user can't edit the Library, can't delete records, and can't edit another owner's recommendation unless they manage that owner.
  - The Auto fields are read-only for that user.
- **Depends on:** 1, 16.

### Screens

**26. Assessment workspace (S5)**
- **Goal:** run an assessment end to end on one screen.
- **Scope:** S5 complete, with S6 and S7 embedded.
- **Acceptance:** a user can go from Planned to Delivered without leaving S5 and without typing an Account, Deal, Pillar (for library items) or date other than the Assessment Date.
- **Depends on:** 9, 12, 13, 15.

**27. Recommendation page (S8)**
- **Goal:** one compact, guided screen per recommendation.
- **Scope:** S8 complete, including the header strip, cards, notes, tasks, timeline and the superseded banner.
- **Acceptance:** for both a Draft and a Completed record, the fields that matter fit on one screen with no scrolling and no empty rows.
- **Depends on:** 16–21.

**28. Client account page and clients list (S2, S3)**
- **Goal:** prepare for a client call.
- **Scope:** the tiles, the pillar rollup table, the Assessments and Recommendations lists, Health, and Accepted % and Completed %.
- **Acceptance:** the tiles match the account's rollups, and every tile and list count drills down to records.
- **Depends on:** 22, 23.

**29. Opportunity panel actions (S4)**
- **Goal:** start the flow where sales left it.
- **Scope:** the Start assessment action and the three related lists.
- **Acceptance:** after F1, the new assessment appears in the deal's Assessments list. Recommendations appear under "Recommendations from this deal".
- **Depends on:** 7, 19.

**30. Home queues, boards and Needs review (S1, S10, S11, S12)**
- **Goal:** work across clients.
- **Scope:** the four queues, the Recommendations by stage board, the Assessments by status board, the Open assessments view, the Needs review queue with bulk snooze, and the filters.
- **Acceptance:**
  - Dragging a card opens the matching transition dialog, and invalid drops are refused.
  - With the sample data, Needs review shows the stale set from section 9.
- **Depends on:** 16, 20, 23.

### Reporting

**31. Reports R7, R8, R9 and the status summary**
- **Goal:** the counts Jeffrey asked for.
- **Scope:** section 7.2's first five reports, each with drill-down from any count to the records and from there to the account.
- **Acceptance:**
  - R8 for P1-001 lists the clients by stage.
  - The Library usage report shows "open at 13 clients" for static analysis.
  - R9 is sorted by Target Date ascending, with empty dates last.
- **Depends on:** 22.

**32. Dashboard "Recommendation status"**
- **Goal:** one view of status ordered by target date.
- **Scope:** the five components in section 7.1.
- **Acceptance:**
  - The open total reads 250 on the sample data.
  - The table is ordered by Target Date.
  - Every component drills down to records, and client names open S3.
- **Depends on:** 31.

**33. Portfolio reports R1–R6**
- **Goal:** portfolio, aging, acceptance, pipeline and review views.
- **Scope:** R1–R6 as in section 7.2, including the pillar-by-client grid.
- **Acceptance:** the totals match section 9 (R1 = 250 across 36 items, R2 = 250 across 38 clients).
- **Depends on:** 31.

### Seed data and migration

**34. Sample and test data loader**
- **Goal:** realistic data for building and demos.
- **Scope:**
  - Load the data set in section 9 in dependency order: accounts, deals, library, assessments, previous links, recommendations, superseded links, then departures.
  - Negative tests.
- **Acceptance:** after loading, the counts match section 9 exactly, and every negative test is refused.
- **Depends on:** 3–24.

**35. F9 Legacy migration backfill**
- **Goal:** bring existing records over with the hierarchy intact.
- **Scope:** every rule of F9: a dry run that reports counts, a real run that changes data, safe to rerun, with no stamps triggered.
- **Acceptance:**
  - A dry run on the sample data before migration reports "Account 0, Origin Deal 577, Stage 258".
  - After the real run, zero recommendations or assessments lack an Origin Deal.
- **Depends on:** 34.

---

## 9. Sample data plan

These are fictional companies, all prefixed "TEST - ". The set is generated deterministically, as of 2026-12-04 (CT).

| Set | Count | Notes |
|---|---|---|
| Accounts | **46** | 40 A40-Client (C01–C40). 4 non-clients that the contract-client rule must block: A30-Sales Qualified, A20-Sales Pre-Qualified, A80-Partners, A50-Former Client. 2 that start as A40-Client and later depart to A50-Former Client (Mesa Former Client LLC, Palo Duro Departed Inc) |
| Client Success Managers | 5 | CSM-A to CSM-E, assigned round robin and mapped to real users at load |
| Library items | **37** | About 7 per pillar (P1 has 8) with pillar-coded IDs. 1 inactive: P1-006 "Manual code inspection checklist", retired and replaced by P1-001 |
| Opportunities | 49 follow-on + 57 assessment engagement | Follow-on opportunities for items Clear Measure delivers (Closed Won, Proposal/Price Quote or Negotiation/Review). One "TEST - *Client* assessment engagement *yyyy-MM*" deal per assessment: Closed Won, closing 14 days before the assessment, Amount 15,000 (9,000 for reassessments) |
| Assessments | **57** | Initial assessments spread over 13 months. 15 Reassessments linked to their Previous Assessment. One client (C39) has only Drafts on an undelivered assessment |
| Recommendations | **577** | 472 Current. 80 superseded links. 36 notes, such as "Client departed…" and "Snoozed…". Rejection reasons include "Budget not approved this year", "Client already has a tool for this", "Lower priority than platform migration", "Team capacity", "Vendor contract prevents change" and "Not applicable to their stack" |

**Expected results:**

| Check | Expected |
|---|---|
| Stage, all 577 records | Recommended 154, In Progress 110, Completed 108, Rejected 97, Accepted 52, Blocked 28, Draft 16, Abandoned 12 |
| Stage, Current only | 472 in total: Recommended 116, Completed 106, Rejected 88, In Progress 78, Accepted 36, Blocked 20, Draft 16, Abandoned 12 |
| Open (Current) | **250** |
| Current and not Draft | 456 |
| P1-001 "Adopt static code analysis" | **Open at 13 clients**: 9 awaiting a decision, 4 in implementation. Accepted Current 7, Completed Current 3. Without the Current filter it would wrongly read 18 |
| P1-001's open clients | Bayou Foods, Big Sky Foods, Canyon Lake Logistics, Eagle Pass Energy Partners, Mesquite Title Company, Northgate Retail Group, Old Mill Utilities, Ozark Trail Distribution, Pecan Valley School District, Prairie Mutual Insurance, Riverbend Medical Group, Timberline Retail Group, Two Rivers Bank (each prefixed "TEST - ") |
| First daily run (F10, 2026-12-04) | 76 stale: No decision 34, In Progress 20, Review date passed 17, Blocked 5. Health across the 40 clients: Amber 24, Red 14, Green 2. TEST - Big Sky Foods: Blocked 1, Overdue 0, Stale 1, Amber |
| Reports | R1 = 250 across 36 library items. R2 = 250 across 38 clients. R3 average 61.9 days in status |

**Negative tests:**
1. An assessment on a non-client account is refused.
2. A recommendation on a non-client account is refused.
3. An Implementation Deal from another client is impossible.
4. A second assessment on the same deal is refused.
5. Delivering with 0 recommendations is refused.
6. Re-picking the same library item on the same assessment creates nothing.

**Demo path** (to run against a fresh Closed Won deal):
1. Start assessment.
2. Start.
3. Tick 3 library items.
4. Deliver to client.
5. Client accepts, with Clear Measure as Implementation Owner.
6. Propose Clear Measure implementation.
7. Start work.
8. Complete.

No Account, Deal, Assessment, Pillar or date is typed by hand along the way, except the Assessment Date.

---

## 10. Open questions

1. **Pillar names.** What are the real names of Pillars 1–5? Every Pillar value here is a placeholder.
2. **What "delivered" means in R8.** As built, it means "Stage is not Draft". The review recommended switching it to "the recommendation's Assessment Status is Delivered". The two agree except when an assessment is reopened.
3. **Client Success Manager coverage.** Does every contract client have a CSM, and is the CSM the right default owner? The fallback is the Assessment Owner.
4. **Library ownership.** Who writes and approves library items, and how are they versioned? The Version field was dropped because it was always 1.
5. **Reassessment carry-over.** As built, only items re-picked on a reassessment supersede the earlier record. Items not re-picked stay current from the older assessment. Should unpicked items carry over, close out, or stay as they are?
6. **Stale thresholds and Health thresholds.** Are these final? Stale is set at 30, 14 and 45 days plus a passed review date; Health is Red at 2 or more blocked or 3 or more stale. They began as suggestions, with Jeffrey's example of 30 days for In Progress.
7. **Decision Date after Reopen.** As built, the stamp is set only if empty, so a reopened and then accepted item keeps its first decision date. The original F6 cleared it on reopen. Which do you want?
8. **When Assessment Date is required.** A required rule exists, but F1 creates the Planned assessment without a date, and the date is asked at Start. This doc requires it from Start onward.
9. **Reassessment deals.** Is a reassessment always sold as its own Closed Won deal? The alternative is for a reassessment to reuse the previous assessment's Origin Deal.
10. **Assessment Type "Other".** It is never set automatically. Keep it, or drop it?
11. **Design items that weren't built.** Do you want a per-pick "client note" in the picker, or a "not already on this client" filter (beyond "already on this assessment")? Implementation Items, for splitting one recommendation into several work items, stays deferred.
12. **Departed clients.** Should a departed client's records stay editable so their items can be closed out? The original contract-client check also blocks edits after departure.
13. **Recommendations Refreshed.** The daily job stopped writing it in the sandbox after a format fix. Confirm that you want it shown as the time of the last refresh.
