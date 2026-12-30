# Release notes

What changed, what it is compatible with, and where it is going.

<SectionCards :items="[
  { tag: 'Release', title: '0.1.0 — the first release', text: 'Everything in it, by area: the foundation, the controls, validation, the charts and the documentation. Not yet published.', link: '/releases/0.1.0' },
  { tag: 'Reference', title: 'Changelog', text: 'The terse, complete list, as it is kept in the repository.', link: '/releases/changelog' },
  { tag: 'Planning', title: 'Compatibility', text: 'The .NET and Avalonia versions, and the platforms each part is built for.', link: '/releases/compatibility' },
  { tag: 'Planning', title: 'Versioning and upgrading', text: 'What counts as public API, and what a version number promises.', link: '/releases/versioning' },
  { tag: 'Planning', title: 'Roadmap and known gaps', text: 'What is deliberately not here yet, and the reasoning for each.', link: '/releases/roadmap' },
]" />

## Where things stand

**Nothing has been published.** The package version in the repository is `0.1.0` and no `v*` tag has
been pushed, so there is no release on NuGet yet. Publishing is a single step — pushing a tag such as
`v0.1.0` runs the tests, packs the library and pushes it — and the release notes on this site are
written ahead of it, so they describe exactly what that tag will contain.

That also means the notes are accurate *now*, in a way release notes written afterwards from memory
would not be: every item is in the repository, and every item is covered by the test suite or by a
figure this site renders from the real control.

## How to read a release

Each release page is organized by **area**, not by date, because the question you arrive with is
usually "did anything change in the controls I use?" rather than "what happened in March?". Within an
area, new controls come first, then changes to existing ones, then fixes.

Three labels are used throughout:

| Label | Meaning |
| --- | --- |
| **New** | A control, property, or capability that did not exist. |
| **Changed** | Something that existed and now behaves differently. In 0.x, read these carefully. |
| **Fixed** | Something that did not do what its documentation said. Each one says what was wrong. |

## Staying informed

The [blog](/blog/) carries the longer story behind notable changes — why a decision was made, and what
was found along the way. The [changelog](/releases/changelog) is the same list as the repository's
`CHANGELOG.md`, which is the version that ships in the repository.
