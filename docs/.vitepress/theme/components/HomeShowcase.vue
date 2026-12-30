<script setup lang="ts">
import { onBeforeUnmount, ref } from 'vue'
import { withBase } from 'vitepress'

const selected = ref(0)
const copied = ref(false)
const copyFailed = ref(false)
let feedbackTimer: ReturnType<typeof setTimeout> | undefined
onBeforeUnmount(() => clearTimeout(feedbackTimer))
const examples = [
  { name: 'Buttons', image: 'button-emphasis', link: 'button', caption: 'The right emphasis for every action.', code: '<mw:Button Content="Save changes" Variant="Filled" />' },
  { name: 'Cards', image: 'card-surfaces', link: 'card', caption: 'A surface for whatever your app needs.', code: '<mw:Card Title="Quarterly report" Variant="Outlined" />' },
  { name: 'Charts', image: 'fig-line-chart', link: 'line-chart', caption: 'Bring your data into the conversation.', code: '<mw:LineChart Values="{Binding WeeklyActiveUsers}" />' },
]
const paths = [
  { title: 'Explore the components', text: 'Forms, navigation, feedback, and data visualization. Find the piece your app needs.', link: '/components/', icon: 'M3 3h7v7H3zM14 3h7v7h-7zM3 14h7v7H3zM14 14h7v7h-7z' },
  { title: 'Build a complete feature', text: 'Connect controls with validation, MVVM dialogs, and practical application recipes.', link: '/recipes/', icon: 'M4 4h16v16H4zM8 9l3 3-3 3M13 15h4' },
  { title: 'Make it your own', text: 'Design tokens, replaceable templates, and focused hooks. Keep the behavior; shape the experience.', link: '/guide/theming', icon: 'M4 6h16M4 12h16M4 18h16M9 3v6M15 9v6M9 15v6' },
]
async function copyInstall() {
  try {
    await navigator.clipboard.writeText('dotnet add package Millwork')
    copied.value = true
    copyFailed.value = false
  } catch { copyFailed.value = true }
  clearTimeout(feedbackTimer)
  feedbackTimer = setTimeout(() => { copied.value = false; copyFailed.value = false }, 3000)
}
</script>

<template>
  <section class="millwork-home-hero" aria-labeledby="millwork-home-title">
    <div class="millwork-home-intro">
      <p class="millwork-home-platforms">Built for Avalonia <span>Desktop / Mobile / WebAssembly</span></p>
      <h1 id="millwork-home-title">Your app.<br/>Every screen.<br/>Still Avalonia.</h1>
      <p class="millwork-home-description">Thoughtful components with bindable state, useful methods, and room to make them yours. One token-driven library, from a desktop window to a phone.</p>
      <div class="millwork-home-actions">
        <a class="millwork-home-primary" :href="withBase('/guide/getting-started')">Start building</a>
        <a class="millwork-home-secondary" :href="withBase('/components/')">Browse components</a>
      </div>
      <div class="millwork-install">
        <code>dotnet add package Millwork</code>
        <button type="button" :aria-label="copied ? 'Install command copied' : 'Copy install command'" @click="copyInstall">
          <svg aria-hidden="true" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.7"><path v-if="copied" d="m5 12 4 4L19 6"/><template v-else><rect x="8" y="8" width="12" height="12" rx="2"/><path d="M16 8V4H4v12h4"/></template></svg>
        </button>
      </div>
      <span class="millwork-copy-status" role="status">{{ copied ? 'Copied to clipboard.' : copyFailed ? 'Select the command to copy it manually.' : '' }}</span>
    </div>
    <div class="millwork-workbench">
      <div class="millwork-workbench__header"><span class="millwork-workbench__mark" aria-hidden="true">M</span><strong>A closer look</strong><a :href="withBase('/playground/index.html')">Open playground ↗</a></div>
      <div class="millwork-workbench__tabs" aria-label="Preview a control family">
        <button v-for="(example, index) in examples" :key="example.name" type="button" :aria-pressed="selected === index" @click="selected = index">{{ example.name }}</button>
      </div>
      <div class="millwork-workbench__preview">
        <img class="millwork-preview-light" :src="withBase(`/snapshots/${examples[selected].image}-light.png`)" :alt="`${examples[selected].name} rendered by Millwork in light mode`" width="800" height="500"/>
        <img class="millwork-preview-dark" :src="withBase(`/snapshots/${examples[selected].image}-dark.png`)" :alt="`${examples[selected].name} rendered by Millwork in dark mode`" width="800" height="500"/>
      </div>
      <div class="millwork-workbench__caption"><span>{{ examples[selected].caption }}</span><a :href="withBase(`/components/${examples[selected].link}`)">View guide ↗</a></div>
      <div class="millwork-workbench__code"><span>XAML</span><code>{{ examples[selected].code }}</code></div>
      <p class="millwork-workbench__note"><span aria-hidden="true">●</span> Real controls, rendered by the test suite.</p>
    </div>
  </section>
  <nav class="millwork-home-paths" aria-label="Find your way into the documentation">
    <a v-for="path in paths" :key="path.link" :href="withBase(path.link)">
      <svg aria-hidden="true" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><path :d="path.icon"/></svg>
      <strong>{{ path.title }}</strong><p>{{ path.text }}</p>
    </a>
  </nav>
</template>
