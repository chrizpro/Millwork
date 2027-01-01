// Uses the showcase apps without a window and takes the pictures that the docs site shows of them.
// The pictures are kept in the repository. Run this after an app has changed.
import { execFileSync, spawn } from 'node:child_process'
import { dirname, join } from 'node:path'
import { fileURLToPath } from 'node:url'

const root = join(dirname(fileURLToPath(import.meta.url)), '..')
const project = join(root, 'showcase', 'Gallery.Shots')
const folder = join(root, 'docs', 'public', 'images', 'showcase')
const wide = '1280x800', phone = '390x844'

const tours = [
  ['Provenance', wide, 'scale:1.5', 'wait:400', 'save:provenance.webp', 'click:Shop the lamps', 'wait:500', 'save:provenance-2.webp'],
  ['Provenance', phone, 'scale:2', 'wait:400', 'save:provenance-phone.webp'],
  ['Downlink', wide, 'scale:1.5', 'wait:400', 'save:downlink.webp', 'click:Near side', 'wait:500', 'save:downlink-2.webp'],
  ['Downlink', phone, 'scale:2', 'wait:400', 'save:downlink-phone.webp'],
  ['Frontrunner', wide, 'scale:1.5', 'wait:9000', 'save:frontrunner.webp', 'click:Keywords', 'wait:500', 'save:frontrunner-2.webp'],
  ['Frontrunner', phone, 'scale:2', 'wait:9000', 'save:frontrunner-phone.webp'],
  ['Switchback', phone, 'scale:2', 'wait:400', 'save:switchback.webp', 'click:The Long Way Down', 'wait:900', 'save:switchback-2.webp'],
  ['Tuppence', phone, 'scale:2', 'wait:900', 'save:tuppence.webp', 'click:Jars', 'wait:900', 'save:tuppence-2.webp'],
  ['Backbeat', wide, 'scale:1.5', 'click:Play', 'wait:2900', 'save:backbeat.webp', 'click:Rainy Sunday@2', 'wait:300', 'click:Cowbell, more of it', 'click:Cowbell', 'wait:1700', 'save:backbeat-2.webp'],
  ['Fixer', wide, 'scale:1.5', 'click:Hard paper', 'wait:300', 'click:Before and after', 'wait:400', 'save:fixer.webp', 'click:As shot', 'wait:200', 'click:Test strip', 'wait:500', 'save:fixer-2.webp'],
]

execFileSync('dotnet', ['build', project, '-c', 'Release', '-v', 'q', '--nologo'], { stdio: 'inherit' })
const program = join(project, 'bin', 'Release', 'net10.0', 'Gallery.Shots.dll')

const failed = await Promise.all(tours.map(([app, size, ...steps]) => new Promise(done =>
  spawn('dotnet', [program, folder, app, size, ...steps], { stdio: 'inherit' }).on('exit', done))))
if (failed.some(Boolean)) process.exit(1)
console.log(`Pictures of the showcase are in ${folder}`)
