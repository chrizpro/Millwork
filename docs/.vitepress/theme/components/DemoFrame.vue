<script setup lang="ts">
import { computed, onMounted, onUnmounted, ref, watch } from 'vue'
import { withBase } from 'vitepress'
import { demos } from '../../showcase'
import { liveExample } from '../liveExample'

const props = withDefaults(defineProps<{
  app: string
  /** Another picture than the first one, by the name of its file. */
  picture?: string
  /** Only the picture, for a page that shows more than one. */
  still?: boolean
}>(), { still: false })

const demo = demos.find(demo => demo.slug === props.app)!
// The size the app is laid out at. When there is less room, the whole frame is drawn smaller, so a phone stays a phone.
const size = demo.kind === 'phone' ? { width: 390, height: 844 } : { width: 1280, height: 800 }
const around = demo.kind === 'phone' ? 24 : demo.kind === 'web' ? 2 : 0
const bar = demo.kind === 'web' ? 46 : 0

const stage = ref<HTMLElement | null>(null)
const room = ref(0)
const isUp = ref(false)
const isLive = computed(() => !props.still && liveExample.value === `showcase-${demo.slug}`)
const scale = computed(() => room.value ? Math.min(1, room.value / (size.width + around)) : 1)
const picture = computed(() => withBase(`/images/showcase/${props.picture ?? demo.slug}.webp`))
const page = computed(() => withBase(`/showcase-apps/index.html?app=${demo.name}`))
const live = ref('')

function start() {
  isUp.value = false
  live.value = `${page.value}&bare${demo.kind === 'phone' ? '&frame' : ''}&v=${Date.now()}`
  liveExample.value = `showcase-${demo.slug}`
}
function stop() { liveExample.value = null }
// The app says when it has something to show. Until then its picture stays.
function onMessage(event: MessageEvent) { if (event.origin === location.origin && event.data?.millworkShowcase === 'up') isUp.value = true }
watch(isLive, is => { if (!is) live.value = '' })

let observer: ResizeObserver | undefined
onMounted(() => {
  addEventListener('message', onMessage)
  observer = new ResizeObserver(entries => { room.value = entries[0].contentRect.width })
  observer.observe(stage.value!)
})
onUnmounted(() => { removeEventListener('message', onMessage); observer?.disconnect(); if (isLive.value) stop() })
</script>

<template>
  <div class="demo" :class="[`demo--${demo.kind}`, { 'demo--still': still }]">
    <div ref="stage" class="demo__stage" :class="{ 'demo__stage--unmeasured': !room }" :style="{ aspectRatio: `${size.width + around} / ${size.height + around + bar}` }">
      <div class="demo__frame" :style="{ width: `${size.width + around}px`, height: `${size.height + around + bar}px`, transform: `scale(${scale})`, '--color': demo.color }">
        <div v-if="demo.kind === 'web'" class="demo__bar" aria-hidden="true">
          <svg viewBox="0 0 24 24"><path d="m15 5-7 7 7 7" /></svg><svg viewBox="0 0 24 24" class="is-off"><path d="m9 5 7 7-7 7" /></svg><svg viewBox="0 0 24 24"><path d="M19 12a7 7 0 1 1-2-5l2 2m0-5v5h-5" /></svg>
          <span>{{ demo.address }}</span>
        </div>
        <div class="demo__screen">
          <iframe v-if="isLive" :src="live" :title="`${demo.name}, running`" allow="autoplay" />
          <img v-if="!isLive || !isUp" :src="picture" :width="size.width" :height="size.height" :alt="demo.alt" :loading="still ? 'lazy' : undefined" />
          <span v-if="isLive && !isUp" class="demo__wait" role="status">Starting {{ demo.name }}…</span>
          <button v-if="!still && !isLive" type="button" class="demo__play" @click="start"><span>Start {{ demo.name }}</span></button>
        </div>
      </div>
    </div>
    <div v-if="!still" class="demo__actions">
      <button v-if="!isLive" type="button" class="demo__start" @click="start">Start {{ demo.name }}</button>
      <button v-else type="button" class="demo__stop" @click="stop">Stop</button>
      <a :href="page" target="_blank" rel="noopener">Open {{ demo.name }} on its own page</a>
    </div>
  </div>
</template>

<style scoped>
.demo { margin: 28px 0; }
.demo--phone { width: 100%; max-width: 414px; }
.demo__stage { position: relative; width: 100%; }
/* The frame has its full size until the room is known. A phone would make the whole page as wide as that, and keep it. */
.demo__stage--unmeasured { overflow: hidden; }
.demo__frame { position: absolute; top: 0; left: 0; transform-origin: 0 0; box-sizing: border-box; overflow: hidden; background: var(--color); }
.demo--web .demo__frame { border: 1px solid #0003; border-radius: 12px; box-shadow: 0 30px 60px -28px #0007; }
.demo--desktop .demo__frame { border-radius: 10px; box-shadow: 0 0 0 1px #0005, 0 34px 70px -24px #000a; }
.demo--phone .demo__frame { border: 12px solid #17181a; border-radius: 58px; box-shadow: 0 0 0 2px #55585f, 0 34px 60px -26px #000a; }
.demo__bar { display: flex; align-items: center; gap: 14px; height: 46px; padding: 0 18px; background: #e4e5e8; color: #4b4d52; }
.demo__bar svg { width: 19px; height: 19px; fill: none; stroke: currentColor; stroke-width: 2; stroke-linecap: round; stroke-linejoin: round; }
.demo__bar .is-off { opacity: .35; }
.demo__bar span { flex: 1; max-width: 560px; margin-left: 6px; padding: 5px 16px; border-radius: 8px; background: #fff; color: #303136; font-size: 14px; line-height: 20px; }
.dark .demo__bar { background: #2b2c31; color: #b9bac0; }
.dark .demo__bar span { background: #1c1d21; color: #dcdde2; }
.demo__screen { position: relative; overflow: hidden; }
.demo--web .demo__screen, .demo--desktop .demo__screen { width: 1280px; height: 800px; }
.demo--phone .demo__screen { width: 390px; height: 844px; border-radius: 46px; }
.demo__screen iframe, .demo__screen img { position: absolute; inset: 0; display: block; width: 100%; height: 100%; max-width: none; margin: 0; border: 0; object-fit: cover; }
.demo--phone .demo__screen::after { content: ''; position: absolute; top: 11px; left: 50%; width: 104px; height: 29px; margin-left: -52px; border-radius: 20px; background: #0b0b0c; pointer-events: none; }
.demo__play { position: absolute; inset: 0; display: grid; place-items: center; width: 100%; border: 0; background: #0000; cursor: pointer; }
.demo__play span { padding: 15px 30px; border-radius: 999px; background: #131316e6; color: #fff; font-size: 21px; font-weight: 600; opacity: 0; transition: opacity .15s; }
.demo--phone .demo__play span { font-size: 18px; }
.demo__play:hover span, .demo__play:focus-visible span { opacity: 1; }
.demo__play:focus-visible { outline: 4px solid var(--millwork-brush-focus-ring); outline-offset: -4px; }
.demo__wait { position: absolute; left: 50%; bottom: 40px; transform: translateX(-50%); padding: 10px 20px; border-radius: 999px; background: #131316e6; color: #fff; font-size: 17px; font-weight: 600; line-height: 1.4; white-space: nowrap; }
.demo__actions { display: flex; flex-wrap: wrap; align-items: center; gap: 10px 20px; margin-top: 20px; }
.demo__start, .demo__stop { padding: 9px 22px; border-radius: 999px; font-size: 15px; font-weight: 600; cursor: pointer; }
.demo__start { border: 1px solid transparent; background: var(--millwork-brush-primary); color: var(--millwork-brush-foreground-on-accent); }
.demo__stop { border: 1px solid var(--vp-c-divider); background: transparent; color: var(--vp-c-text-1); }
.demo__actions a { font-size: 15px; font-weight: 500; }
@media (prefers-reduced-motion: reduce) { .demo__play span { transition: none; } }
/* A finger has nothing to hover with, and a website or a desktop app is too small to use inside a page on a phone. */
@media (max-width: 767px) { .demo--web .demo__start, .demo--desktop .demo__start, .demo--web .demo__play, .demo--desktop .demo__play { display: none; } .demo--web .demo__actions a, .demo--desktop .demo__actions a { padding: 11px 22px; border-radius: 999px; background: var(--millwork-brush-primary); color: var(--millwork-brush-foreground-on-accent); font-weight: 600; text-decoration: none; } .demo--phone { max-width: 340px; margin-inline: auto; } }
</style>
