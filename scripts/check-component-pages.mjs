import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..')
const directory = path.join(root, 'docs/components')
const failures = []
const tableHeadings = {
  Properties: 'Property|Type|Default|Description',
  Methods: 'Method|Returns|Description',
  Events: 'Event|Arguments|Description',
  Styling: 'Token or style target|Purpose',
}
const files = fs.readdirSync(directory).filter(file => file.endsWith('.md') && file !== 'index.md')
for (const file of files) {
  const text = fs.readFileSync(path.join(directory, file), 'utf8')
  // Code samples can contain Markdown headings; only inspect document headings.
  const document = text.replace(/^\s*```[^\n]*\n[\s\S]*?^\s*```\s*$/gm, '')
  const sections = [...document.matchAll(/^## (.+)$/gm)].map(match => match[1].trim())
  const expected = sections.includes('Usage notes') ? ['Overview', 'Examples', 'Usage notes', 'API'] : ['Overview', 'Examples', 'API']
  if (sections.join('|') !== expected.join('|')) failures.push(`${file}: use ${expected.join(' → ')}; API must be last.`)
  const api = document.slice(document.lastIndexOf('\n## API'))
  const categories = [...api.matchAll(/^### (.+)$/gm)].map(match => match[1].trim())
  if (categories.join('|') !== 'Properties|Methods|Events|Styling') failures.push(`${file}: API must contain Properties → Methods → Events → Styling.`)
  for (const category of ['Properties', 'Methods', 'Events', 'Styling']) {
    const body = api.split(`### ${category}`)[1]?.split(/^### /m)[0] ?? ''
    // The states and theme resources are written by the documentation tests. A page adds a table of its own only when
    // there is more to say.
    if (category === 'Styling' && /^#### (States|Theme resources)$/m.test(body)) {
      const own = /^(\|.+\|)\s*\n\|[ \-|]+\|/m.exec(body.split('<!-- styling-tables')[0])
      if (!own) continue
    }
    const table = /^(\|.+\|)\s*\n\|[ \-|]+\|/m.exec(body)
    if (!table) failures.push(`${file}: ${category} needs a table, including an explicit empty-state row when it has no members.`)
    else if (table[1].slice(1, -1).split('|').map(cell => cell.trim()).join('|') !== tableHeadings[category])
      failures.push(`${file}: ${category} table columns must be ${tableHeadings[category].split('|').join(', ')}.`)
  }
  if (/<Api\b/.test(document)) failures.push(`${file}: keep API reference tables in the final API section.`)
}

// Every member Millwork declares on a component, or on a Millwork type it derives from, has to be on its page.
// The names come from the class reference, which is generated from the library.
const reference = {}
const classes = path.join(root, 'docs/csharp')
for (const file of fs.readdirSync(classes).filter(file => file.endsWith('.md'))) {
  const text = fs.readFileSync(path.join(classes, file), 'utf8').replaceAll('\r\n', '\n')
  const name = /^# (\S+) (?:Class|Record)$/m.exec(text)?.[1]
  if (!name) continue
  const members = section => [...(text.split(`\n## ${section}\n`)[1]?.split('\n## ')[0] ?? '').matchAll(/^\| `([A-Z]\w+)[^\n]*/gm)]
    // Protected and static members are for the class page, and inherited ones are read from the page that declares them.
    .filter(match => !/millwork-access|millwork-from/.test(match[0])).map(match => match[1])
  reference[name] = {
    bases: [...(/\*\*Inheritance:\*\*(.*)/.exec(text)?.[1] ?? '').matchAll(/\[(\w+)\]\(\/csharp\//g)].map(match => match[1]),
    Properties: members('Properties'), Methods: members('Methods'), Events: members('Events'),
  }
}

const values = ['Values', 'ClearValues', 'SetValues', 'TryGetValue']
const zoom = ['EnableZoom', 'EnableBrushSelection', 'ResetView', 'SetView', 'Zoom', 'RegionSelected', 'ViewChanged']
const password = ['IsPassword', 'IsPasswordRevealed', 'Mask', 'ShowRevealButton', 'UnmaskedText', 'Conceal', 'Reveal', 'ToggleReveal', 'RevealChanged']
// Inherited members that do nothing on a component, or have no use there.
const leftOut = {
  BoxPlot: [...values, ...zoom], BubbleMap: [...values, ...zoom], HeatMap: values, ScatterPlot: values,
  RadarChart: zoom, PieChart: ['TooltipMode'],
  NumericField: password, SearchBar: password, TextArea: password,
}
const typeOfPage = {
  'checkbox': 'CheckBox', 'otp-field': 'OtpField', 'context-menu': 'ContextMenu', 'date-time-field': 'DateTimeField', 'pull-to-refresh': 'PullToRefresh',
  'slide-to-confirm': 'SlideToConfirm', 'temporal-ranges': 'DateRangeField', 'toast-host': 'ToastHost',
  'tree-select': 'TreeSelect', 'composition-helpers': 'ButtonGroup',
}
for (const file of files) {
  const text = fs.readFileSync(path.join(directory, file), 'utf8').replaceAll('\r\n', '\n')
  const type = typeOfPage[file.slice(0, -3)] ?? /^# (.+)$/m.exec(text)[1].replace(/[^A-Za-z0-9]/g, '')
  if (!reference[type]) { failures.push(`${file}: no class page for ${type}.`); continue }
  const api = text.slice(text.lastIndexOf('\n## API'))
  for (const category of ['Properties', 'Methods', 'Events']) {
    const table = api.split(`\n### ${category}\n`)[1]?.split('\n### ')[0] ?? ''
    const listed = new Set([...table.matchAll(/^\| ([^|]+)\|/gm)].flatMap(match => match[1].match(/\w+/g) ?? []))
    const missing = [...new Set([...reference[type].bases, type])].flatMap(name => reference[name]?.[category] ?? [])
      .filter(member => !listed.has(member) && !leftOut[type]?.includes(member))
    if (missing.length) failures.push(`${file}: ${category} leaves out ${[...new Set(missing)].join(', ')}.`)
  }
}

if (failures.length) {
  console.error(failures.join('\n'))
  process.exitCode = 1
} else console.log(`Component page structure verified (${files.length} pages).`)
