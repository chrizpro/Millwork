// Fails when a page shows a figure that is not there. VitePress leaves such a picture broken without a word, and the figures
// are not in the repository: the tests draw them. Run it before a deploy, after the tests.
import { existsSync, readdirSync, readFileSync, statSync } from 'node:fs'
import { dirname, join } from 'node:path'
import { fileURLToPath } from 'node:url'

const docs = join(dirname(fileURLToPath(import.meta.url)), '..', 'docs')
const skipped = new Set(['public', 'dist', 'cache', '.temp', 'superpowers'])
const files = []
const walk = folder => readdirSync(folder).forEach(name => {
  const path = join(folder, name)
  if (statSync(path).isDirectory()) { if (!skipped.has(name)) walk(path) }
  else if (/\.(md|vue|m?ts)$/.test(name)) files.push(path)
})
walk(docs)

const missing = new Map()
for (const file of files)
  for (const [figure] of readFileSync(file, 'utf-8').matchAll(/\/(snapshots|images)\/[\w./-]+\.(png|webp|svg)/g))
    if (!existsSync(join(docs, 'public', figure))) missing.set(figure, file)

if (missing.size) {
  for (const [figure, file] of missing) console.error(`${figure} is not there, and ${file} shows it.`)
  process.exit(1)
}
console.log(`Every figure on ${files.length} pages and components is there.`)
