# Findings from the consumer verification app

These are observations to investigate during the manual release pass, not changes to Millwork.

| Component / platform | Observation | Reproduction / status |
| --- | --- | --- |
| Android host | The SDK warns that native SkiaSharp 2.88.9 libraries do not support 16 KB page sizes. | Build succeeds. Device compatibility on systems requiring 16 KB pages needs verification. This dependency comes through Avalonia's Android packages. |

The property checklists remain available for your manual results. Add issue links, package version,
platform/device details, and reproduction steps here as you find further problems.
