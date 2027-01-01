// Publishes the apps of the showcase into docs/public/showcase-apps, where the pages under docs/showcase run them.
// The apps use Millwork as a package, so the library is packed into the local feed first.
import { execFileSync } from 'node:child_process'
import { dirname, join } from 'node:path'
import { fileURLToPath } from 'node:url'
import { publishWasm } from './publish-wasm.mjs'

const root = join(dirname(fileURLToPath(import.meta.url)), '..')
const project = join(root, 'showcase', 'Gallery.Browser', 'Gallery.Browser.csproj')

execFileSync('pwsh', ['-NoProfile', join(root, 'scripts', 'pack-local.ps1'), '-SkipVerification'], { stdio: 'inherit' })
// The package keeps its version number, so only a forced restore notices a new one.
execFileSync('dotnet', ['restore', project, '--force'], { stdio: 'inherit' })
publishWasm(project, join(root, 'artifacts', 'showcase-publish'), join(root, 'docs', 'public', 'showcase-apps'))
