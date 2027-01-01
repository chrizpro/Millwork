import { defineConfig } from 'vitepress'
import { categories, extensionCategories, allCategories } from './components'
import { inheritedMembers } from './inheritedMembers'
import fs from 'node:fs'
import path from 'node:path'

/** The blog's posts as sidebar items, newest first, read from each file's front matter. */
function blogPosts() {
  const dir = path.resolve(__dirname, '../blog')

  if (!fs.existsSync(dir)) return []

  return fs.readdirSync(dir)
    .filter(file => file.endsWith('.md') && file !== 'index.md')
    .map(file => {
      const text = fs.readFileSync(path.join(dir, file), 'utf-8')
      const title = /^title:\s*"?(.+?)"?\s*$/m.exec(text)?.[1]
      const date = /^date:\s*(\S+)/m.exec(text)?.[1]
      return { text: title ?? file, link: `/blog/${file.replace(/\.md$/, '')}`, date: date ?? '' }
    })
    .sort((a, b) => b.date.localeCompare(a.date))
    .map(({ text, link }) => ({ text, link }))
}

/**
 * The class reference as sidebar items: namespaces, and the types in each, as on Microsoft Learn. Read from the pages
 * themselves, which are generated from the library (see Millwork.Tests/Documentation), so a new type appears
 * here without an entry.
 */
function namespaceTree() {
  const dir = path.resolve(__dirname, '../csharp')
  const kinds = { Class: 'Classes', Record: 'Classes', Struct: 'Structs', Interface: 'Interfaces', Enum: 'Enums' } as const
  const spaces = new Map<string, { text: string, link: string, group: string }[]>()

  for (const file of fs.readdirSync(dir).filter(file => file.endsWith('.md'))) {
    const text = fs.readFileSync(path.join(dir, file), 'utf-8')
    const heading = /^# (\S+) (Class|Enum|Record|Struct|Interface)\s*$/m.exec(text)
    const space = /^\*\*Namespace:\*\* `([^`]+)`/m.exec(text)?.[1]
    if (!heading || !space) continue
    if (!spaces.has(space)) spaces.set(space, [])
    spaces.get(space)!.push({ text: heading[1], link: `/csharp/${file.replace(/\.md$/, '')}`, group: kinds[heading[2] as keyof typeof kinds] })
  }

  return [...spaces].sort(([a], [b]) => a.localeCompare(b)).map(([name, types]) => {
    types.sort((a, b) => a.text.localeCompare(b.text))
    const link = (type: typeof types[number]) => ({ text: type.text, link: type.link })
    return {
      text: name,
      link: `/csharp/namespaces/${name.split('.').at(-1)!.toLowerCase()}`,
      collapsed: true,
      // A long namespace is split by kind, so that its classes are not lost among its enums.
      items: types.length <= 30 ? types.map(link) : ['Classes', 'Structs', 'Interfaces', 'Enums']
        .map(group => ({ text: group, collapsed: true, items: types.filter(type => type.group === group).map(link) }))
        .filter(group => group.items.length > 0),
    }
  })
}

// The site is served from a GitHub Pages project URL, so everything hangs off /<repo>/.
// DOCS_BASE lets CI pass the repository name in without this file hard-coding it.
const base = process.env.DOCS_BASE ?? '/'

const extensionSlugs = extensionCategories.flatMap(category => category.items.map(item => item.slug))
const extensionMatch = extensionSlugs.join('|')

const extensionsSidebar = [
  {
    text: 'Extensions',
    items: [
      { text: 'Overview', link: '/extensions/' },
      { text: 'RichTextEditor', link: '/components/rich-text-editor' },
      { text: 'Graphs', link: '/extensions/graphs', collapsed: true, items:
        extensionCategories.find(category => category.text === 'Graphs')!.items.map(item => ({
          text: item.text, link: `/components/${item.slug}`,
        })),
      },
      { text: 'Validations', link: '/validation/' },
    ],
  },
]

const validationSidebar = [
  {
    text: 'Validation',
    items: [
      { text: 'Overview', link: '/validation/' },
      { text: 'Getting started', link: '/validation/getting-started' },
    ],
  },
  {
    text: 'Concepts',
    items: [
      { text: 'Rules', link: '/validation/rules' },
      { text: 'Interaction modes', link: '/validation/modes' },
      { text: 'Messages and styling', link: '/validation/messages' },
      { text: 'Forms', link: '/validation/forms' },
    ],
  },
  {
    text: 'Guides',
    items: [
      { text: 'Supported controls', link: '/validation/controls' },
      { text: 'Fields that depend on each other', link: '/validation/cross-field' },
      { text: 'Asynchronous and server rules', link: '/validation/async' },
      { text: 'Writing your own rules', link: '/validation/custom-rules' },
      { text: 'Testing validation', link: '/validation/testing' },
    ],
  },
  {
    text: 'Examples',
    items: [
      { text: 'A sign-up form', link: '/validation/sign-up-form' },
      { text: 'Settings with unsaved changes', link: '/validation/unsaved-changes' },
    ],
  },
  {
    text: 'API reference',
    items: [
      { text: 'Overview', link: '/validation/api/' },
      { text: 'Validation (attached)', link: '/validation/api/validation' },
      { text: 'Rule classes', link: '/validation/api/rules' },
      { text: 'Form and its companions', link: '/validation/api/form' },
      { text: 'Supporting types', link: '/validation/api/types' },
    ],
  },
]

export default defineConfig({
  base,
  title: 'Millwork',
  description: '70+ components for Avalonia, for desktop, mobile and the browser.',
  cleanUrls: true,
  // Design notes for the people who work on the library.
  srcExclude: ['superpowers/**'],
  lastUpdated: true,

  head: [
    ['link', { rel: 'icon', href: `${base}favicon.svg` }],
    // Apply reading preferences before paint; VitePress handles the color-mode bootstrap.
    ['script', {}, `(function(){try{var p=JSON.parse(localStorage.getItem('millwork-docs-reading')||'{}');var d=document.documentElement;if(['comfortable','wide'].includes(p.width))d.dataset.readingWidth=p.width;if(['default','large'].includes(p.textSize))d.dataset.textSize=p.textSize}catch(e){}})()`],
  ],

  themeConfig: {
    outline: [2, 3],
    logo: '/favicon.svg',
    siteTitle: 'Millwork',
    search: {
      // Local index rather than a hosted service: the whole point of the static pages is that they
      // work without anything else running.
      provider: 'local',
      options: {
        miniSearch: {
          searchOptions: {
            fuzzy: 0.2,
            prefix: true,
            boost: { title: 4, text: 2, titles: 1 },
            // The name of a control is on its own page, on its class page and in lists of members. People who type a
            // name want the first of those. This function runs in the browser, so it cannot use anything outside itself.
            boostDocument: (id: string) => {
              const [path, anchor] = id.split('#')
              const top = path.includes('/csharp/') ? 0.6 : !path.includes('/components/') ? 1 : /^(properties|methods|events|styling)$/.test(anchor ?? '') ? 1.2 : 3
              return path.includes('overridable-members') ? 0.2 : /theme-resources|states/.test(anchor ?? '') ? 0.3 : top
            },
          },
        },
        // The names people search for are not always the names of the pages: "password" is the Text Field page,
        // "snackbar" the Toast page. Each component's aliases, from components.ts, are added to the text the
        // search indexes for its page, so the site search finds it by any of them.
        _render(src: string, env: { relativePath?: string }, md: { render: (src: string, env: unknown) => string }) {
          const html = md.render(src, env)
          const slug = /^components\/([^/]+)\.md$/.exec(env.relativePath ?? '')?.[1]
          const aliases = allCategories.flatMap(category => category.items).find(item => item.slug === slug)?.aliases
          return aliases?.length ? `${html}<p>Also known as ${aliases.join(', ')}.</p>` : html
        },
      },
    },

    nav: [
      { text: 'Guide', link: '/guide/getting-started', activeMatch: '/guide/' },
      { text: 'Components', link: '/components/', activeMatch: '/components/(?!' + extensionMatch + ')' },
      { text: 'Extensions', link: '/extensions/', activeMatch: '/extensions/|/validation/|/components/(' + extensionMatch + ')' },
      { text: 'Recipes', link: '/recipes/', activeMatch: '/recipes/' },
      { text: 'C# API', link: '/csharp/', activeMatch: '/csharp/' },
      { text: 'Showcase', link: '/showcase/', activeMatch: '/showcase/' },
      { text: 'Inspector', link: '/inspector/', activeMatch: '/inspector/' },
      { text: 'Project', activeMatch: '/(blog|releases)/', items: [
        { text: 'Release notes', link: '/releases/' },
        { text: 'Blog', link: '/blog/' },
        { text: 'Roadmap', link: '/releases/roadmap' },
      ] },
      // This is a separately built Avalonia WASM document under public/, not a VitePress route.
      // The explicit filename prevents the client router and development server from treating it
      // as a missing Markdown page.
      { text: 'Playground', link: '/playground/index.html', target: '_self' },
    ],

    sidebar: {
      '/extensions/': extensionsSidebar,
      '/validation/': [...extensionsSidebar, ...validationSidebar],
      ...Object.fromEntries(extensionSlugs.map(slug => [`/components/${slug}`, extensionsSidebar])),

      '/releases/': [
      {
        text: 'Release notes',
        items: [
          { text: 'All releases', link: '/releases/' },
          { text: '0.1.0 — first release', link: '/releases/0.1.0' },
          { text: 'Changelog', link: '/releases/changelog' },
        ],
      },
      {
        text: 'Planning',
        items: [
          { text: 'Compatibility', link: '/releases/compatibility' },
          { text: 'Versioning and upgrading', link: '/releases/versioning' },
          { text: 'Roadmap and known gaps', link: '/releases/roadmap' },
          { text: 'Beta manual testing', link: '/releases/beta-testing' },
        ],
      },
      { text: 'Legal', items: [{ text: 'Licenses', link: '/releases/licenses' }] },
      ],

      // Built from the posts themselves, newest first, so a new post needs no entry here.
      '/blog/': [
        {
          text: 'Blog',
          items: [
            { text: 'All posts', link: '/blog/' },
            ...blogPosts(),
          ],
        },
      ],

      '/csharp/': [
      {
        text: 'C# API',
        items: [
          { text: 'Overview', link: '/csharp/' },
          { text: 'Code-first setup', link: '/csharp/code-first' },
        ],
      },
      {
        text: 'Build on Millwork',
        items: [
          { text: 'Derive from a control', link: '/csharp/derive' },
          { text: 'Draw your own chart', link: '/csharp/own-chart' },
          { text: 'Make a field of your own', link: '/csharp/own-field' },
          { text: 'Use the models on their own', link: '/csharp/models' },
          { text: 'Chart data types', link: '/csharp/chart-data' },
          { text: 'Markdown helpers', link: '/csharp/markdown' },
          { text: 'Overridable members', link: '/csharp/overridable-members' },
        ],
      },
      {
        text: 'Reference',
        items: [
          { text: 'All namespaces', link: '/csharp/classes' },
          ...namespaceTree(),
        ],
      },
      ],

      '/inspector/': [
      {
        text: 'Inspector',
        items: [
          { text: 'Install and open', link: '/inspector/' },
          { text: 'Track down a problem', link: '/inspector/problems' },
        ],
      },
      {
        text: 'What it shows',
        items: [
          { text: 'Controls', link: '/inspector/controls' },
          { text: 'Timeline', link: '/inspector/timeline' },
          { text: 'Diagnostics', link: '/inspector/diagnostics' },
          { text: 'Requests and mocks', link: '/inspector/network' },
        ],
      },
      {
        text: 'Connect it',
        items: [
          { text: 'Go to source', link: '/inspector/source' },
          { text: 'Agents and browsers', link: '/inspector/agents' },
          { text: 'Options and limits', link: '/inspector/options' },
        ],
      },
      ],

      '/recipes/': [
      {
        text: 'Recipes',
        collapsed: false,
        items: [
          { text: 'All recipes', link: '/recipes/' },
          { text: 'Application patterns', collapsed: false, items: [
            { text: 'Content states', link: '/recipes/content-states' },
            { text: 'MVVM dialog', link: '/recipes/mvvm-dialog' },
            { text: 'Settings form', link: '/recipes/settings-form' },
            { text: 'Touch-friendly layout', link: '/recipes/touch-layout' },
          ] },
          { text: 'Customization patterns', collapsed: false, items: [
            { text: 'Behavior overrides', link: '/recipes/behavior-overrides' },
            { text: 'Control themes', link: '/recipes/control-themes' },
            { text: 'Custom dropdown items', link: '/recipes/custom-items' },
          ] },
        ],
      },
      ],

      '/guide/': [
      {
        text: 'Guide',
        items: [
          { text: 'Getting started', link: '/guide/getting-started' },
          { text: 'How the API is organized', link: '/guide/api-design' },
          { text: 'Advanced controls', link: '/guide/advanced-controls' },
          { text: 'Data workflows', link: '/guide/data-workflows' },
          { text: 'Extending controls', link: '/guide/extending-controls' },
          { text: 'Theming', link: '/guide/theming' },
          { text: 'Styling', link: '/guide/styling' },
          { text: 'Platforms', link: '/guide/platforms' },
          { text: 'Pages that fit a phone', link: '/guide/responsive-pages' },
          { text: 'Adaptive axis', link: '/guide/adaptive' },
        ],
      },
      ],

      '/components/': [
      { text: 'Recent additions', items: [
        { text: 'Tree Selection and Hierarchy', link: '/components/tree-select' },
        { text: 'Tree Grid', link: '/components/tree-grid' },
        { text: 'Data View', link: '/components/data-view' },
        { text: 'Command Palette', link: '/components/command-palette' },
        { text: 'Date, Time and Timestamp Ranges', link: '/components/temporal-ranges' },
        { text: 'Data Paginator', link: '/components/data-paginator' },
        { text: 'Avatar Groups, Badges and Button Groups', link: '/components/composition-helpers' },
        { text: 'Popover', link: '/components/popover' },
      ] },
      {
        text: 'Components',
        items: [
          { text: 'All Components', link: '/components/' },
          ...categories.map(category => ({
            text: category.text,
            collapsed: true,
            items: category.items.map(item => ({ text: item.text, link: `/components/${item.slug}` })),
          })),
        ],
      },
      ],
    },

    socialLinks: [
      { icon: 'github', link: 'https://github.com/chrizpro/Millwork' },
    ],

    footer: {
      message: 'Released under the <a href="https://github.com/chrizpro/Millwork/blob/main/LICENSE">MIT License</a>. Avalonia is a registered trademark of AvaloniaUI OÜ. Millwork is an independent project.',
      copyright: 'Copyright © Christopher Williams',
    },
  },

  // Class pages and component pages hold long member tables, which custom.css lays out for reading on any width.
  transformPageData(pageData) {
    const kind = /^\*\*Namespace:\*\* /m.test(fs.existsSync(path.resolve(__dirname, '..', pageData.relativePath))
      ? fs.readFileSync(path.resolve(__dirname, '..', pageData.relativePath), 'utf-8') : '') ? 'millwork-class-page'
      : pageData.relativePath.startsWith('components/') ? 'millwork-component-page' : undefined
    if (kind) pageData.frontmatter.pageClass = kind
  },

  vite: {
    plugins: [inheritedMembers()],
    server: {
      fs: {
        // The playground build output is copied into docs/public at build time.
        strict: false,
      },
    },
  },
})
