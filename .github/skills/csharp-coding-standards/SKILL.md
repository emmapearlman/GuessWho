---
name: csharp-coding-standards
description: Reviews C# code against recognized standards, including Microsoft C# coding conventions, .NET naming and design guidelines, .editorconfig settings, and compiler or .NET analyzer findings. Use when asked to check, audit, compare, or improve C# code for coding standards.
---

# C# Coding Standards Review

## Inputs
Use https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions as a reference for Microsoft C# coding conventions and https://learn.microsoft.com/en-us/dotnet/standard/design-guidelines/ as a reference for .NET naming and design guidelines.

Accept C# source code directly or a workspace file or symbol selection.

If a workspace file is supplied:

1. Read its surrounding project context, including any `.editorconfig`, `Directory.Build.props`, and `.csproj` files that apply.
2. Use repository rules, nullable settings, language version, and analyzer configuration as the highest-priority standards.
3. Fall back to recognized standards from Microsoft C# coding conventions and .NET Framework Design Guidelines.

## Review scope

Compare the code against these categories:

- Naming conventions
- Formatting and indentation
- Layout and organization
- Variable and field declarations
- Expression and control-flow style
- Type design and API shape
- Exception handling
- Async and cancellation usage
- LINQ usage
- Nullability
- Resource disposal
- Security-sensitive patterns
- Performance-sensitive patterns
- Documentation and comments
- Compiler and analyzer diagnostics

Distinguish between:

- **Repository rule**: Required because `.editorconfig`, project configuration, or existing repository conventions specify it.
- **Microsoft convention**: Recommended by Microsoft C# coding conventions.
- **Design guideline**: Guidance from .NET naming and API design guidelines.
- **Analyzer rule**: Identified by a compiler or recognized .NET analyzer diagnostic.

Do not report style preferences as violations when no applicable repository or recognized standard supports them.

## Procedure

1. Identify the target framework, language version, nullable mode, and applicable repository configuration.
2. Inspect the complete code context needed to assess the finding, including relevant type or method declarations.
3. Compare behavior-preserving style and formatting separately from correctness and API design.
4. Report only actionable findings.
5. Deduplicate findings and prefer the most specific recognized rule.
6. Provide a corrected C# example for each finding unless the change would require more context or is purely informational.
7. Preserve the existing public API unless the user asks for API changes or an API change is clearly required.

## Expected output

Present the comparison as follows:

### Summary
Use a business like tone, and summarize the scope of the review and the overall result. For example:
State the scope and an overall result such as:

- `Compliant`
- `Mostly compliant with minor findings`
- `Non-compliant with findings`
- `Unable to fully assess because context is missing`

### Standards compared

Use a table:

| Standard or source | Scope applied | Status |
|---|---|---|
| Repository .editorconfig/project rules | Formatting, naming, analyzer settings | Applied / Not found |
| Microsoft C# coding conventions | General C# style | Applied |
| .NET naming and design guidelines | Public APIs and design | Applied where relevant |
| Compiler/.NET analyzers | Diagnostics | Applied where available |

### Findings

Use one row per finding:

| Severity | Location | Standard | Issue | Recommendation |
|---|---|---|---|---|

Severity meanings:

- **Error**: Likely correctness, security, or resource-management issue.
- **Warning**: Material design or reliability concern.
- **Suggestion**: Recognized style or maintainability guidance.
- **Info**: Helpful observation with no clear violation.

Include exact line or symbol references when reviewing workspace code.

For each finding, include:

- The violated or preferred rule name and source.
- Why it matters.
- A minimal corrected example.

### Compliant areas

Summarize notable areas that already follow the applicable standards.

### Final comparison

End with a concise table:

| Category | Compliant | Finding | Notes |
|---|---|---|---|

## Accuracy rules

- Cite an analyzer rule ID when one is available, such as `CA...` or `IDE...`.
- State when a recommendation is conventional guidance rather than an enforced rule.
- Do not claim that a pattern is non-compliant solely because of personal preference.
- Do not invent diagnostics or repository configuration.
- If a standard cannot be determined, say that context is missing and ask for `.editorconfig`, project configuration, or a policy document.
- Do not rewrite code unless the user requests a fix; the default output is a comparison and recommendations.
