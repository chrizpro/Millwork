<script setup lang="ts">
import { onMounted, ref, watch } from 'vue'

/**
 * Chooses which members the tables of a class page show. Everything is there to begin with, as in the .NET reference;
 * the rows are only hidden, so the page is complete without scripts.
 */
type Scope = 'all' | 'kit' | 'own'
const scope = ref<Scope>('all')
const showProtected = ref(true)
const hasKit = ref(true)
const hasProtected = ref(true)
const root = ref<HTMLElement>()
const storageKey = 'kit-docs-members'

function tables() {
  return [...(root.value?.closest('.vp-doc')?.querySelectorAll('table') ?? [])]
    .filter(table => table.querySelector('.kit-from, .kit-access'))
}

function apply() {
  for (const table of tables()) {
    let shown = 0
    for (const row of table.querySelectorAll('tbody tr')) {
      const from = row.querySelector('.kit-from')
      const inherited = from && (scope.value === 'own' || (scope.value === 'kit' && from.classList.contains('kit-from--avalonia')))
      const hidden = Boolean(inherited) || (!showProtected.value && [...row.querySelectorAll('.kit-access')].some(tag => tag.textContent === 'protected'))
      row.toggleAttribute('hidden', hidden)
      if (!hidden) shown++
    }
    table.toggleAttribute('hidden', shown === 0)
    let heading = table.previousElementSibling
    while (heading && heading.tagName !== 'H2') heading = heading.previousElementSibling
    heading?.classList.toggle('kit-no-members', shown === 0)
  }
}

onMounted(() => {
  const rows = tables()
  hasKit.value = rows.some(table => table.querySelector('.kit-from:not(.kit-from--avalonia)'))
  hasProtected.value = rows.some(table => [...table.querySelectorAll('.kit-access')].some(tag => tag.textContent === 'protected'))
  try {
    const saved = JSON.parse(localStorage.getItem(storageKey) ?? '{}')
    if (['all', 'kit', 'own'].includes(saved.scope)) scope.value = saved.scope
    if (typeof saved.showProtected === 'boolean') showProtected.value = saved.showProtected
  } catch { /* A blocked or damaged store leaves everything shown. */ }
  apply()
  watch([scope, showProtected], () => {
    apply()
    try { localStorage.setItem(storageKey, JSON.stringify({ scope: scope.value, showProtected: showProtected.value })) } catch { /* Not remembered. */ }
  })
})
</script>

<template>
  <div ref="root" class="kit-members" role="group" aria-label="Members to show">
    <span class="kit-members__label">Show</span>
    <label><input v-model="scope" type="radio" name="kit-members" value="all"> All members</label>
    <label v-if="hasKit"><input v-model="scope" type="radio" name="kit-members" value="kit"> From the Kit</label>
    <label><input v-model="scope" type="radio" name="kit-members" value="own"> This class only</label>
    <label v-if="hasProtected" class="kit-members__protected"><input v-model="showProtected" type="checkbox"> Protected</label>
  </div>
</template>
