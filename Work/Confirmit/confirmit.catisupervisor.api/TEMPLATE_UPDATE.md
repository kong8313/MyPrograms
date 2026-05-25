# Template Update Guide

This file contains application-specific guidance for the template update process.
The generic template update instructions and merge rules are maintained centrally in the
dev-env repository under `.windsurf/skills/update-template/`.

## How to Update

1. Open this application repository in Windsurf
2. In the Cascade chat panel, ask to **"update from template"**
3. Cascade will invoke the `update-template` skill, which analyzes
   template changes and applies them surgically, preserving your customizations

The skill is distributed automatically via the dev-env profile scripts to
`~/.codeium/windsurf/skills/`.

## Application-Specific Notes

Add any application-specific template update notes below. These override or supplement
the generic merge guidance in the skill's reference files.

For example:
- Files that should never be overwritten by the template
- Custom merge rules for files unique to this application
- Known issues or workarounds when updating this specific application
