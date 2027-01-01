// Publishes the Avalonia WebAssembly playground into docs/public/playground so the static site can
// embed it. Kept out of `docs:build` on purpose: publishing WebAssembly takes minutes, and editing
// prose should not pay for it. Run it when the playground app changes, and in CI before a deploy.
import { execFileSync } from 'node:child_process'
import { dirname, join } from 'node:path'
import { fileURLToPath } from 'node:url'
import { publishWasm } from './publish-wasm.mjs'

const root = join(dirname(fileURLToPath(import.meta.url)), '..')

// The code samples shown under examples that do not generate their own are the ones in the docs.
execFileSync('node', [join(root, 'scripts', 'build-example-code.mjs')], { stdio: 'inherit' })

publishWasm(
  join(root, 'Millwork.Playground.Browser', 'Millwork.Playground.Browser.csproj'),
  join(root, 'artifacts', 'playground-publish'),
  join(root, 'docs', 'public', 'playground'),
)
