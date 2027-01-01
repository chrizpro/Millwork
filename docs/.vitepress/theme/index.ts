import { h } from 'vue'
import DefaultTheme from 'vitepress/theme'
import type { Theme } from 'vitepress'

// Generated from the library's own resource dictionaries by
// Millwork.Tests/TokenCssExport.cs. The site's palette is a projection of the
// library's, not a copy of it.
import './tokens.generated.css'
import './custom.css'

import Example from './components/Example.vue'
import Figure from './components/Figure.vue'
import Api from './components/Api.vue'
import Tokens from './components/Tokens.vue'
import ComponentIndex from './components/ComponentIndex.vue'
import SectionCards from './components/SectionCards.vue'
import BlogIndex from './components/BlogIndex.vue'
import LatestPosts from './components/LatestPosts.vue'
import PostHeader from './components/PostHeader.vue'
import ComponentNav from './components/ComponentNav.vue'
import HomeShowcase from './components/HomeShowcase.vue'
import AppearanceSettings from './components/AppearanceSettings.vue'
import MemberFilter from './components/MemberFilter.vue'
import DemoFrame from './components/DemoFrame.vue'
import DemoWall from './components/DemoWall.vue'
import LicenseText from './components/LicenseText.vue'
import './site.css'

export default {
  extends: DefaultTheme,

  // Keep VitePress's routing, search, and docs layout; extend its public layout slots.
  Layout: () => h(DefaultTheme.Layout, null, {
    'doc-before': () => [h(ComponentNav), h(PostHeader)],
    'home-hero-before': () => h(HomeShowcase),
    'nav-bar-content-after': () => h(AppearanceSettings),
  }),

  enhanceApp({ app }) {
    app.component('Example', Example)
    app.component('Figure', Figure)
    app.component('Api', Api)
    app.component('Tokens', Tokens)
    app.component('ComponentIndex', ComponentIndex)
    app.component('SectionCards', SectionCards)
    app.component('BlogIndex', BlogIndex)
    app.component('LatestPosts', LatestPosts)
    app.component('MemberFilter', MemberFilter)
    app.component('DemoFrame', DemoFrame)
    app.component('DemoWall', DemoWall)
    app.component('LicenseText', LicenseText)
  },
} satisfies Theme
