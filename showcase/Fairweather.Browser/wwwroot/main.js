import { dotnet } from './_framework/dotnet.js'
// The waiting text goes when the app has put its canvas on the page.
const out = document.getElementById('out')
new MutationObserver((_, seen) => {
  if (!out.querySelector('canvas') && !out.firstElementChild?.shadowRoot) return
  seen.disconnect()
  document.documentElement.classList.add('up')
}).observe(out, { childList: true, subtree: true })
const runtime = await dotnet.withDiagnosticTracing(false).create()
await runtime.runMain(runtime.getConfig().mainAssemblyName, [globalThis.location.href])
