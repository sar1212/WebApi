# Clean Code

Write code for humans first: easy to read, understand and maintain.

Follow these principles (based on Robert C. Martin, *Clean Code*) in all new or changed code.

## Meaningful names
- Names reveal intent: `activeUsers`, not `list1`; `elapsedDays`, not `d`.
- Classes and types are nouns (`OrderService`); methods are verbs (`CalculateTotal`).
- Avoid abbreviations, single letters (except short loop indexes) and misleading names.
- Use one word per concept across the codebase: don't mix `Get` / `Fetch` / `Retrieve`.
- No magic numbers or strings: give them a named constant (`MinPasswordScore = 3`).

## Functions
- Small, and do one thing. If you can extract a meaningful sub-function, it does more than one.
- One level of abstraction per function: don't mix high-level flow with low-level details.
- Few parameters (ideally 0–2, at most 3). More than that → group them in an object.
- No hidden side effects: a function named `CheckPassword` must not also save or log in.
- Prefer early returns (guard clauses) over deep nesting.

## Comments
- Code should explain itself; a comment is needed only when the code can't.
- Comments explain *why*, not *what*.
- No commented-out code, no noise comments (`// constructor`), no outdated comments.

## Formatting
- Consistent formatting and indentation throughout the project.
- Related code stays close together; separate concepts with a blank line.
- Declare variables close to where they are used.
- Order a class top-down: fields, constructor, public methods, then private helpers.

## Classes
- Single Responsibility: a class has one reason to change.
- Keep classes small and cohesive; depend on abstractions (interfaces), not concrete classes.

## Error handling
- Use exceptions, not error codes or magic return values.
- Don't swallow exceptions: handle them meaningfully or let them propagate.
- Write error messages that say what went wrong and with which value.

## General
- DRY: don't duplicate logic; extract it.
- KISS: choose the simplest solution that works.
- YAGNI: don't write code for needs that don't exist yet.
- Boy Scout Rule: leave the code a little cleaner than you found it.
