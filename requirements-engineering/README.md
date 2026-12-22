# Requirements Engineering

Use this skill to turn conversational requirements into work that a product owner, designer, developer, or tester can check. The skill works from supplied text and does not require a particular model, framework, or external service.

[Read the full instructions](ai-requirements-engineering/SKILL.md) · [Download the portable package](https://github.com/Cata-Lnitc/ai-skills/raw/refs/heads/main/requirements-engineering/智能需求工程.skill) · [Browse the skill folder](ai-requirements-engineering)

## Choose a way to use it

| Your assistant accepts | What to do |
| --- | --- |
| A compatible `.skill` archive | Import the portable package. It contains one folder with one `SKILL.md`. |
| A folder with `SKILL.md` | Copy [the skill folder](ai-requirements-engineering) into your assistant's skill location. The optional [interface metadata](ai-requirements-engineering/agents/openai.yaml) supplies a Chinese display name and a starter prompt for clients that read it. |
| Plain text or attached documents | Attach the [instructions](ai-requirements-engineering/SKILL.md) or copy the body below the metadata block. Ask the assistant to apply them to your request and specify the output language. |

The original instructions mention Cursor, Codex, Claude Code, and Trae as destinations for coding prompts. Import formats and discovery vary by client. The examples below can also be used in a general chat assistant with the instructions attached.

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

The [original project](https://github.com/Cata-Lnitc/ai-requirements-engineering) is maintained separately. This edition retains all eleven sections of the [source package](https://github.com/Cata-Lnitc/ai-requirements-engineering/blob/ed14fe18db628a1547161e9e48638fd5b08eca03/ai-requirements-engineering/ai-requirements-engineering.skill), with a Chinese title, description, and compatibility note. The portable package and the expanded folder contain identical instructions.

[Back to the collection](../README.md)
