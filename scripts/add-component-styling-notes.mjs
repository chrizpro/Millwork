// Writes the short explanation above every component page's Styling table, with a selector that names the
// page's real type and, where the table lists a state, one of its real states. `--check` only reports.
import fs from 'node:fs'
import path from 'node:path'
import { fileURLToPath } from 'node:url'

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '..')
const components = path.join(root, 'docs', 'components')
const classes = path.join(root, 'docs', 'csharp')
const marker = '<!-- styling-reference-note -->'
const checkOnly = process.argv.includes('--check')

// Pages about several controls, or whose title is not the name of the type.
const types = {
  'checkbox': 'CheckBox',
  'composition-helpers': 'AvatarGroup',
  'context-menu': 'ContextMenu',
  'date-time-field': 'DateTimeField',
  'otp-field': 'OtpField',
  'popover': 'PopoverPresenter',
  'pull-to-refresh': 'PullToRefresh',
  'slide-to-confirm': 'SlideToConfirm',
  'temporal-ranges': 'DateRangeField',
  'toast-host': 'ToastHost',
  'tree-select': 'TreeSelect',
}

const typeNames = new Set(fs.readdirSync(classes).map(file => /^# (\S+) Class/m.exec(
  file.endsWith('.md') ? fs.readFileSync(path.join(classes, file), 'utf8') : '')?.[1]).filter(Boolean))

let changed = 0

for (const entry of fs.readdirSync(components)) {
  if (!entry.endsWith('.md') || entry === 'index.md') continue
  const file = path.join(components, entry)
  const original = fs.readFileSync(file, 'utf8')
  const source = original.replaceAll('\r\n', '\n')
  const heading = source.indexOf('### Styling\n')
  if (heading < 0) continue

  const title = source.match(/^# (.+)$/m)?.[1]
  const typeName = types[entry.slice(0, -3)] ?? title?.replace(/[^A-Za-z0-9]/g, '')
  if (!typeNames.has(typeName)) throw new Error(`${entry}: no public class is called ${typeName}. Add the page to the list of types.`)

  const table = source.slice(heading).split('\n').filter(line => line.startsWith('|')).join('\n')
  // The generated States table holds only states of the control itself; the text above it can name those of a part.
  const states = /#### States\n([\s\S]*?)(?:\n#|$)/.exec(source.slice(heading))?.[1]
  const state = new RegExp('`(?:' + typeName + ')?(:[a-z][a-z-]*)`').exec(states ?? '')?.[1]
  const token = /`(Millwork(?:Brush|Radius|FontSize|Spacing|Control|Border|Duration|Shadow)\w+)`/.exec(table)?.[1]

  const sentences = [`Style the control through its type, \`mw|${typeName}\`.`]
  if (state) sentences.push(`A name with a colon is a state: add it to the type, as in \`mw|${typeName}${state}\`.`)
  if (token) sentences.push('A name that starts with `Millwork` is a theme resource: give it a new value in your resources to change it everywhere below them, or read it with `{DynamicResource …}`.')
  sentences.push('The [Styling guide](/guide/styling) has complete examples.')
  const note = `### Styling\n\n${marker}\n\n${sentences.join(' ')}\n\n`

  const before = source.slice(0, heading)
  // Everything from the marker to the first line of the table, or of the section's own text, is the note.
  const after = source.slice(heading + '### Styling\n'.length)
    .replace(/^\n*<!-- styling-reference-note -->\n+[^\n]+\n+/, '')
    .replace(/^\n+/, '')
  const updated = before + note + after
  if (updated === source) continue

  if (checkOnly) {
    console.error(`The styling note is out of date in ${path.relative(root, file)}. Run node scripts/add-component-styling-notes.mjs.`)
    process.exitCode = 1
  } else {
    fs.writeFileSync(file, original.includes('\r\n') ? updated.replaceAll('\n', '\r\n') : updated)
    changed++
  }
}

if (!checkOnly) console.log(`Wrote the styling note on ${changed} component pages.`)
