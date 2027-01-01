/** The seven apps of the showcase, in the order they are shown. */
export type Demo = {
  /** The name of the app, and of its project in the showcase folder. */
  name: string
  slug: string
  /** What it pretends to be. It decides the frame that is drawn around it. */
  kind: 'web' | 'phone' | 'desktop'
  /** Shown in the address bar of a website. */
  address?: string
  /** The color of the app while it loads. */
  color: string
  text: string
  /** What the picture shows, for people who cannot see it. */
  alt: string
}

export const demos: Demo[] = [
  { name: 'Provenance', slug: 'provenance', kind: 'web', address: 'provenance.example', color: '#ffffff', text: 'A department store whose stock comes from museums. Search, filter, fill a basket and check out.', alt: 'The front page of a shop, with a stained glass lamp for sale at $4,890 on a red price tag' },
  { name: 'Fixer', slug: 'fixer', kind: 'desktop', color: '#565756', text: 'A darkroom for photos. Every slider changes the picture, and yours can go in too.', alt: 'A photo editor with a strip of film along the bottom and a photo of Monument Valley, half in color and half in black and white' },
  { name: 'Switchback', slug: 'switchback', kind: 'phone', color: '#12372a', text: 'Day walks, with maps drawn from the shape of the land.', alt: 'A phone with a green app that says Saturday stays dry until five, above a photo of a meadow' },
  { name: 'Downlink', slug: 'downlink', kind: 'web', address: 'downlink.example', color: '#e9e8f1', text: 'A social network for spacecraft. Replies take hours, because light does.', alt: 'A social network where the Juno spacecraft has posted a photo of the storms on Jupiter' },
  { name: 'Backbeat', slug: 'backbeat', kind: 'desktop', color: '#d8d7d1', text: 'A drum machine. It makes every sound itself, and it keeps time.', alt: 'A gray drum machine with red, orange, yellow and white keys, black knobs and a green display' },
  { name: 'Tuppence', slug: 'tuppence', kind: 'phone', color: '#dcefe2', text: 'Pocket money for one child, printed like a banknote.', alt: 'A phone with a mint green app that shows £23.42 on a banknote' },
  { name: 'Frontrunner', slug: 'frontrunner', kind: 'web', address: 'frontrunner.example', color: '#0c3b2a', text: 'Search rankings as a horse race: seven shops, twelve weeks, one winning post.', alt: 'A website that shows the search rankings of seven shops as jockeys on a green race track' },
]
