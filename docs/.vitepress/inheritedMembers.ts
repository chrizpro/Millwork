import data from './inheritedMembers.json' with { type: 'json' }

/**
 * Completes the tables of a class page with the members it inherits from Avalonia.
 *
 * As in the .NET reference, a class page lists everything the class has. A hundred Millwork classes inherit the same couple of
 * hundred members from Avalonia, so those are kept once, in inheritedMembers.json, and merged in while the site is built.
 * The documentation tests write that file. The search index reads the page as it is on disk, without the merged rows, so
 * searching for "Background" does not return a hundred class pages.
 */
type Heading = 'Fields' | 'Properties' | 'Methods' | 'Events'
type Inherited = Record<string, { base: string | null, tables: Partial<Record<Heading, string[]>> }>

const inherited = data as Inherited
const order = ['Constructors', 'Fields', 'Properties', 'Attached properties', 'Methods', 'Events', 'Notes to inheritors', 'Template parts', 'Used by', 'See also']
const headers: Record<Heading, string> = {
  Fields: '| Name | Type | Description |', Properties: '| Name | Type | Description |',
  Methods: '| Name | Returns | Description |', Events: '| Name | Event data | Description |',
}

const nameOf = (row: string) => /^\| `([^`]+)`/.exec(row)?.[1] ?? ''
const sortKey = (row: string) => nameOf(row).split('(')[0].toUpperCase()

export function mergeInherited(page: string): string {
  const start = /<!-- inherits (\S+) -->/.exec(page)?.[1]
  if (!start) return addFilter(page)

  let text = page.replaceAll('\r\n', '\n')
  for (const heading of Object.keys(headers) as Heading[]) {
    const at = text.indexOf(`\n## ${heading}\n`)
    const end = at < 0 ? -1 : (text.indexOf('\n## ', at + 1) + 1 || text.length)
    const section = at < 0 ? '' : text.slice(at, end)
    const own = section.split('\n').filter(line => line.startsWith('| `'))
    const seen = new Set(own.map(nameOf))

    const added: string[] = []
    for (let type: string | null = start; type; type = inherited[type]?.base ?? null)
      for (const row of inherited[type]?.tables[heading] ?? [])
        if (!seen.has(nameOf(row))) { seen.add(nameOf(row)); added.push(row) }
    if (!added.length) continue

    const rows = [...own, ...added].map((row, index) => ({ row, index, key: sortKey(row) }))
      .sort((a, b) => a.key < b.key ? -1 : a.key > b.key ? 1 : a.index - b.index).map(item => item.row).join('\n')
    if (own.length) {
      const first = section.indexOf('\n| `') + 1
      const last = section.lastIndexOf('\n| `') + 1
      const tail = section.indexOf('\n', last)
      text = text.slice(0, at) + section.slice(0, first) + rows + (tail < 0 ? '' : section.slice(tail)) + text.slice(end)
    } else {
      const next = order.slice(order.indexOf(heading) + 1).map(name => text.indexOf(`\n## ${name}\n`)).find(index => index >= 0) ?? text.length
      text = `${text.slice(0, next).trimEnd()}\n\n## ${heading}\n\n${headers[heading]}\n${headers[heading].replace(/[^|]+/g, ' --- ')}\n${rows}\n${text.slice(next)}`
    }
  }
  return addFilter(text)
}

/** Puts the choice of which members to show above the first table, on a page that inherits any. */
function addFilter(page: string): string {
  if (!page.includes('class="millwork-from')) return page
  const text = page.replaceAll('\r\n', '\n')
  const first = order.map(name => text.indexOf(`\n## ${name}\n`)).filter(index => index >= 0).sort((a, b) => a - b)[0]
  return `${text.slice(0, first)}\n<MemberFilter />\n${text.slice(first)}`
}

export function inheritedMembers() {
  return {
    name: 'millwork-inherited-members',
    enforce: 'pre' as const,
    transform(code: string, id: string) {
      return /\/csharp\/[^/]+\.md$/.test(id) ? mergeInherited(code) : undefined
    },
  }
}
