# Contributing to AIRBORNE

Thank you for your interest in contributing! AIRBORNE is a hobby project in active development, so priorities and features may change.

## Reporting bugs and suggesting features

Please use the repository's issue forms to [report a bug](https://github.com/Julian9B/airborne/issues/new?template=bug_report.yml) or [suggest a feature](https://github.com/Julian9B/airborne/issues/new?template=feature_request.yml). Include enough detail to help reproduce a bug or understand the need behind a feature. If your issue does not fit either form, you can open a blank issue.

## Setting up the project

The project uses **Unity 6000.3.24f1**. Open it with this version of the Unity Editor to avoid unintended project changes.

Some external assets are not stored in this repository. See the installation instructions in [README.md](README.md) for information about required packages. Do not add assets or packages unless their licenses permit redistribution.

## Making changes

1. Create a branch based on the latest `main` branch.
2. Keep changes focused and organized into logical commits.
3. Make changes to Unity scenes, prefabs, and other Unity assets in the Unity Editor.
4. Preserve `.meta` files. When moving or renaming an asset, move or rename its `.meta` file as well.
5. Do not include temporary files, local editor settings, or generated files that should be ignored by Git.
6. Check the licenses of new dependencies and external assets, and update `Assets/Credits/CREDITS.md` when needed.
7. For contributions to the game or its development, add your name or preferred nickname and GitHub profile link to the `GAME CREATORS` section of [`Assets/Credits/CREDITS.md`](Assets/Credits/CREDITS.md), under the relevant contribution area. Follow the existing HTML link format, for example: `- <a href="https://github.com/your-username">Your Name</a>`.

## Testing

Before opening a pull request:

- Open the project in Unity 6000.3.24f1 and check for import or compilation errors.
- Test the changed functionality in the Editor or in the game.
- Add and run relevant Unity tests, if possible for the affected area. Automated tests are under `Assets/_Project/Tests`. In Unity, open **Window > General > Test Runner**, select **EditMode** or **PlayMode** and run the relevant tests, or **Run All** for all tests in that mode.

## Pull requests

Submit changes through a pull request targeting `main`; do not push directly to `main`. GitHub provides a pull request template to help describe the change consistently. Complete the relevant sections and checklist:

- Explain the purpose and scope of the change.
- List the tests or manual checks performed and the Unity version used. If a relevant test could not be run, explain why.
- Note any impact on scenes, prefabs, assets, dependencies, or project configuration.
- Include screenshots or a short recording for changes that affect the game's appearance or behavior.

Please respond to review feedback and resolve open review conversations before your changes can be merged.
