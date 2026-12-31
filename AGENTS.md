# AI Agent Guidelines

## 1. Project Overview

AIRBORNE is a 3D airship simulation game, developed using Unity and C#, aiming to find a balance between realistic physics and fun gameplay.

## 2. Project Structure
The codebase is located in the `Assets/` directory, with the following structure:

- `_Project/Core/` - Core game systems.
- `_Project/_Features/` - Individual gameplay scripts, prefabs and assets, organised by feature.
- `_Project/UI/` - User interface assets and logic.
- `_Project/Scenes/` - Unity scenes.
- `_Project/Deployment/` - Files useful in deployment.
- `_Project/Tests/` - Edit-mode and play-mode tests.
- `Plugins/` - Third-party plugins and assets.
- `Credits/` - Credits for third-party assets and plugins.

## 3. Tech Stack
- Unity 6000.3.24f1 (Built-in Render Pipeline)
- C# 9.0

## 4. Code Style
**Always** reference the [docs/cs-conventions.md](docs/cs-conventions.md) file for detailed C# coding conventions.

## 5. Git Conventions
**Always** reference the [docs/git-conventions.md](docs/git-conventions.md) file for detailed Git conventions.

## 6. Boundaries
✅ Always!!!
- **Always** update documentation files, such as `README.md`, `AGENTS.md`, and `Assets/Credits/CREDITS.md`, when adding or modifying features, adding or removing third-party plugins (if the changes make the roadmap, installation instructions, third-party plugins list, or other documentation outdated). Follow the existing format.

❌ Never!!!
- **Never** directly modify or commit `Plugins/` directory. All third-party plugins should be added or updated through the Unity Package Manager or by following the plugin's official installation instructions.
