<script setup lang="ts">
import { withBase } from 'vitepress'

// The texts are plain files under public/, outside the router, so the link needs the site's base and a tab of its own.
defineProps<{ file: string }>()
</script>

<template>
  <a :href="withBase(`/licenses/${file}`)" target="_blank" rel="noopener"><slot /></a>
</template>
