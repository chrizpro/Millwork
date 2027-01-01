// What the playground and the showcase have in common: publish an app for the browser and put it where the site serves it.
import { execFileSync } from 'node:child_process'
import { createHash } from 'node:crypto'
import { cpSync, existsSync, mkdirSync, readFileSync, readdirSync, rmSync, statSync, writeFileSync } from 'node:fs'
import { join } from 'node:path'

export function publishWasm(project, staging, destination) {
  rmSync(staging, { recursive: true, force: true })
  execFileSync('dotnet', ['publish', project, '-c', 'Release', '-o', staging], { stdio: 'inherit' })

  const published = join(staging, 'wwwroot')
  if (!existsSync(published)) throw new Error(`Expected published output at ${published}`)

  // Without the wasm-tools workload of the right .NET version, the publish succeeds but leaves Skia out, and the app stops
  // before it draws anything.
  const native = readdirSync(join(published, '_framework')).find(name => /^dotnet\.native\..*wasm$/.test(name))
  if (!native || !readFileSync(join(published, '_framework', native)).includes('SkSL'))
    throw new Error('Skia is not in the published app. Run: dotnet workload install wasm-tools')

  rmSync(destination, { recursive: true, force: true })
  mkdirSync(destination, { recursive: true })
  cpSync(published, destination, { recursive: true })

  // `main.js` and `dotnet.js` are deliberately stable filenames, while the runtime assets they select
  // are fingerprinted. Without a version on these two bootstrap requests, a cached older loader can
  // ask a freshly deployed site for runtime filenames that no longer exist and the .NET startup loop
  // waits forever on `wasm-instantiate`.
  const version = createHash('sha256')
    .update(readFileSync(join(destination, '_framework', 'dotnet.js')))
    .digest('hex')
    .slice(0, 12)
  const stamp = (file, from) => {
    const path = join(destination, file), text = readFileSync(path, 'utf8')
    if (!text.includes(from)) throw new Error(`${path} does not mention ${from}`)
    writeFileSync(path, text.replace(from, `${from}?v=${version}`))
  }
  stamp('main.js', './_framework/dotnet.js')
  stamp('index.html', './main.js')

  // The publish output ships .br and .gz siblings for every asset. GitHub Pages compresses on the
  // fly and never serves them, so they are pure weight in the deploy artifact.
  let stripped = 0
  for (const file of walk(destination)) {
    if (!file.endsWith('.br') && !file.endsWith('.gz')) continue
    rmSync(file)
    stripped++
  }
  console.log(`Published to ${destination} (${stripped} precompressed files removed)`)
}

function* walk(directory) {
  for (const entry of readdirSync(directory)) {
    const path = join(directory, entry)
    yield* statSync(path).isDirectory() ? walk(path) : [path]
  }
}
