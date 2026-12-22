# Requirements Engineering

Use this skill to turn conversational requirements into work that a product owner, designer, developer, or tester can check. The skill works from supplied text and does not require a particular model, framework, or external service.

[Read the full instructions](ai-requirements-engineering/SKILL.md) · [Download the portable package](https://github.com/Cata-Lnitc/ai-skills/raw/refs/heads/main/requirements-engineering/智能需求工程.skill) · [Browse the skill folder](ai-requirements-engineering)

## Copy a prompt

Choose one block and paste it into your assistant. The worked example includes all its input. For the other prompts, share your notes first or wait for the assistant to ask. No installation is required.

[Full handoff](#specification-and-handoff) · [Worked example](#worked-example) · [Quick handoff](#quick-handoff)

[A · Specification](#product-specification) · [B · Coding prompt](#coding-prompt) · [C · Tasks](#task-breakdown) · [D · Brief](#one-page-brief)

### Specification and handoff

Use your own notes to get numbered requirements, acceptance checks, and a prompt for the next assistant.

```text
Use ai-requirements-engineering if it is available.
Turn my latest feature request or meeting notes into a specification
and a prompt I can hand to a coding assistant. If I haven't shared the
request yet, ask me to paste it and wait.

Write both deliverables in the language of my request unless I specify
another language. Preserve exact names, labels, numbers, units, and limits.

1. State the user's goal, scope, and exclusions. Describe who can do
   what, which records they can access, and how each action changes
   the data. Give each confirmed requirement an ID.
2. List conflicts and missing decisions separately. Quote both sides of
   a conflict. Label inferences and explain what supports them. Keep
   suggestions out of the acceptance criteria unless I approve them.
3. Tie each requirement to an observable outcome. Include a successful
   case, a failure or denied action, and a relevant boundary case.
4. End with one self-contained coding prompt. Include the confirmed
   rules, what must stay unchanged, the order of work, and how to verify
   the result. Flag anything that needs a decision before work can start.

Use only the context I provide. Do not invent files, APIs, or commands.
Stop after the two deliverables. Do not implement the feature.
```

### Worked example

Paste this into an empty chat. Check whether the answer flags the missing start time and time zone for the 14-day limit.

```text
Write a short requirements brief for the following change.

A sales rep can edit only Draft quotes assigned to them. A manager
can return a Sent quote to Draft by providing a reason. Quotes expire
after 14 days.

List the confirmed rules and open decisions separately. Write three
Given/When/Then scenarios covering a permitted edit, an edit by the
wrong rep, and a manager who submits no reason. For each rejected
action, say what must remain unchanged. Flag any missing information
needed to calculate the exact expiration time.
```

### Quick handoff

Use this shorter version when you need the essentials before an implementation discussion.

```text
Use the ai-requirements-engineering skill if available. Turn the latest
feature request I shared into a concise specification and a standalone
prompt for a coding assistant. If no request is available, ask for it
and wait. Reply in the language of my request unless I say otherwise.

Keep names, numbers, units, permissions, and exclusions exact. Separate
confirmed rules from assumptions and open decisions. Show a successful
case and a rejected action with their expected outcomes. Include only
confirmed rules in the coding prompt and flag any blockers. Do not
write code or make changes.
```

### Product specification

Agree on the scope, roles, rules, and acceptance criteria.

```text
Write a product specification from my latest request, notes, or meeting
transcript. If the source material is missing, ask for it and wait.
Use the language of the source unless I request another language.
Preserve names, field labels, numbers, units, deadlines, and exclusions.

Start with the problem, who it affects, the intended outcome, and what
falls outside the scope. Then work through the following steps.

1. Give each confirmed rule a stable ID such as R-01. Cite the short
   phrase that supports it. Merge duplicates without losing exceptions.
2. For each role, separate permitted actions from the records and fields
   the role can access. Identify any limits that depend on status or time.
3. Walk through each workflow from trigger to outcome. Record the checks,
   state changes, stored values, and what happens on failure or retry.
4. Describe affected screens, data, integrations, and operational risks
   where relevant. Mark proposed fields or interfaces as proposals.
5. Write Given/When/Then scenarios tied to rule IDs. Include a success,
   a denied or failed action, and a boundary case where the rules allow.
   State what must remain unchanged when an action fails.

End with conflicts, inferences, and open decisions in separate lists.
Quote conflicting statements side by side. Explain which decisions
block implementation and which work can proceed. Do not invent policy.
```

### Coding prompt

Generate a single handoff that a coding assistant can use in a fresh session.

```text
Write one self-contained implementation prompt for a coding assistant
based on the latest change request I supplied. If the request is
missing, ask me for it and wait. Write in the language of my request
unless I specify another language. Return only the finished prompt.

Include the goal, confirmed behavior, exact identifiers, numeric limits,
permissions, exclusions, and what must keep working. Include enough
context for the next assistant to work without this conversation.

Include the following steps in the prompt.

- Inspect the authorized project and its local guidance before editing.
  Trace the affected flow through the existing implementation. Reuse
  existing components and check dependencies before changing behavior.
- Identify conflicts, affected modules, data or API changes, and risks.
  Ask for decisions that block safe work. Leave unrelated work intact.
- Implement in small, reversible steps. Preserve authorization checks
  and data integrity. Specify what each step should produce.
- Verify each confirmed rule with a focused check allowed by the project.
  Cover a failure case and any relevant permission or boundary case.
- Report changed files, checks actually run, results, remaining risks,
  and how to roll back the change.

Do not invent a stack, file paths, endpoints, commands, or test results.
Do not grant permission to publish, deploy, or change production data.
```

### Task breakdown

Find dependencies, work that can proceed in parallel, and decisions that block progress.

```text
Turn the latest requirements I shared into an ordered engineering plan.
If I haven't supplied them yet, ask me for the requirements and wait.
Reply in the same language unless I ask otherwise. Keep all names,
numbers, units, access rules, and scope limits intact.

Identify the smallest end-to-end outcome that a user could verify.
Split the work into independently checkable tasks. Use IDs such as
T-01. For each task, give the goal, source rule, prerequisites by ID,
required inputs, scope, deliverable, acceptance check, and main risk.

Order the tasks by dependency. Call out work that can run in parallel.
Separate implementation tasks from decisions that need an owner.
For a blocked task, name the missing decision and what it affects.
Do not invent owners, deadlines, estimates, or technical dependencies.

Finish with a coverage table mapping each confirmed rule to its task IDs
and verification steps. Flag uncovered rules, duplicate work, and cycles.
Keep optional improvements separate from required work.
```

### One-page brief

Summarize a change for a quick decision before choosing a design.

```text
Summarize my latest idea or change request in a one-page brief.
If I haven't shared it yet, ask for it and wait. Use the language of
my request unless I specify another language. Keep exact names,
amounts, units, time limits, and restrictions.

Open with one sentence explaining who needs what and why. Then cover
these points.

- The essential behavior and what is out of scope.
- The key data, who can act on it, and any relevant constraints.
- A successful example and one failure or boundary case, each with
  an observable outcome supported by the request.
- Assumptions, conflicting statements, and up to three questions that
  would change scope, cost, permissions, or acceptance.

If a rule is unclear, say what decision is missing instead of choosing
an answer. Keep the brief concise and omit implementation details
unless I explicitly supplied them as constraints.
```

## Choose a way to use it

| Your assistant accepts | What to do |
| --- | --- |
| A compatible `.skill` archive | Import the portable package. It contains one folder with one `SKILL.md`. |
| A folder with `SKILL.md` | Copy [the skill folder](ai-requirements-engineering) into your assistant's skill location. The optional [interface metadata](ai-requirements-engineering/agents/openai.yaml) supplies a Chinese display name and a starter prompt for clients that read it. |
| Plain text or attached documents | Attach the [instructions](ai-requirements-engineering/SKILL.md) or copy the body below the metadata block. Ask the assistant to apply them to your request and specify the output language. |

The original instructions mention Cursor, Codex, Claude Code, and Trae as destinations for coding prompts. Import formats and discovery vary by client. The prompts above also work in a general chat assistant.

## One request, four outputs

**Input**

> A quote expires after 14 days. Its owner can revise it while it is valid. Once it expires, only a manager can reopen it.

| Ask for | Check that the result covers |
| --- | --- |
| A full specification | The owner and manager roles, the 14-day constraint, state transitions, and denied actions |
| A coding prompt | What to inspect first, which rules to preserve, and how to check that an expired quote cannot be edited |
| A task plan | Dependencies between the data model, permission checks, interface states, and acceptance checks |
| A quick brief | The goal, confirmed rules, and open questions, including when the 14 days start and which time zone applies |

A useful acceptance example is that an owner who tries to edit an expired quote is denied and the quote stays unchanged. The exact expiration boundary still needs a business decision.

## Source and scope

The prompts match the [original project](https://github.com/Cata-Lnitc/ai-requirements-engineering) and its [prompt library](https://github.com/Cata-Lnitc/ai-requirements-engineering/tree/main/ai-requirements-engineering). This edition retains all eleven sections of the [source package](https://github.com/Cata-Lnitc/ai-requirements-engineering/blob/ed14fe18db628a1547161e9e48638fd5b08eca03/ai-requirements-engineering/ai-requirements-engineering.skill), with a Chinese title, description, and compatibility note. The portable package and the expanded folder contain identical instructions.

[Back to the collection](../README.md)
