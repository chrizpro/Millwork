// The sounds of Backbeat, made with the browser's own oscillators and noise. There are no samples.
let audio, noise, out
function start() {
  audio = new AudioContext()
  out = audio.createDynamicsCompressor(); out.threshold.value = -14; out.connect(audio.destination)
  noise = audio.createBuffer(1, audio.sampleRate, audio.sampleRate)
  const data = noise.getChannelData(0)
  for (let i = 0; i < data.length; i++) data[i] = Math.random() * 2 - 1
}
function level(at, peak, length) {
  const gain = audio.createGain()
  gain.gain.setValueAtTime(peak, at); gain.gain.exponentialRampToValueAtTime(0.0008, at + length)
  gain.connect(out); return gain
}
function tone(at, type, from, to, slide, peak, length) {
  const o = audio.createOscillator(); o.type = type
  o.frequency.setValueAtTime(from, at); o.frequency.exponentialRampToValueAtTime(to, at + slide)
  o.connect(level(at, peak, length)); o.start(at); o.stop(at + length)
}
function hiss(at, filter, frequency, q, peak, length) {
  const s = audio.createBufferSource(); s.buffer = noise; s.loop = true
  const f = audio.createBiquadFilter(); f.type = filter; f.frequency.value = frequency; f.Q.value = q
  s.connect(f); f.connect(level(at, peak, length)); s.start(at, Math.random()); s.stop(at + length)
}
// tune: 0.5 to 2, decay: 0.2 to 2
const drums = {
  kick: (t, v, p, d) => { tone(t, 'sine', 160 * p, 46 * p, 0.09, v, 0.55 * d); tone(t, 'triangle', 900, 60, 0.012, v * 0.4, 0.03) },
  snare: (t, v, p, d) => { tone(t, 'triangle', 238 * p, 170 * p, 0.05, v * 0.55, 0.16 * d); hiss(t, 'highpass', 1500 * p, 0.7, v * 0.6, 0.22 * d) },
  clap: (t, v, p, d) => { for (const w of [0, 0.011, 0.023]) hiss(t + w, 'bandpass', 1150 * p, 1.6, v * 0.8, 0.02); hiss(t + 0.032, 'bandpass', 1150 * p, 1.3, v * 0.8, 0.2 * d) },
  tom: (t, v, p, d) => tone(t, 'sine', 210 * p, 98 * p, 0.14, v * 0.85, 0.42 * d),
  rim: (t, v, p, d) => { tone(t, 'square', 1700 * p, 1600 * p, 0.01, v * 0.25, 0.03 * d); tone(t, 'triangle', 480 * p, 450 * p, 0.02, v * 0.6, 0.04 * d) },
  closed: (t, v, p, d) => hiss(t, 'highpass', 8200 * p, 0.8, v * 0.42, 0.055 * d),
  open: (t, v, p, d) => hiss(t, 'highpass', 7600 * p, 0.8, v * 0.4, 0.42 * d),
  cowbell: (t, v, p, d) => { tone(t, 'square', 562 * p, 560 * p, 0.1, v * 0.2, 0.3 * d); tone(t, 'square', 845 * p, 843 * p, 0.1, v * 0.2, 0.3 * d) },
}
// The clock of the sound card moves in small jumps. The steady clock of the page tells the time between them.
let ahead = -Infinity
function now() {
  const page = performance.now() / 1000
  ahead = Math.max(ahead - 0.00001, audio.currentTime - page)
  return page + ahead
}
export function play(drum, volume, tune, decay, wait) {
  if (!audio) start()
  if (audio.state === 'suspended') { audio.resume(); ahead = -Infinity }
  if (volume > 0.001) drums[drum]?.(now() + 0.02 + wait, volume, tune, decay)
}
