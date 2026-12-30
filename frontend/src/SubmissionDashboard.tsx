
import { useEffect, useMemo, useRef, useState } from 'react'
import {
  UserRound,
  Receipt,
  Wallet,
  ChartNoAxesCombined,
  Smartphone,
} from 'lucide-react'
import './SubmissionDashboard.css'

interface Check {
  requirement?: string
  restriction?: string
  status: string
  explanation: string
}

interface Scene {
  time: string
  show: string
  say: string
}

interface Report {
  keyMessageChecks: Check[]
  callToAction: Check
  restrictionChecks: Check[]
  audienceRelevance: Check
  durationCheck: Check & { actualDuration: number }
  visualCheck: Check
  reshootPlan?: { scenes: Scene[] }
  verdict?: { title: string; explanation: string }
  overallFeedback: string[]
  overallStatus: string
}

// Fallback plan used only when the backend sends no reshootPlan.
const FALLBACK: Scene[] = [
  {
    time: '0–5s',
    show: 'Your face, empty wallet',
    say: 'Broke before month-end again?',
  },
  {
    time: '5–18s',
    show: 'Show: adding an expense',
    say: 'I log what I spend in seconds.',
  },
  {
    time: '18–30s',
    show: 'Show: setting a budget',
    say: 'I set a monthly limit.',
  },
  {
    time: '30–38s',
    show: 'Show: spending chart',
    say: 'Now I see where my money goes.',
  },
  {
    time: '38–45s',
    show: 'End with the app and link',
    say: 'Build better saving habits. Try it now.',
  },
]

// Lucide icons used in the reshoot plan.
const ICONS = [
  UserRound,
  Receipt,
  Wallet,
  ChartNoAxesCombined,
  Smartphone,
]

const ok = (status: string) =>
  ['passed', 'clear'].includes(status.toLowerCase())

export default function SubmissionDashboard({
  report,
  file,
  onReset,
}: {
  report: Report
  file: File | null
  onReset: () => void
}) {
  const [open, setOpen] = useState('')
  const [tips, setTips] = useState(false)
  const [prompt, setPrompt] = useState<number | null>(null)

  const video = useRef<HTMLVideoElement>(null)

  const url = useMemo(
    () => (file ? URL.createObjectURL(file) : ''),
    [file]
  )

  useEffect(() => {
    return () => {
      if (url) URL.revokeObjectURL(url)
    }
  }, [url])

  const scenes = report.reshootPlan?.scenes?.length
    ? report.reshootPlan.scenes
    : FALLBACK

  const messages = report.keyMessageChecks
  const all = [...messages, report.callToAction]

  const met = all.filter((c) => ok(c.status)).length
  const missing = messages.filter((c) => !ok(c.status)).length

  const length = report.durationCheck.actualDuration
  const lengthOk = ok(report.durationCheck.status)

  const passed = report.overallStatus === 'passed'
  const offTopic = report.audienceRelevance.status === 'missing'

  const title =
    report.verdict?.title ||
    (passed
      ? 'Nice work: your video is ready.'
      : offTopic
        ? 'Not quite: this video is about a different topic.'
        : 'Almost there: a few changes needed.')

  const unsafe = report.restrictionChecks.filter(
    (c) => !ok(c.status)
  ).length

  const groups: [string, string, boolean, Check[]][] = [
    [
      'Key messages',
      missing ? `${missing} to fix` : 'All good',
      !missing,
      messages,
    ],
    [
      'Call to action',
      ok(report.callToAction.status) ? 'Passed' : 'Fix',
      ok(report.callToAction.status),
      [report.callToAction],
    ],
    [
      'Content safety',
      unsafe ? `${unsafe} to check` : 'All good',
      !unsafe,
      report.restrictionChecks,
    ],
    [
      'Audience fit',
      ok(report.audienceRelevance.status) ? 'Aligned' : 'Not aligned',
      ok(report.audienceRelevance.status),
      [report.audienceRelevance],
    ],
    [
      'Video requirements',
      lengthOk ? 'Check demo' : 'Wrong length',
      lengthOk,
      [report.durationCheck, report.visualCheck],
    ],
  ]

  const jump = () => {
    const v = video.current

    if (!v || !Number.isFinite(v.duration)) return

    v.currentTime = v.duration * 0.25

    v.scrollIntoView({
      behavior: 'smooth',
      block: 'center',
    })
  }

  return (
    <div className="sd">
      <header className="sd-head">
        <div>
          <h1>Submission Review</h1>
          <p>
            See how your video performed and get a simple reshoot plan.
          </p>
        </div>
      </header>

      <section className={`sd-verdict ${passed ? 'good' : ''}`}>
        <span className="sd-badge">
          {passed ? '✓' : '!'}
        </span>

        <div>
          <h2>{title}</h2>
          <p>
            {report.verdict?.explanation ||
              report.overallFeedback[0]}
          </p>
        </div>

        {!passed && (
          <button
            className="sd-btn"
            onClick={() =>
              document
                .getElementById('sd-plan')
                ?.scrollIntoView({ behavior: 'smooth' })
            }
          >
            Get my reshoot plan →
          </button>
        )}
      </section>

      <div className="sd-stats">
        <div className="sd-card">
          <b>
            {met} / {all.length}
          </b>
          <span>Requirements met</span>
        </div>

        <div className="sd-card">
          <b>{length.toFixed(1)}s</b>
          <span>Video duration</span>

          {!lengthOk && (
            <em className="sd-pill warn">
              {length > 60 ? 'Too long' : 'Too short'}
            </em>
          )}
        </div>

        <div className="sd-card">
          <b>{missing}</b>
          <span>Messages to improve</span>
        </div>
      </div>

      <div className="sd-grid">
        <section className="sd-card" id="sd-plan">
          <h3>Your reshoot plan</h3>

          {scenes.map((s, i) => {
            const Icon = ICONS[i % ICONS.length]

            return (
              <div className="sd-scene" key={i}>
                <i className="sd-scene-icon">
                  <Icon size={20} strokeWidth={1.8} />
                </i>

                <em className="sd-pill">{s.time}</em>

                <span>{s.show}</span>

                <q>{s.say}</q>
              </div>
            )
          })}

          <div className="sd-actions">
            <button
              className="sd-btn"
              onClick={() => setPrompt(0)}
            >
              ▶ Open teleprompter
            </button>

            <button
              className="sd-btn ghost"
              onClick={() => setTips(!tips)}
            >
              Filming tips
            </button>
          </div>

          {tips && (
            <p className="sd-tips">
              Face a window for light, hold the phone upright,
              record the app screen clearly, and keep it between
              30 and 60 seconds.
            </p>
          )}
        </section>

        <section className="sd-card">
          <h3>Video timeline</h3>

          {url ? (
            <video ref={video} src={url} controls />
          ) : (
            <p>Video preview is not available.</p>
          )}

          {missing > 0 && url && (
            <button className="sd-marker" onClick={jump}>
              ⚠ Suggested spot for a missing message
            </button>
          )}

          <progress value={met} max={all.length} />

          <span>
            {met} / {all.length} requirements
          </span>
        </section>
      </div>

      <section className="sd-card">
        <h3>Full report</h3>

        {groups.map(([name, tag, good, items]) => (
          <div className="sd-row" key={name}>
            <button
              onClick={() =>
                setOpen(open === name ? '' : name)
              }
              aria-expanded={open === name}
            >
              <strong>{name}</strong>

              <em className={`sd-pill ${good ? 'ok' : 'bad'}`}>
                {tag}
              </em>

              <span>{open === name ? '▴' : '▾'}</span>
            </button>

            {open === name &&
              items.map((c, i) => (
                <p key={i}>
                  <b>{c.requirement || c.restriction}</b>
                  <br />
                  {c.explanation}
                </p>
              ))}
          </div>
        ))}
      </section>

      <button className="sd-btn wide" onClick={onReset}>
        ↻ Upload another video
      </button>

      {prompt !== null && (
        <div
          className="sd-prompter"
          role="dialog"
          aria-label="Teleprompter"
        >
          <span>
            {scenes[prompt].time} · {prompt + 1} of {scenes.length}
          </span>

          <h2>{scenes[prompt].say}</h2>

          <div className="sd-actions">
            <button
              className="sd-btn ghost"
              onClick={() =>
                setPrompt(Math.max(0, prompt - 1))
              }
            >
              Previous
            </button>

            <button
              className="sd-btn"
              onClick={() =>
                setPrompt(
                  Math.min(scenes.length - 1, prompt + 1)
                )
              }
            >
              Next
            </button>

            <button
              className="sd-btn ghost"
              onClick={() => setPrompt(null)}
            >
              Close
            </button>
          </div>
        </div>
      )}
    </div>
  )
}
