<script setup lang="ts">
import { withBase } from 'vitepress'
import { demos } from '../../showcase'
import DemoFrame from './DemoFrame.vue'
</script>

<template>
  <div class="wall">
    <a v-for="demo in demos" :key="demo.slug" :href="withBase(`/showcase/${demo.slug}`)" class="wall__item" :class="`wall__item--${demo.kind}`">
      <DemoFrame :app="demo.slug" still />
      <strong>{{ demo.name }}</strong>
      <span>{{ demo.text }}</span>
    </a>
  </div>
</template>

<style scoped>
.wall { display: grid; grid-template-columns: repeat(24, 1fr); gap: 52px 36px; margin: 40px 0 56px; align-items: end; }
.wall__item { display: block; grid-column: span 12; color: var(--vp-c-text-1) !important; text-decoration: none !important; }
.wall__item--phone { grid-column: span 6; }
.wall__item--phone + .wall__item--web { grid-column: span 18; }
.wall__item:nth-child(5) { grid-column: span 18; }
.wall__item:nth-child(7) { grid-column: 1 / -1; }
.wall__item :deep(.demo) { margin: 0 0 18px; transition: transform .2s; }
.wall__item:hover :deep(.demo) { transform: translateY(-5px); }
.wall__item:focus-visible { outline: 3px solid var(--millwork-brush-focus-ring); outline-offset: 10px; border-radius: 6px; }
.wall__item strong { display: block; font-size: 20px; line-height: 1.3; letter-spacing: -.3px; }
.wall__item > span { display: block; max-width: 56ch; margin-top: 4px; color: var(--vp-c-text-2); font-size: 15px; font-weight: 400; line-height: 1.55; }
@media (max-width: 767px) { .wall { grid-template-columns: minmax(0, 1fr); gap: 44px; } .wall__item, .wall__item--phone + .wall__item--web, .wall__item:nth-child(5) { grid-column: 1; } .wall__item--phone :deep(.demo) { max-width: 270px; margin-inline: 0; } }
@media (prefers-reduced-motion: reduce) { .wall__item :deep(.demo) { transition: none; } }
</style>
