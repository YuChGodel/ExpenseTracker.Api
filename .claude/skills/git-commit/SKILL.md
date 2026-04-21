---
name: git-commit
description: Use this skill when the user wants to create a git commit. Analyzes staged and unstaged changes, formulates a meaningful commit message, and commits.
allowed-tools: Bash, Read, Glob, Grep
---

## Git Commit Skill

Your job: inspect the current changes, write a concise commit message that explains **why** (not just what), stage the right files, and commit.

### Step 1 — Understand the changes

Run these in parallel:

```bash
git status
git diff HEAD
git log --oneline -5
```

Use `git diff HEAD` (not just `git diff`) so you see both staged and unstaged changes together.

### Step 2 — Decide what to stage

- If the user specified which files to commit, stage only those.
- Otherwise stage all modified tracked files with `git add -u`.
- Never stage: `.env`, secrets, binaries, build output (`bin/`, `obj/`, `dist/`, `__pycache__/`).
- If you see anything that looks like credentials or secrets in the diff, stop and warn the user.

### Step 3 — Write the commit message

Format:

```
<type>: <short summary in imperative mood, ≤72 chars>

<optional body — only when the why is non-obvious>
```

Types: `feat`, `fix`, `refactor`, `test`, `docs`, `chore`, `style`

Rules:
- Imperative mood: "add expense endpoint" not "added" or "adding"
- Summary line ≤ 72 characters
- No period at the end of the summary line
- Body only when the summary alone doesn't explain the motivation
- Do NOT mention file names in the summary unless the change is limited to one file and the name is meaningful
- Do NOT reference task numbers or internal ticket IDs unless the user asks

Examples of good messages:
```
feat: add date-range filter to expenses endpoint
fix: return 404 when expense id not found instead of 500
refactor: extract api key validation into middleware
test: cover InMemoryExpenseRepository CRUD operations
chore: update dotnet target framework to net9.0
```

### Step 4 — Commit

```bash
git commit -m "$(cat <<'EOF'
<type>: <summary>

<body if needed>
EOF
)"
```

### Step 5 — Confirm

Run `git log --oneline -1` and show the user the resulting commit hash and message.

### Edge cases

- **Nothing to commit**: Tell the user and stop.
- **Merge conflicts present**: Warn the user, do not commit.
- **Pre-commit hook fails**: Show the hook output, fix the underlying issue if it's clear, then retry with a NEW commit (never `--amend` or `--no-verify`).
- **Untracked new files**: Ask the user whether to include them before staging.
