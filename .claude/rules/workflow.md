# Workflow

- Make minimal, focused changes; do not refactor unrelated code in the same change.
- One logical change per commit, with an imperative-mood message explaining *why*.
- When unsure between two designs, present both with trade-offs and ask before implementing.
- Never commit or push directly to the default branch (`master`/`main`). All work happens on a `feature/graph-library-x.y.z` branch where x.y.z is next version's semantic versioning.
- Milestones are used to track the progress of the project.
- Each new functionality is built milestone by milestone. The first milestone in a new feature branch has the number following last commit's last milestone in the master branch.
- The branch lands on the default branch only through a reviewed pull request. Enforce this with branch protection (require a PR, disallow direct pushes, require the squash-merge strategy) so it can't be bypassed by accident.
- Merge by squash so each feature arrives as a single logical commit on the default branch, consistent with the "one logical change per commit" rule above; the squash commit message keeps the imperative, why-focused form.
- Every feature branch is reviewed with the `code-review` skill, on the Fable model at `high` effort, after its milestones are complete and `dotnet test` is green, and before its pull request is opened:
    - The review covers the branch's diff against the branch it was cut from: `master`, or the previous feature branch when branches are stacked, so each branch's review covers only its own work.
    - The implementer spawns a `general-purpose` subagent with the `fable` model and `high` effort, whose only job is to invoke the skill with `high <base>...feature/graph-library-x.y.z` and return its findings, changing nothing. The skill runs on the model of whoever invokes it, and without a level it reuses the last one typed, so invoking it directly guarantees neither setting.
    - The implementer then fixes the real findings under the usual rules (a behaviour fix gets its failing test first; one logical change per commit) and commits them, so the pull request shows the finished branch.
    - When the first review led to any commit, a second pass runs the same way on the updated branch, so the fixes themselves are reviewed. Its real findings are fixed and committed like the first pass's. There is no third pass unless the maintainer asks for one.
    - The pull request description says that the review ran, how many passes it took, and lists any finding left unfixed as a deliberate deviation, with the reason.
    - The skill never replaces the reviewed pull request that the default branch requires.
- Update this file when a new convention or correction is established.
