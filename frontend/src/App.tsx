
import { useCallback, useEffect, useMemo, useRef, useState, type ReactNode, } from 'react'
import ReactMarkdown from 'react-markdown'

import {
  ArrowDownToLine,
  Brain,
  CheckCircle2,
  ChevronRight,
  Clapperboard,
  Clock3,
  FileText,
  LayoutDashboard,
  RefreshCw,
  Sparkles,
  Users,
  Video,
  XCircle,
} from 'lucide-react'
import './App.css'

type Page = 'overview' | 'profile' | 'ideas' | 'evidence'

interface Creator {
  fullName: string
  email: string
}

interface Campaign {
  campaignName: string
  productName: string
  campaignObjective: string
  targetAudience: string
}

interface TranscriptSegment {
  start: number
  end: number
  text: string
}

interface Evidence {
  id: string
  videoName: string
  videoFile: string
  requestedStart: number
  requestedEnd: number
  videoDuration: number
  verificationStatus: string
  validationErrorsJson?: string
  transcriptSegmentsJson?: string
}

interface Analysis {
  id: string
  analysisStatus: string
  createdAt: string
  creator: Creator
  campaign: Campaign
  creatorProfileMarkdown: string
  campaignIdeasMarkdown: string
  evidence: Evidence[]
}

const navigation: {
  id: Page
  label: string
  icon: typeof LayoutDashboard
}[] = [
  { id: 'overview', label: 'Overview', icon: LayoutDashboard },
  { id: 'profile', label: 'Creator Profile', icon: Users },
  { id: 'ideas', label: 'Campaign Ideas', icon: Sparkles },
  { id: 'evidence', label: 'Video Evidence', icon: Video },
]

function formatDate(value?: string) {
  if (!value) return 'Not available'

  const date = new Date(value)

  if (Number.isNaN(date.getTime())) return 'Not available'

  return date.toLocaleString()
}

function formatTime(seconds: number) {
  if (!Number.isFinite(seconds)) return '00:00'

  const minutes = Math.floor(seconds / 60)
  const remainingSeconds = Math.floor(seconds % 60)

  return `${String(minutes).padStart(2, '0')}:${String(
    remainingSeconds,
  ).padStart(2, '0')}`
}

function parseJsonArray<T>(value?: string): T[] {
  if (!value) return []

  try {
    const parsed = JSON.parse(value)
    return Array.isArray(parsed) ? parsed : []
  } catch {
    return []
  }
}

function App() {
  const [activePage, setActivePage] = useState<Page>('overview')
  const [analysis, setAnalysis] = useState<Analysis | null>(null)
  const [loading, setLoading] = useState(true)
  const [runningAnalysis, setRunningAnalysis] = useState(false)
  const [error, setError] = useState('')

  const loadAnalysis = useCallback(async () => {
    try {
      setError('')

      const response = await fetch('/api/ai/latest-analysis')

      if (!response.ok) {
        if (response.status === 404) {
          setAnalysis(null)
          return
        }

        throw new Error(`Could not load analysis (${response.status}).`)
      }

      const data: Analysis = await response.json()
      setAnalysis(data)
    } catch (err) {
      setError(
        err instanceof Error
          ? err.message
          : 'Something went wrong while loading the analysis.',
      )
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => {
    void loadAnalysis()
  }, [loadAnalysis])

  const runAnalysis = async () => {
    try {
      setRunningAnalysis(true)
      setError('')

      const response = await fetch('/api/ai/analyze', {
        method: 'POST',
      })

      if (!response.ok) {
        const message = await response.text()
        throw new Error(message || `Analysis failed (${response.status}).`)
      }

      await loadAnalysis()
      setActivePage('overview')
    } catch (err) {
      setError(
        err instanceof Error
          ? err.message
          : 'Could not run the analysis.',
      )
    } finally {
      setRunningAnalysis(false)
    }
  }

  const evidence = analysis?.evidence ?? []

  const verifiedCount = evidence.filter(
    (item) => item.verificationStatus?.toLowerCase() === 'verified',
  ).length

  const failedCount = evidence.length - verifiedCount

  const groupedEvidence = useMemo(() => {
    return evidence.reduce<Record<string, Evidence[]>>((groups, item) => {
      const video = item.videoName || item.videoFile || 'Unknown video'
      groups[video] = groups[video] ?? []
      groups[video].push(item)
      return groups
    }, {})
  }, [evidence])

  const pageTitle =
    navigation.find((item) => item.id === activePage)?.label ?? 'Overview'

  if (loading) {
    return (
      <main className="loading-screen">
        <div className="loading-logo">
          <Brain size={30} />
        </div>
        <div className="loading-spinner" />
        <h2>Loading Creator Intelligence</h2>
        <p>Connecting to your analysis...</p>
      </main>
    )
  }

  return (
    <div className="app-shell">
      <aside className="sidebar">
        <div className="brand">
          <div className="brand-icon">
            <Brain size={23} />
          </div>
          <div>
            <h1>Creator<span>IQ</span></h1>
            <p>INTELLIGENCE PLATFORM</p>
          </div>
        </div>

        <div className="sidebar-label">WORKSPACE</div>

        <nav className="sidebar-nav">
          {navigation.map((item) => {
            const Icon = item.icon

            return (
              <button
                key={item.id}
                className={`nav-item ${
                  activePage === item.id ? 'active' : ''
                }`}
                onClick={() => setActivePage(item.id)}
              >
                <Icon size={19} />
                <span>{item.label}</span>
                {activePage === item.id && (
                  <ChevronRight className="nav-chevron" size={16} />
                )}
              </button>
            )
          })}
        </nav>

        <div className="sidebar-bottom">
          <div className="sidebar-status">
            <span className="status-dot" />
            <span>AI service connected</span>
          </div>
          <p>Creator Intelligence Prototype</p>
          <p className="sidebar-version">Local development environment</p>
        </div>
      </aside>

      <main className="main-content">
        <header className="topbar">
          <div>
            <p className="breadcrumb">WORKSPACE / {pageTitle.toUpperCase()}</p>
            <h2>{pageTitle}</h2>
          </div>

          <div className="topbar-actions">
            <span className="connection-label">
              <span className="status-dot" />
              Connected
            </span>
            <button
              className="run-button"
              onClick={runAnalysis}
              disabled={runningAnalysis}
            >
              <RefreshCw
                size={16}
                className={runningAnalysis ? 'spin' : ''}
              />
              {runningAnalysis ? 'Analyzing...' : 'Run Analysis'}
            </button>
          </div>
        </header>

        <div className="page-content">
          {error && (
            <div className="error-banner">
              <XCircle size={18} />
              <span>{error}</span>
              <button onClick={() => setError('')} aria-label="Dismiss error">
                <X size={17} />
              </button>
            </div>
          )}

          {!analysis ? (
            <EmptyState onRun={runAnalysis} running={runningAnalysis} />
          ) : (
            <>
              {activePage === 'overview' && (
                <OverviewPage
                  analysis={analysis}
                  verifiedCount={verifiedCount}
                  failedCount={failedCount}
                  onNavigate={setActivePage}
                />
              )}

              {activePage === 'profile' && (
                <MarkdownPage
                  icon={<Users size={20} />}
                  eyebrow="CREATOR INTELLIGENCE"
                  title="Creator Profile"
                  description="An AI-generated understanding of the creator's existing content."
                  content={analysis.creatorProfileMarkdown}
                  emptyMessage="The creator profile is not available in this analysis."
                />
              )}

              {activePage === 'ideas' && (
                <MarkdownPage
                  icon={<Sparkles size={20} />}
                  eyebrow="CAMPAIGN PERSONALIZATION"
                  title="Campaign Ideas"
                  description="Creative campaign recommendations based on the creator's content and the brand brief."
                  content={analysis.campaignIdeasMarkdown}
                  emptyMessage="Campaign ideas are not available in this analysis."
                />
              )}

              {activePage === 'evidence' && (
                <EvidencePage
                  groups={groupedEvidence}
                  verifiedCount={verifiedCount}
                  failedCount={failedCount}
                />
              )}
            </>
          )}
        </div>
      </main>
    </div>
  )
}

function OverviewPage({
  analysis,
  verifiedCount,
  failedCount,
  onNavigate,
}: {
  analysis: Analysis
  verifiedCount: number
  failedCount: number
  onNavigate: (page: Page) => void
}) {
  return (
    <>
      <section className="welcome-section">
        <div className="welcome-copy">
          <div className="eyebrow">
            <Sparkles size={14} />
            AI-POWERED CREATOR INTELLIGENCE
          </div>
          <h1>
            Understand creators.
            <br />
            <span>Build better campaigns.</span>
          </h1>
          <p>
            Turn creator content and campaign requirements into personalized
            creative direction and verifiable video evidence.
          </p>
        </div>
        <div className="welcome-art">
          <div className="art-orbit orbit-one" />
          <div className="art-orbit orbit-two" />
          <div className="art-core">
            <Brain size={52} />
          </div>
          <div className="art-node node-one"><Video size={17} /></div>
          <div className="art-node node-two"><Sparkles size={17} /></div>
          <div className="art-node node-three"><CheckCircle2 size={17} /></div>
        </div>
      </section>

      <section className="section-heading">
        <div>
          <p className="section-eyebrow">ANALYSIS SNAPSHOT</p>
          <h2>At a glance</h2>
        </div>
        <span className="analysis-status">
          <span className="status-dot" />
          {analysis.analysisStatus || 'Analysis available'}
        </span>
      </section>

      <section className="stats-grid">
        <StatCard
          icon={<Users size={20} />}
          label="Creator"
          value={analysis.creator?.fullName || 'Creator'}
          detail="Analyzed creator"
        />
        <StatCard
          icon={<Clapperboard size={20} />}
          label="Campaign"
          value={analysis.campaign?.campaignName || 'Campaign'}
          detail="Active analysis brief"
        />
        <StatCard
          icon={<Video size={20} />}
          label="Video references"
          value={String(analysis.evidence?.length ?? 0)}
          detail="Timestamped references"
        />
        <StatCard
          icon={<CheckCircle2 size={20} />}
          label="Verified evidence"
          value={String(verifiedCount)}
          detail={`${failedCount} not verified`}
        />
      </section>

      <section className="overview-grid">
        <div className="panel campaign-panel">
          <div className="panel-heading">
            <div className="panel-icon purple"><Clapperboard size={19} /></div>
            <div>
              <p className="section-eyebrow">BRAND BRIEF</p>
              <h3>Campaign overview</h3>
            </div>
          </div>

          <h2>{analysis.campaign?.productName || 'Campaign product'}</h2>
          <p className="campaign-objective">
            {analysis.campaign?.campaignObjective || 'No campaign objective provided.'}
          </p>

          <div className="info-row">
            <span>Campaign</span>
            <strong>{analysis.campaign?.campaignName || 'Not available'}</strong>
          </div>
          <div className="info-row">
            <span>Target audience</span>
            <strong>{analysis.campaign?.targetAudience || 'Not available'}</strong>
          </div>
          <div className="info-row">
            <span>Analysis created</span>
            <strong>{formatDate(analysis.createdAt)}</strong>
          </div>
        </div>

        <div className="panel creator-panel">
          <div className="panel-heading">
            <div className="panel-icon blue"><Brain size={19} /></div>
            <div>
              <p className="section-eyebrow">CREATOR INTELLIGENCE</p>
              <h3>Creator snapshot</h3>
            </div>
          </div>

          <div className="creator-avatar">
            {(analysis.creator?.fullName || 'C').charAt(0).toUpperCase()}
          </div>
          <h2>{analysis.creator?.fullName || 'Creator'}</h2>
          <p className="creator-email">{analysis.creator?.email || ''}</p>

          <button className="text-link" onClick={() => onNavigate('profile')}>
            Explore creator profile <ChevronRight size={16} />
          </button>
        </div>
      </section>

      <section className="panel quick-access">
        <div className="panel-heading">
          <div>
            <p className="section-eyebrow">EXPLORE YOUR RESULTS</p>
            <h3>Analysis workspace</h3>
          </div>
        </div>

        <div className="quick-links">
          <QuickLink
            icon={<Users size={20} />}
            title="Creator Profile"
            description="Explore creator content intelligence."
            onClick={() => onNavigate('profile')}
          />
          <QuickLink
            icon={<Sparkles size={20} />}
            title="Campaign Ideas"
            description="Review personalized creative concepts."
            onClick={() => onNavigate('ideas')}
          />
          <QuickLink
            icon={<Video size={20} />}
            title="Video Evidence"
            description="Inspect timestamped video references."
            onClick={() => onNavigate('evidence')}
          />
        </div>
      </section>
    </>
  )
}

function StatCard({
  icon,
  label,
  value,
  detail,
}: {
  icon: React.ReactNode
  label: string
  value: string
  detail: string
}) {
  return (
    <div className="stat-card">
      <div className="stat-top">
        <span>{label}</span>
        <div className="stat-icon">{icon}</div>
      </div>
      <strong className="stat-value">{value}</strong>
      <span className="stat-detail">{detail}</span>
    </div>
  )
}

function QuickLink({
  icon,
  title,
  description,
  onClick,
}: {
  icon: React.ReactNode
  title: string
  description: string
  onClick: () => void
}) {
  return (
    <button className="quick-link" onClick={onClick}>
      <div className="quick-link-icon">{icon}</div>
      <div>
        <strong>{title}</strong>
        <p>{description}</p>
      </div>
      <ChevronRight size={18} />
    </button>
  )
}

function MarkdownPage({
  icon,
  eyebrow,
  title,
  description,
  content,
  emptyMessage,
}: {
  icon: React.ReactNode
  eyebrow: string
  title: string
  description: string
  content?: string
  emptyMessage: string
}) {
  return (
    <section className="document-page">
      <div className="document-heading">
        <div className="document-icon">{icon}</div>
        <div>
          <p className="section-eyebrow">{eyebrow}</p>
          <h1>{title}</h1>
          <p>{description}</p>
        </div>
      </div>

      <div className="markdown-panel">
        {content?.trim() ? (
          <ReactMarkdown>{content}</ReactMarkdown>
        ) : (
          <div className="empty-state">
            <FileText size={30} />
            <p>{emptyMessage}</p>
          </div>
        )}
      </div>
    </section>
  )
}






function EvidencePage({
  groups,
  verifiedCount,
  failedCount,
}: {
  groups: Record<string, Evidence[]>
  verifiedCount: number
  failedCount: number
}) {
  const videoNames = Object.keys(groups)

  const videoRefs = useRef<Record<string, HTMLVideoElement | null>>({})

  const playFromTimestamp = (videoName: string, seconds: number) => {
    const video = videoRefs.current[videoName]

    if (!video) return

    video.currentTime = seconds
    void video.play().catch(() => {})
  }

  return (
    <section className="evidence-page">
      <div className="document-heading">
        <div className="document-icon">
          <Video size={21} />
        </div>
        <div>
          <p className="section-eyebrow">VIDEO INTELLIGENCE</p>
          <h1>Video Evidence</h1>
          <p>
            Timestamped references identified during campaign analysis.
            Review the transcript evidence behind each reference.
          </p>
        </div>
      </div>

      <div className="evidence-summary">
        <div className="evidence-summary-card">
          <span>Total references</span>
          <strong>{verifiedCount + failedCount}</strong>
        </div>

        <div className="evidence-summary-card">
          <span>Verified</span>
          <strong className="success-text">{verifiedCount}</strong>
        </div>

        <div className="evidence-summary-card">
          <span>Not verified</span>
          <strong className="danger-text">{failedCount}</strong>
        </div>

        <div className="evidence-summary-card">
          <span>Videos analyzed</span>
          <strong>{videoNames.length}</strong>
        </div>
      </div>

      {videoNames.length === 0 ? (
        <div className="panel empty-state">
          <Video size={32} />
          <h3>No video evidence available</h3>
          <p>Run an analysis to generate timestamped video references.</p>
        </div>
      ) : (
        <div className="video-groups">
          {videoNames.map((videoName) => {
            const videoEvidence = groups[videoName]
            const firstEvidence = videoEvidence[0]

            const videoFile = (
              firstEvidence?.videoFile || `${videoName}.mp4`
            )
              .split(/[\\/]/)
              .pop()

            return (
              <div className="panel video-group" key={videoName}>
                <div className="video-group-heading">
                  <div className="video-file-icon">
                    <Video size={20} />
                  </div>

                  <div>
                    <h3>{videoName}</h3>
                    <p>{videoEvidence.length} references</p>
                  </div>
                </div>

                <div className="evidence-player">
                  <video
                    ref={(element) => {
                      videoRefs.current[videoName] = element
                    }}
                    controls
                    preload="metadata"
                    width="100%"
                  >
                    <source
                      src={`/videos/${encodeURIComponent(videoFile || `${videoName}.mp4`)}`}
                      type="video/mp4"
                    />
                    Your browser does not support video playback.
                  </video>
                </div>

                <p className="player-hint">
                  Click any timestamp below to play that moment.
                </p>

                <div className="evidence-list">
                  {videoEvidence.map((item, index) => {
                    const segments = parseJsonArray<TranscriptSegment>(
                      item.transcriptSegmentsJson,
                    )

                    const errors = parseJsonArray<string>(
                      item.validationErrorsJson,
                    )

                    const verified =
                      item.verificationStatus?.toLowerCase() === 'verified'

                    return (
                      <article
                        className="evidence-item"
                        key={item.id || `${videoName}-${index}`}
                      >
                        <div className="evidence-item-top">
                          <button
                            type="button"
                            className="evidence-time evidence-time-button"
                            onClick={() =>
                              playFromTimestamp(
                                videoName,
                                item.requestedStart,
                              )
                            }
                            title="Play this video moment"
                          >
                            <Video size={15} />
                            {formatTime(item.requestedStart)} –{' '}
                            {formatTime(item.requestedEnd)}
                          </button>

                          <span
                            className={`verification-badge ${
                              verified ? 'verified' : 'failed'
                            }`}
                          >
                            {verified ? (
                              <CheckCircle2 size={14} />
                            ) : (
                              <XCircle size={14} />
                            )}
                            {item.verificationStatus || 'Unknown'}
                          </span>
                        </div>

                        <div className="timeline">
                          <div
                            className="timeline-fill"
                            style={{
                              width: `${
                                item.videoDuration > 0
                                  ? Math.min(
                                      100,
                                      Math.max(
                                        0,
                                        ((item.requestedEnd -
                                          item.requestedStart) /
                                          item.videoDuration) *
                                          100,
                                      ),
                                    )
                                  : 0
                              }%`,
                            }}
                          />
                        </div>

                        <p className="evidence-file">
                          <Video size={14} />
                          {item.videoFile || videoName}
                          {item.videoDuration > 0 &&
                            ` · ${formatTime(item.videoDuration)} total duration`}
                        </p>

                        {segments.length > 0 && (
                          <div className="transcript-box">
                            <p className="transcript-label">
                              TRANSCRIPT EVIDENCE
                            </p>

                            {segments.map((segment, segmentIndex) => (
                              <p key={segmentIndex}>
                                <span>
                                  {formatTime(segment.start)}–
                                  {formatTime(segment.end)}
                                </span>
                                {segment.text}
                              </p>
                            ))}
                          </div>
                        )}

                        {errors.length > 0 && (
                          <div className="validation-errors">
                            {errors.map((error, errorIndex) => (
                              <p key={errorIndex}>{error}</p>
                            ))}
                          </div>
                        )}
                      </article>
                    )
                  })}
                </div>
              </div>
            )
          })}
        </div>
      )}
    </section>
  )
}



function EmptyState({
  onRun,
  running,
}: {
  onRun: () => void
  running: boolean
}) {
  return (
    <div className="first-analysis">
      <div className="first-analysis-icon"><Brain size={38} /></div>
      <p className="section-eyebrow">CREATOR INTELLIGENCE</p>
      <h1>Your analysis workspace is ready.</h1>
      <p>
        Run the AI pipeline to analyze the creator videos, generate campaign
        ideas and save timestamped evidence.
      </p>
      <button className="run-button" onClick={onRun} disabled={running}>
        <RefreshCw size={16} className={running ? 'spin' : ''} />
        {running ? 'Analyzing...' : 'Run First Analysis'}
      </button>
    </div>
  )
}

export default App
