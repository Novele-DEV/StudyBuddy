# Study Buddy

## Project Overview and Functional Requirements

**Document purpose:** Describe the Study Buddy application, its goals,
major features, operating rules, and intended technical direction.

------------------------------------------------------------------------

## 1. Project Overview

Study Buddy is a personal, intelligent study-planning web application.
Its purpose is to help a university student organise learning across
multiple modules, prepare for assessments, monitor understanding, and
adjust study plans as progress changes.

The application is designed around **topics and demonstrated
understanding**, rather than treating time spent studying as the only
measure of progress.

It combines:

-   A study planner that allocates topics across the week.
-   Topic and module progress tracking.
-   Assessment and deadline management.
-   Practice questions and proficiency evaluation.
-   Revision scheduling based on weak areas.
-   Academic-resource management.
-   Goal tracking and achievements.
-   A locally running AI model to assist with learning-related tasks.

The application is primarily intended for use on a laptop. A responsive
interface that can also be used on a tablet is desirable.

## 2. Main Objectives

Study Buddy should:

1.  Turn module content and assessment dates into a practical study
    plan.
2.  Break module workloads into specific topics and subtopics.
3.  Allocate study time according to module priority, assessment
    importance, difficulty, and available time.
4.  Track actual study activity separately from planned study time.
5.  Evaluate topic understanding through practice questions.
6.  Identify weak concepts and schedule additional revision.
7.  Adapt the plan when sessions or topics are missed.
8.  Help the student monitor progress towards academic goals.
9.  Keep academic information and personal study progress organised in
    one application.
10. Continue providing core planning and tracking functionality even
    when the local AI service is unavailable.

## 3. Academic Context

The initial use case is a student managing **five university modules**:

-   Three mathematics modules.
-   Two computer science modules.

The student can assign different priorities to modules. The order is not
determined only by subject type: the student must be able to place a
module higher or lower according to its current importance and
difficulty.

The system should support multiple modules, topics, subtopics,
assessments, resources, and study sessions without relying on the
initial five-module setup as a permanent limitation.

## 4. Core Features

### 4.1 Dashboard

The dashboard provides an overview of the student's current academic
workload and progress.

It should bring together relevant information such as:

-   Today's planned study activities.
-   Daily target and actual study time.
-   Topics completed and topics still outstanding.
-   Upcoming assessments and deadlines.
-   Module progress.
-   Weak topics that need revision.
-   Current achievements and study streaks.

The dashboard should present useful information without overwhelming the
user.

### 4.2 Module Management

The student can:

-   Add and manage modules.
-   Assign a priority to each module.
-   Reorder modules to change their relative priority.
-   Set a weekly study frequency for each module.
-   Allocate a share of weekly study capacity to each module.
-   View module topics, assessments, resources, and progress.

Weekly allocations should be stored as **shares or percentages**, rather
than fixed hours. This allows the plan to scale when the student's
available daily study time changes.

For example, a module might receive four study sessions per week while
another receives three. The exact allocation should remain configurable.

### 4.3 Topic Management

Study planning is topic-based.

A module should be broken down into topics and, where useful, subtopics.
The planner should assign concrete topics to study sessions rather than
simply telling the student to study a module for a certain number of
hours.

Topic progress should reflect actual learning and practice, not merely
whether the student opened or read the material.

### 4.4 Assessment Management

The application should allow the student to record assessments with
information such as:

-   Assessment name.
-   Assessment type.
-   Module.
-   Due date or assessment date.
-   Availability date, where relevant.
-   Assessment weighting.
-   Maximum mark.
-   Mark obtained, once available.

Assessment weightings represent the percentage contribution to the
module result. The weights for a module should total 100%.

For coursework such as labs, the application should account for the date
on which the work becomes available. For example, if a lab is released
approximately one week before its deadline, the planner should schedule
its work within that available window.

The student should also be able to enter assessment marks and view their
effect on module performance.

### 4.5 Study Planning

The study planner is one of the central parts of Study Buddy.

Its job is to distribute topics and revision across the available study
days while considering:

-   Module priority.
-   Module difficulty.
-   Weekly module allocations.
-   Assessment weighting.
-   Assessment dates and deadlines.
-   Topic workload.
-   Topic proficiency.
-   Remaining work.
-   Available study hours.
-   Missed or incomplete work.
-   Manually added study time.

The planner should allocate work across **Monday to Saturday**. Sunday
is reserved for rest and light revision rather than normal new learning.

The student can select modules to prioritise during a study session.
This selection should **boost the selected modules' priority**, not
completely override the rest of the planning rules.

The planner should schedule no more than **three modules per day**.

If the student skips a topic or misses a study day, outstanding work
should roll forward and the plan should be recalculated.

#### Daily study target

The default daily study target is **four hours**. The student can change
this target.

The four-hour target is not a rigid limit. Study Buddy should favour
completing a topic properly over stopping merely because the target has
been reached.

For example:

-   If the student is close to finishing a topic, the application may
    suggest a modest extension to complete the topic and its practice.
-   If a substantial amount of work remains, the application should roll
    that work forward and recalculate the plan.

The application should keep these measures separate:

1.  **Target time:** how long the student intended to study.
2.  **Actual time:** the time recorded in completed study sessions.
3.  **Completion progress:** how much planned learning and practice has
    actually been completed.

Studying for four hours does not automatically mean that the day's work
is complete. Likewise, taking five hours to complete the planned work
should not automatically count as failure.

If the student is falling behind before an assessment, the application
should calculate whether the remaining workload is feasible. It may
recommend increasing the daily target, potentially to six to eight
hours, but it should explain the recommendation and ask the student to
decide rather than silently changing the target.

#### Additional study time

The student can manually add extra study hours beyond the standard plan
and assign them to a module, topic, or assessment.

### 4.6 Study Sessions and Timer

A study day may contain several separate sessions. Study time must not
be modelled as one continuous block.

For example:

-   06:00--07:30
-   13:00--14:00
-   19:00--20:30

These sessions total four hours.

The application should record individual sessions and calculate the
daily actual duration from them. A session should have a start time and,
when completed, an end time or recorded duration.

Pausing and resuming must not cause time to be counted twice. The data
model should support multiple sessions in one day and multiple sessions
for the same topic.

### 4.7 Practice Questions and Topic Proficiency

After the student has covered a topic, the local AI model should help
generate **10 practice questions** based on the relevant academic
material.

Questions should:

-   Test understanding rather than only memorisation.
-   Include different difficulty levels.
-   Cover the important concepts in the topic.
-   Be presented one at a time.
-   Be evaluated individually.
-   Provide an explanation when an answer is incorrect.
-   Help identify the specific concepts the student has not understood.

The minimum proficiency threshold is **85%**.

If the student scores below 85%, the application should identify weak
areas and schedule further study or practice.

If the student scores at least 85%, the topic can be marked as mastered.
However, concepts associated with incorrect or incomplete answers should
still be considered for future revision.

Scoring should use marks and appropriate criteria rather than simply
counting the number of answers marked correct.

The evaluation should distinguish between:

-   A mathematically or conceptually incorrect answer.
-   A valid alternative method.
-   A correct method with an arithmetic or minor execution error.
-   An incomplete answer.
-   An answer that demonstrates partial understanding.

For mathematical questions, deterministic tools should be used for
verification where practical. The AI model should not be the sole
authority for mathematical correctness.

### 4.8 Revision and Sunday Review

Sunday is intended for rest and light revision. It should not be filled
with substantial new learning.

Study Buddy should prepare a short revision list using information such
as:

-   Questions answered incorrectly during the week.
-   Concepts where proficiency is below 85%.
-   Recently completed topics that need reinforcement.
-   Topics that have not been revisited recently.

The main learning and practice workload should remain on Monday to
Saturday.

### 4.9 Goals and Academic Performance

The Goals feature should allow the student to:

-   Set a target overall weighted average.
-   Set a target mark for each module.
-   Enter marks obtained in assessments.
-   View calculated module averages.
-   View progress towards academic targets.

The application should calculate weighted marks using assessment
weightings recorded for each module.

If a module target becomes mathematically unreachable, the application
should indicate this clearly, for example with an amber visual warning.

It may then use the AI model to generate suggestions about adjusting
goals in other modules.

**Important separation of responsibilities:** all marks, weighted
averages, and achievability calculations must be performed by
application code. The AI model may explain results or generate advice,
but it must not perform or determine the calculations.

### 4.10 Academic Resources

The student should be able to add course materials and other academic
resources.

Supported input should include common academic formats such as:

-   PDF.
-   DOCX.
-   PPTX.
-   Images requiring OCR.
-   TXT.
-   Other formats supported by the application's document-processing
    pipeline.

Uploaded materials should be associated with the relevant module and,
where possible, topics or assessments.

The application should use lecturer-provided materials as the primary
authority when generating study content and questions.

### 4.11 Achievements

The application should provide achievements that recognise meaningful
study activity.

Possible achievement measures include:

-   Study streaks.
-   Cumulative study hours.
-   Topics completed.
-   Topics mastered.
-   Daily targets reached.
-   Consistent revision.
-   Assessment preparation milestones.

Achievements should reflect actual recorded activity and progress.

### 4.12 Course Outline Import

The student should be able to provide a course outline, for example by
pasting its contents or uploading a document.

The application can extract information such as:

-   Module topics.
-   Assessment names.
-   Assessment dates.
-   Due dates.
-   Assessment weightings.
-   Other relevant course information.

Extracted information must be presented for the student to review and
confirm before it is saved. The application should not silently treat
AI-extracted information as confirmed academic data.

The application should also support exporting relevant assessment and
course dates as an ICS calendar file.

## 5. Local AI Integration

Study Buddy is intended to use a locally running open-weight model
rather than depending on a hosted AI API.

The selected primary model family is **Qwen**. Qwen3-4B quantised was
considered as a practical starting point for the available laptop
hardware.

The local model runtime may use Ollama or llama.cpp, subject to
implementation and benchmarking.

### AI responsibilities

The AI component may assist with:

-   Generating practice questions.
-   Evaluating written explanations and answers.
-   Explaining mistakes.
-   Identifying weak concepts.
-   Producing revision suggestions.
-   Extracting information from course outlines.
-   Explaining academic performance and suggesting goal adjustments.
-   Helping interpret academic resources.

The AI model should not be responsible for deterministic application
logic such as:

-   Calculating weighted averages.
-   Calculating assessment marks.
-   Tracking actual study duration.
-   Enforcing scheduling constraints.
-   Deciding whether a deadline has passed.
-   Persisting authoritative study progress.

These responsibilities belong to normal application code.

### Source priority

When generating or evaluating academic content, use sources in this
order:

1.  Lecturer-provided materials.
2.  Course outlines and prescribed textbooks.
3.  Uploaded coursework and marking guides.
4.  Reputable external educational sources.
5.  General internet knowledge as supplementary context.

The application should retrieve relevant material for a task rather than
sending every uploaded document to the model each time. A
retrieval-augmented generation (RAG) approach is intended for this
purpose.

### Model benchmarking

A model benchmarking page is planned so different local models can be
compared using the same test prompts, source documents, and marking
criteria.

Relevant comparison measures include:

-   Question quality.
-   Marking accuracy.
-   Quality of explanations and feedback.
-   Response time.
-   CPU and memory usage.
-   Consistency across repeated evaluations.

Benchmarking should not automatically replace Qwen as the primary model.

## 6. Academic Platform Integration

The application is intended to support academic synchronisation with the
university's learning platform, including Ulwazi where supported.

The desired integration may retrieve information such as:

-   Enrolled modules or courses.
-   Course materials.
-   Assignments and due dates.
-   Announcements.
-   Grades, where accessible.
-   Course sections and other relevant academic information.

### Read-only requirement

**LMS integration must remain strictly read-only for the entire lifetime
of the application.**

The application must never:

-   Submit assignments.
-   Edit coursework.
-   Change grades.
-   Mark LMS assignments as complete.
-   Modify course content.
-   Perform other write operations on the university platform.

The student will perform all academic actions on the university platform
themselves. Study Buddy may track the student's progress independently
in its own database.

Use the smallest necessary read-only permissions. Prefer a supported
authentication flow such as OAuth2 rather than storing the university
password. Access tokens must be protected and must never be written to
logs.

### Synchronisation behaviour

Both automatic and manual synchronisation are required.

-   Synchronise when the application starts.
-   Synchronise periodically while the application is running.
-   Provide a manual refresh option.
-   Detect relevant changes in academic information.
-   Notify the student when changes affect their plan.

LMS synchronisation must not overwrite personal study progress, goals,
study history, or completed topics. The application's own database
remains the source of truth for personal progress.

Manual upload must remain available as a fallback even when LMS
integration is unavailable.

## 7. Technical Architecture

### 7.1 Application type

Study Buddy is a **web application**. It is primarily intended for
laptop use, with responsive tablet support as a desirable feature.

Do not convert it into a desktop application as part of normal
development.

### 7.2 Vertical Slice Architecture

The project uses **Vertical Slice Architecture**.

The main organisational unit is the feature or use case, not a global
technical layer.

The project uses one folder per feature. Backend and frontend code
should be organised around those features where practical.

Examples of feature areas include:

-   Authentication.
-   Dashboard.
-   Modules.
-   Topics.
-   Assessments.
-   StudyPlanning.
-   StudySessions.
-   Questions.
-   AcademicResources.
-   Goals.
-   Achievements.
-   Settings.

A feature should keep its related operations and implementation close
together. For example, a module operation may contain its command or
query, handler, validation, and related endpoint or UI integration.

### 7.3 Commands and Queries

The developer prefers to implement and manage commands and queries
manually.

Therefore:

-   Do not introduce MediatR.
-   Do not introduce a CQRS framework.
-   Do not replace the existing command/query approach.
-   Keep command and query handling straightforward.
-   Use commands for operations that change data.
-   Use queries for operations that retrieve data.

The architecture should support this approach without unnecessary
abstractions.

### 7.4 Frontend organisation

The frontend should also be organised by feature.

Each frontend feature should own its relevant:

-   Pages.
-   Components.
-   API communication.
-   Feature-specific types.
-   Feature-specific state and logic.

Shared components, layouts, hooks, and utilities may exist where
genuinely reusable.

Frontend components must communicate with the backend through the
application's API or existing communication mechanism. They must not
access the database directly.

### 7.5 Shared infrastructure

Shared infrastructure may contain cross-cutting functionality such as:

-   Database connection and configuration.
-   Authentication and security.
-   Logging.
-   External service integrations.
-   Local AI runtime integration.
-   Document processing.
-   LMS synchronisation.

Shared infrastructure should not become a reason to move all feature
logic into global service folders.

### 7.6 Preserve the existing technology stack

The existing project and its technologies should be inspected before
architectural changes are made.

Do not replace the frontend framework, backend framework, database, or
existing command/query approach without an explicit reason and approval.

## 8. Data and Progress Principles

The following principles should guide the data model and business logic:

1.  A module contains topics and assessments.
2.  Topics may contain subtopics.
3.  A study day can contain multiple study sessions.
4.  A study session records actual activity; the daily actual duration
    is derived from its sessions.
5.  A topic is not mastered simply because time was spent on it.
6.  Topic proficiency is based on assessed understanding.
7.  Weak concepts remain eligible for revision even after a topic
    reaches the mastery threshold.
8.  Assessment weights are percentages and should total 100% for each
    module.
9.  Personal progress belongs to Study Buddy and must not be overwritten
    by LMS synchronisation.
10. AI-generated or extracted academic information should be reviewed
    where confirmation is required before becoming authoritative
    application data.

## 9. Important Business Rules

  -----------------------------------------------------------------------
  Area                                Rule
  ----------------------------------- -----------------------------------
  Modules                             The initial student setup contains
                                      five modules, but the system should
                                      not be hard-coded to five.

  Weekly allocation                   Store module allocations as shares
                                      or percentages so they scale with
                                      available time.

  Daily target                        Default target is four hours and is
                                      configurable.

  Daily planning                      Schedule no more than three modules
                                      per day.

  Study days                          Main study workload runs Monday to
                                      Saturday.

  Sunday                              Rest and light revision only; no
                                      substantial new learning.

  Completion                          Completing learning and practice
                                      takes priority over rigidly meeting
                                      a time target.

  Missed work                         Incomplete work rolls forward and
                                      triggers plan recalculation.

  Session tracking                    Multiple separate sessions per day
                                      must be supported.

  Practice                            Generate ten questions after
                                      covering a topic.

  Mastery                             Minimum proficiency threshold is
                                      85%.

  Weak concepts                       Incorrect or weak concepts remain
                                      candidates for revision.

  Assessments                         Weightings represent percentage
                                      contributions and total 100% per
                                      module.

  LMS access                          Read-only permanently.

  Synchronisation                     Both automatic and manual
                                      synchronisation are required.

  AI calculations                     Application code, not the AI model,
                                      performs authoritative
                                      calculations.

  AI availability                     Core planning and tracking must
                                      continue without the local AI
                                      service.
  -----------------------------------------------------------------------

## 10. Non-Functional Requirements

Study Buddy should be:

-   **Usable:** clear navigation and understandable workflows.
-   **Responsive:** usable on laptop and tablet screen sizes.
-   **Reliable:** core planning and tracking should not depend on the AI
    service being available.
-   **Secure:** protect user data, credentials, and academic access
    tokens.
-   **Maintainable:** feature-based organisation and readable code.
-   **Scalable:** support additional modules, topics, assessments, and
    features.
-   **Accurate:** calculations and progress tracking must be handled by
    deterministic application logic.
-   **Recoverable:** avoid losing study progress when synchronisation or
    external services fail.

## 11. Development Principles

When extending the application:

1.  Inspect the existing implementation before changing it.
2.  Preserve working functionality.
3.  Follow the existing Vertical Slice Architecture.
4.  Keep one folder per feature.
5.  Respect the developer's manually implemented commands and queries.
6.  Do not introduce MediatR.
7.  Avoid unnecessary abstractions and dependencies.
8.  Keep frontend and backend feature organisation aligned where
    practical.
9.  Validate important rules in the backend, even when the frontend also
    validates input.
10. Keep AI functionality separate from deterministic study-planning and
    academic calculations.
11. Implement and test features incrementally.
12. Do not silently change established business rules.

## 12. Overall Product Vision

Study Buddy should function as an adaptive personal academic assistant.

It should help the student decide **what to study, when to study it, how
well they understand it, and what needs attention next**.

The central idea is that academic progress should be measured by
demonstrated understanding and completed learning---not simply by hours
spent at a desk.

The planner, progress tracker, assessment manager, revision system,
academic resources, and local AI assistant should work together while
remaining separate enough that the core application continues to
function reliably when external integrations or AI services are
unavailable.
