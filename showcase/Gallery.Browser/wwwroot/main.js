import { dotnet } from './_framework/dotnet.js'

const query = new URLSearchParams(location.search)
const app = Object.keys(kinds).find(name => name.toLowerCase() === query.get('app')?.toLowerCase()) ?? 'Provenance'

// The waiting text goes when the app has put its canvas on the page.
const out = document.getElementById('out')
new MutationObserver((_, seen) => {
  if (!out.querySelector('canvas') && !out.firstElementChild?.shadowRoot) return
  seen.disconnect()
  document.documentElement.classList.add('up')
  parent !== window && parent.postMessage({ millworkShowcase: 'up' }, location.origin)
}).observe(out, { childList: true, subtree: true })

// The app draws the time and the battery only when there is a phone around it, and not on a real phone.
const address = new URL(location.href)
if (document.documentElement.classList.contains('phone') && matchMedia('(min-width:560px)').matches) address.searchParams.set('frame', '')

const runtime = await dotnet.withDiagnosticTracing(false).create()
await runtime.INTERNAL.loadLazyAssembly(app + '.wasm')
await runtime.runMain(runtime.getConfig().mainAssemblyName, [app, address.href])
