# Desynchronized: Tales and News (Continued) GitHub Copilot Instructions

## Mod Overview and Purpose

**Desynchronized: Tales and News (Continued)** is a RimWorld mod that aims to make information spreading among colonists more realistic by simulating a desynchronization of understanding. The mod updates and continues the work of the original **Desynchronised: Tales and News** mod by Vectorial1024. It introduces various features to enhance the realism of news dissemination within the colony, such as limiting news to events happening within the colonists' immediate vicinity and adding support for different types of news, including butchering events and trait value news.

## Key Features and Systems

### News Spreading Mechanism
- **Location-Based Information**: Colonists generally do not react to events that happen "off-map," meaning news events must be within the map they are in.
- **Chance of News Sharing**: Colonists have a moderate chance to spread news about past events during chats and talks with each other.
- **Importance of News**: Colonists may find some news more "important" to themselves; they will be more likely to spread them.

### Compatibility and Dependencies
- **Required Mod**: HugsLib (should be placed below HugsLib in the mod list)
- **Incompatibility with RuntimeGC-mods**: May remove pawns from history, affecting news events.

### Additional Features
- **Butchered Humanoid News Support**: Added support for news regarding butchering events.
- **Event Visibility**: Option to limit news visibility to pawns in the same room or within a certain range and sight of the event.
- **Trait Value Support**: Added support for news regarding trait value changes.

## Coding Patterns and Conventions

### C# Coding Standards
- **Naming Conventions**: Use PascalCase for class names, methods, and properties; camelCase for local variables.
- **Comments**: Provide clear comments for complex logic, especially in patch methods.
- **Error Handling**: Ensure proper error handling, especially in patches that interact with other mods.

### XML Integration
- **XML Structure**: Follow the RimWorld XML structure guidelines for defining new definitions.
- **Consistency**: Maintain consistency in XML attribute names and values across different files.
- **Validation**: Validate XML files using RimWorld's def validation tools.

## Harmony Patching

### Patching Patterns
- **Prefix and Postfix**: Use Harmony's `Prefix` and `Postfix` attributes to modify method behavior.
- **Prepare Method**: Use the `Prepare` method to check conditions before applying patches.
- **Static Methods**: Use static methods where appropriate to maintain clean and efficient code.

### Example Patch
csharp
using HarmonyLib;
using RimWorld;
using Verse;

namespace Desynchronized.Compatibility.Psychology
{
    [HarmonyPatch(typeof(TaleNewsPawnDied), nameof(TaleNewsPawnDied.TryProcessAsExecutionEvent))]
    public static class TaleNewsPawnDied_TryProcessAsExecutionEvent
    {
        [HarmonyPrefix]
        public static bool Prefix(ref Tale tale, ref bool __result)
        {
            // Custom logic before the original method
            return true; // Return true to allow the original method to run
        }

        [HarmonyPostfix]
        public static void Postfix(Tale tale)
        {
            // Custom logic after the original method
        }

        [HarmonyPrepare]
        public static bool Prepare()
        {
            // Custom logic to prepare the patch
            return true; // Return true to apply the patch
        }
    }
}


### Harmony Version
Ensure that the Harmony version used in the mod is compatible with the version of RimWorld being used.

## Suggestions for Copilot

### General Suggestions
- **Code Snippets**: Generate code snippets for patch methods, including `Prefix`, `Postfix`, and `Prepare`.
- **XML Templates**: Provide XML templates for defining new definitions, such as `StatDef`, `ThoughtDef`, and `PawnColumnDef`.
- **Error Handling**: Generate error handling templates for patch methods.
- **Documentation**: Provide documentation for new patch methods and XML definitions.

### Specific Suggestions
- **Patch Example**: Generate a patch method example for a specific RimWorld method.
- **XML Example**: Generate an XML definition example for a specific type, such as a `ThoughtDef`.
- **Compatibility Check**: Generate a compatibility check script for verifying mod compatibility with other mods.
- **Feature Implementation**: Generate feature implementation examples, such as adding support for new news types.

By following these guidelines and suggestions, contributors can effectively use GitHub Copilot to enhance the Desynchronized: Tales and News (Continued) mod, ensuring that the code remains clean, efficient, and well-maintained.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Temporary files

- Do not create temporary files, build output, test artifacts, or Copilot session
  folders inside the mod root.
- Store temporary artifacts under `%USERPROFILE%\CopilotTemp\[modname]`.
- Direct build and test output there as well, without changing project settings.
- Clean up task-specific temporary artifacts when finished.

## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- When mentioning SonarQube issues, automatically use the SonarQube MCP service to fetch and address issues instead of making inferred fixes without querying SonarQube first.
- When mentioning the rimworld log, automatically use the Rimworld MCP service to fetch the log.

