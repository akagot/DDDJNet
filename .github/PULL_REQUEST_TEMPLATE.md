# Pull Request

Thanks for contributing to DDDJNet! 🎉

Please fill in the sections below. **Tip:** check the [Contributing Guide](../../CONTRIBUTING.md) before submitting.

---

## 📋 What does this PR do?

<!-- Brief description of the change -->

## 🔗 Related issue(s)

<!-- Link to the issue(s) this PR fixes or relates to -->
Closes #___
Related to #___

## 📸 Screenshots (if applicable)

<!-- Add before/after screenshots for UI changes -->

## ✅ Checklist

### Code

- [ ] `dotnet build` passes with **zero warnings**
- [ ] `dotnet test` passes
- [ ] `dotnet format` produces no diff
- [ ] New code follows DDDJNet coding conventions
- [ ] Public APIs have **XML documentation in Chinese**
- [ ] No new dependency without discussion

### DDD Layer Discipline (most important ⚠️)

- [ ] Domain layer has **zero** infrastructure dependencies
- [ ] No `DbContext` / EF Core code in Application or Domain layer
- [ ] No business rules in Infrastructure layer
- [ ] Aggregate invariants are protected by domain methods
- [ ] No setter exposes internal state directly

### Tests

- [ ] Added/updated unit tests for new behavior
- [ ] Test names read like sentences
- [ ] Tests use `IDateTimeProvider` instead of `DateTime.Now`

### Documentation

- [ ] Updated relevant docs (`docs/`, `README.md`, etc.)
- [ ] Added/updated CHANGELOG entry (if user-facing)
- [ ] Added/updated XML comments

### Commit

- [ ] Commit messages follow [Conventional Commits](https://www.conventionalcommits.org/)
- [ ] Subject is in **Chinese** (or English for typo-only PRs)
- [ ] One logical change per commit

## 🧪 How to test

<!-- Describe how reviewers can verify the change -->

```bash
# Commands to run
```

## 🤔 Design notes

<!-- Any non-obvious decisions, alternatives considered, future work -->
