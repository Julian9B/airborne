# Git conventions

## Workflow
- Create a new branch for each feature, bug fix, or task, based on the `main` branch, unless explicitly instructed to bypass this rule.
- To merge a branch, create a Pull Request (locate `.github/PULL_REQUEST_TEMPLATE.md` and strictly follow the template, following the existing format in English).

## Branch Naming
Format: `<type>/<kebab-case-descriptive-name>`
- Use descriptive names in English.
- Use lowercase letters and hyphens only.
- Must start with a valid type (`feat/`, `fix/`, `hotfix/`, `chore/`).

### Example:
- ✅ Right: `feat/vehicle-customization-system`
- ❌ Wrong: `SystemDostosowaniaPojazdu`

## Commit Message Format
Format: `<type>(<optional-scope>): <short descriptive summary>`
- Use descriptive names in English.
- Use the imperative mood in lowercase.
- Allowed types:
  - `feat`: A new feature or gameplay mechanic
  - `fix`: A bug fix
  - `refactor`: Code restructuring without changing behavior
  - `perf`: Performance improvements
  - `docs`: Documentation updates
  - `chore`: Build scripts, package updates, project settings, or CI changes
  - `style`: Code formatting, missing semi-colons, etc. (no functional changes)
- If needed, include a description after a blank line, written in full sentences in the imperative mood.

### Example
- ✅ Right:
```
fix(ui): resolve buttons alignment

Update button prefab to use proper anchor settings.
```
- ❌ Wrong:
```
Fixed-buttons_alignment
zaktualizowano prefab przycisku, aby używał właściwych ustawień kotwiczenia
```