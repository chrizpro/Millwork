<script setup lang="ts">
import { onMounted, ref, watch } from 'vue'

/**
 * Chooses which members the tables of a class page show. Everything is there to begin with, as in the .NET reference;
 * the rows are only hidden, so the page is complete without scripts.
 */
type Scope = 'all' | 'millwork' | 'own'
const scope = ref<Scope>('all')
const showProtected = ref(true)
const hasMillwork = ref(true)
const hasProtected = ref(true)
const root = ref<HTMLElement>()
const storageKey = 'millwork-docs-members'

function tables() {
  return [...(root.value?.closest('.vp-doc')?.querySelectorAll('table') ?? [])]
    .filter(table => table.querySelector('.millwork-from, .millwork-access'))
}

function apply() {
  for (const table of tables()) {
    let shown = 0
    for (const row of table.querySelectorAll('tbody tr')) {
      const from = row.querySelector('.millwork-from')
      const inherited = from && (scope.value === 'own' || (scope.value === 'millwork' && from.classList.contains('millwork-from--avalonia')))
      const hidden = Boolean(inherited) || (!showProtected.value && [...row.querySelectorAll('.millwork-access')].some(tag => tag.textContent === 'protected'))
      row.toggleAttribute('hidden', hidden)
      if (!hidden) shown++
    }
    table.toggleAttribute('hidden', shown === 0)
    let heading = table.previousElementSibling
    while (heading && heading.tagName !== 'H2') heading = heading.previousElementSibling
    heading?.classList.toggle('millwork-no-members', shown === 0)
  }
}

onMounted(() => {
  const rows = tables()
  hasMillwork.value = rows.some(table => table.querySelector('.millwork-from:not(.millwork-from--avalonia)'))
  hasProtected.value = rows.some(table => [...table.querySelectorAll('.millwork-access')].some(tag => tag.textContent === 'protected'))
  try {
    const saved = JSON.parse(localStorage.getItem(storageKey) ?? '{}')
    if (['all', 'millwork', 'own'].includes(saved.scope)) scope.value = saved.scope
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
  <div ref="root" class="millwork-members" role="group" aria-label="Members to show">
    <span class="millwork-members__label">Show</span>
    <label><input v-model="scope" type="radio" name="millwork-members" value="all"> All members</label>
    <label v-if="hasMillwork"><input v-model="scope" type="radio" name="millwork-members" value="millwork"> From Millwork</label>
    <label><input v-model="scope" type="radio" name="millwork-members" value="own"> This class only</label>
    <label v-if="hasProtected" class="millwork-members__protected"><input v-model="showProtected" type="checkbox"> Protected</label>
  </div>
</template>
