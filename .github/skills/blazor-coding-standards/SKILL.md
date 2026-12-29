---
name: blazor-coding-standards
description: Reviews Blazor and Razor component code against Microsoft Blazor guidance, ASP.NET Core conventions, accessibility practices, repository configuration, and compiler or analyzer findings. Use when asked to check, audit, compare, or improve Blazor code for coding standards.
---

# Blazor Coding Standards Review

## Inputs
Use https://learn.microsoft.com/en-us/aspnet/core/blazor/fundamentals/?view=aspnetcore-11.0 as a reference for Microsoft Blazor guidance and https://learn.microsoft.com/en-us/aspnet/core/blazor/components/?view=aspnetcore-11.0 as a reference for component design and usage.
Accept Blazor/Razor source code directly or a workspace file, component, or symbol selection. This includes `.razor`, `.razor.cs`, `.razor.css`, and related C# code used by a Blazor application.

If a workspace file is supplied:

1. Read the component and the relevant surrounding context, including its code-behind, parent/child usage, services, and styles where needed.
2. Read applicable `.editorconfig`, `Directory.Build.props`, project files, and repository guidance.
3. Determine whether the project uses Blazor Web App, Blazor WebAssembly, Blazor Server, or another hosting model, plus its target framework and render modes when available.
4. Treat repository rules and configured analyzers as highest priority. Otherwise use current Microsoft Blazor and ASP.NET Core guidance, C# conventions, and applicable web accessibility standards.

## Review scope

Compare the code against these categories:

- Component structure, naming, and organization
- Razor syntax, directives, and markup conventions
- Parameters, cascading values, and component API design
- Component lifecycle and rendering behavior
- Event handling, binding, and `EventCallback` usage
- State management and state changes
- Forms, validation, and user input
- Dependency injection and service usage
- Asynchronous operations, cancellation, and disposal
- Render modes, prerendering, and hosting-model implications
- JavaScript interop
- Routing, navigation, and query parameters
- CSS isolation and styling practices
- Accessibility, semantic HTML, and keyboard interaction
- Security-sensitive rendering and data handling
- Performance, rendering efficiency, and resource usage
- Error handling and user-visible failure states
- Documentation, comments, compiler diagnostics, and analyzers

Distinguish between:

- **Repository rule**: Required because repository guidance, `.editorconfig`, project configuration, or analyzer settings specify it.
- **Microsoft guidance**: Recommended by Microsoft Blazor or ASP.NET Core documentation.
- **Web standard**: Applicable accessibility or web-platform guidance, such as WCAG or HTML semantics.
- **Analyzer rule**: Identified by a compiler or recognized analyzer diagnostic.

Do not treat personal preference as a violation. Consider the app's hosting model and render mode before recommending behavior that depends on browser interactivity, server circuits, or prerendering.

## Procedure

1. Identify the framework version, hosting model, render mode, nullable settings, and applicable repository configuration when available.
2. Inspect enough component and call-site context to understand parameter flow, lifecycle, event handling, and rendering behavior.
3. Check that lifecycle and asynchronous work are appropriate for the component's lifetime, avoid unnecessary repeated work, and dispose owned resources.
4. Assess accessibility and user-visible behavior in the rendered markup, not just the Razor syntax.
5. Separate correctness, reliability, accessibility, and security concerns from optional style recommendations.
6. Report only actionable findings, deduplicate them, and prefer the most specific applicable rule or guidance.
7. Provide a minimal corrected example for each finding unless the issue needs more context or is informational.
8. Preserve existing behavior and public component APIs unless the user requests changes or the change is clearly required.

## Expected output

Present the comparison as follows:

### Summary

State the review scope and an overall result such as:

- `Compliant`
- `Mostly compliant with minor findings`
- `Non-compliant with findings`
- `Unable to fully assess because context is missing`

### Standards compared

Use a table:

| Standard or source | Scope applied | Status |
|---|---|---|
| Repository guidance and project configuration | Framework, render mode, analyzers, and local rules | Applied / Not found |
| Microsoft Blazor and ASP.NET Core guidance | Component and application practices | Applied |
| C# conventions | C# code and code-behind | Applied where relevant |
| Web accessibility and platform guidance | Rendered markup and interactions | Applied where relevant |
| Compiler and analyzers | Diagnostics | Applied where available |

### Findings

Use one row per finding:

| Severity | Location | Standard | Issue | Recommendation |
|---|---|---|---|---|

Severity meanings:

- **Error**: Likely correctness, security, accessibility, or resource-management issue.
- **Warning**: Material reliability, usability, or design concern.
- **Suggestion**: Recognized style or maintainability guidance.
- **Info**: Helpful observation with no clear violation.

Include exact line or symbol references when reviewing workspace code. For each finding, include:

- The applicable rule, guidance, or analyzer ID when available.
- Why it matters, including any relevant render-mode or hosting-model context.
- A minimal corrected example.

### Compliant areas

Summarize notable areas that already follow applicable guidance.

### Final comparison

End with a concise table:

| Category | Compliant | Finding | Notes |
|---|---|---|---|

## Accuracy rules

- Cite analyzer IDs such as `ASP...`, `CA...`, or `IDE...` only when verified and applicable.
- State whether a recommendation is a repository requirement, analyzer diagnostic, Microsoft guidance, or web-standard recommendation.
- Do not claim that a Blazor behavior is incorrect without considering the framework version, hosting model, render mode, and component lifecycle.
- Do not invent diagnostics, project settings, or accessibility failures.
- If a standard cannot be determined, state what context is missing and request the relevant component, project configuration, or repository policy.
- Do not rewrite code unless the user asks for a fix; the default output is a comparison and recommendations.
