
import { useCallback, useEffect, useMemo, useRef, useState } from 'react'
import ReactMarkdown from 'react-markdown'

import {
  Brain,
  CheckCircle2,
  ChevronRight,
  Clapperboard,
  ClipboardCheck,
  FileText,
  LayoutDashboard,
  RefreshCw,
  Upload,
  Sparkles,
  Users,
  Video,
  X,
  XCircle,
} from 'lucide-react'
import './App.css'
import SubmissionDashboard from './SubmissionDashboard'

type Page = 'overview' | 'profile' | 'ideas' | 'evidence' | 'submission'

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

interface ComplianceEvidence {
  start: number
  end: number
  quote?: string
  word?: string
}

interface RequirementCheck {
  requirement: string
  status: string
  explanation: string
  feedback?: string
  evidence?: ComplianceEvidence[]
}

interface RestrictionCheck {
  restriction: string
  status: string
  explanation: string
  evidence?: ComplianceEvidence[]
}

interface Verdict {
  title: string
  explanation: string
}

interface ReshootScene {
  time: string
  show: string
  say: string
}

interface ReshootPlan {
  estimatedDuration: number
  scenes: ReshootScene[]
}

interface ComplianceReport {
  keyMessageChecks: RequirementCheck[]
  callToAction: RequirementCheck
  restrictionChecks: RestrictionCheck[]
  audienceRelevance: RequirementCheck
  verdict?: Verdict
  reshootPlan?: ReshootPlan
  overallFeedback: string[]
  durationCheck: {
    requirement: string
    status: string
    actualDuration: number
    explanation: string
  }
  visualCheck: {
    requirement: string
    status: string
    explanation: string
  }
  overallStatus: string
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
  { id: 'submission', label: 'Submission Review', icon: ClipboardCheck },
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
// const API_BASE_URL = 'https://creator-intelligence-api-2scu.onrender.com'
const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || ''
function App() {
  const [activePage, setActivePage] = useState<Page>('overview')
  const [analysis, setAnalysis] = useState<Analysis | null>(null)
  const [loading, setLoading] = useState(true)
  const [runningAnalysis, setRunningAnalysis] = useState(false)
  const [error, setError] = useState('')
  const [selectedFile, setSelectedFile] = useState<File | null>(null)
  const [transcribing, setTranscribing] = useState(false)
  const [analyzingSubmission, setAnalyzingSubmission] = useState(false)
  const [submissionId, setSubmissionId] = useState('')
  const [uploadedFileName, setUploadedFileName] = useState('')
  const [submissionReport, setSubmissionReport] =
    useState<ComplianceReport | null>(null)

  const loadAnalysis = useCallback(async () => {
    try {
      setError('')

      const response = await fetch(`${API_BASE_URL}/api/ai/latest-analysis`)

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

      const response = await fetch(`${API_BASE_URL}/api/ai/analyze`, {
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

  const handleSubmissionFileChange = (file: File | null) => {
    setSelectedFile(file)
    setSubmissionId('')
    setUploadedFileName('')
    setSubmissionReport(null)
  }

  const resetSubmission = () => {
    setSelectedFile(null)
    setSubmissionId('')
    setUploadedFileName('')
    setSubmissionReport(null)
  }

  const uploadSubmission = async () => {
    if (!selectedFile) {
      setError('Please select an MP4 video first.')
      return
    }

    try {
      setTranscribing(true)
      setError('')
      setSubmissionReport(null)
      setSubmissionId('')

      const formData = new FormData()
      formData.append('file', selectedFile)

      const response = await fetch(`${API_BASE_URL}/api/ai/submissions/transcribe`, {
        method: 'POST',
        body: formData,
      })

      const data = await response.json()

      if (!response.ok) {
        throw new Error(
          data.detail ||
            data.message ||
            `Video transcription failed (${response.status}).`,
        )
      }

      setSubmissionId(data.submissionId)
      setUploadedFileName(data.originalFilename || selectedFile.name)
    } catch (err) {
      setError(
        err instanceof Error ? err.message : 'Could not upload video.',
      )
    } finally {
      setTranscribing(false)
    }
  }

  const analyzeSubmission = async () => {
    if (!submissionId) return

    try {
      setAnalyzingSubmission(true)
      setError('')

      const response = await fetch(
       `${API_BASE_URL}/api/ai/submissions/${submissionId}/analyze`,
        { method: 'POST' },
      )

      const data = await response.json()

      if (!response.ok) {
        throw new Error(
          data.detail ||
            data.message ||
            `Compliance analysis failed (${response.status}).`,
        )
      }

      if (!data.complianceReport) {
        throw new Error('The API response did not contain a compliance report.')
      }

      setSubmissionReport(data.complianceReport)
    } catch (err) {
      setError(
        err instanceof Error ? err.message : 'Could not analyze submission.',
      )
    } finally {
      setAnalyzingSubmission(false)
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
            {activePage !== 'submission' && (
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
            )}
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

          {activePage === 'submission' && submissionReport ? (
            <SubmissionDashboard
              report={submissionReport}
              file={selectedFile}
              onReset={resetSubmission}
            />
          ) : activePage === 'submission' ? (
            <SubmissionPage
              selectedFile={selectedFile}
              submissionId={submissionId}
              uploadedFileName={uploadedFileName}
              transcribing={transcribing}
              analyzing={analyzingSubmission}
              report={submissionReport}
              onFileChange={handleSubmissionFileChange}
              onUpload={uploadSubmission}
              onAnalyze={analyzeSubmission}
              onReset={resetSubmission}
            />
         
          ) : !analysis ? (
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
          detail="Extracted from video"
        />
        <StatCard
          icon={<CheckCircle2 size={20} />}
          label="Evidence segments extracted"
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

function SubmissionPage({
  selectedFile,
  submissionId,
  uploadedFileName,
  transcribing,
  analyzing,
  report,
  onFileChange,
  onUpload,
  onAnalyze,
  onReset,
}: {
  selectedFile: File | null
  submissionId: string
  uploadedFileName: string
  transcribing: boolean
  analyzing: boolean
  report: ComplianceReport | null
  onFileChange: (file: File | null) => void
  onUpload: () => void
  onAnalyze: () => void
  onReset: () => void
}) {
  const [showFullReport, setShowFullReport] = useState(false)
  const [showTeleprompter, setShowTeleprompter] = useState(false)
  const [activeScene, setActiveScene] = useState(0)
  const [scenes, setScenes] = useState<ReshootScene[]>([])

  useEffect(() => {
    setScenes(report?.reshootPlan?.scenes ?? [])
    setShowFullReport(false)
    setShowTeleprompter(false)
    setActiveScene(0)
  }, [report])

  const passedCount =
    report?.keyMessageChecks.filter((item) => item.status === 'passed').length ?? 0

  const missingCount =
    report?.keyMessageChecks.filter((item) => item.status !== 'passed').length ?? 0

  const totalMessages = report?.keyMessageChecks.length ?? 0

  const updateScene = (
    index: number,
    field: 'show' | 'say',
    value: string,
  ) => {
    setScenes((current) =>
      current.map((scene, sceneIndex) =>
        sceneIndex === index ? { ...scene, [field]: value } : scene,
      ),
    )
  }

  const copyScript = async () => {
    const script = scenes
      .map((scene) => `${scene.time}\n${scene.say}`)
      .join('\n\n')

    try {
      await navigator.clipboard.writeText(script)
    } catch {
      // Clipboard access may be unavailable in some browser contexts.
    }
  }

  const verdictTitle =
    report?.verdict?.title ||
    (report?.overallStatus === 'needs_revision'
      ? 'Your video needs a few changes.'
      : 'Your submission has been reviewed.')

  const verdictExplanation =
    report?.verdict?.explanation ||
    report?.overallFeedback?.[0] ||
    'Review the campaign requirements below.'

  return (
    <section className="submission-page">
      <div className="document-heading">
        <div className="document-icon">
          <ClipboardCheck size={22} />
        </div>
        <div>
          <p className="section-eyebrow">CAMPAIGN FULFILMENT</p>
          <h1>Submission Review</h1>
          <p>See how your video performed and get a simple reshoot plan.</p>
        </div>
      </div>

      {!report && (
        <div className="panel submission-upload-panel">
          <div className="panel-heading">
            <div className="panel-icon purple"><Upload size={19} /></div>
            <div>
              <p className="section-eyebrow">NEW SUBMISSION</p>
              <h3>Upload creator video</h3>
            </div>
          </div>

          <label className="submission-file-picker">
            <input
              type="file"
              accept="video/mp4,.mp4"
              onChange={(event) =>
                onFileChange(event.target.files?.[0] ?? null)
              }
            />
            <Video size={27} />
            <strong>{selectedFile ? selectedFile.name : 'Choose an MP4 video'}</strong>
            <span>
              {selectedFile
                ? `${(selectedFile.size / (1024 * 1024)).toFixed(1)} MB`
                : 'MP4 format · Maximum 100 MB'}
            </span>
          </label>

          <button
            className="run-button"
            onClick={onUpload}
            disabled={!selectedFile || transcribing || analyzing}
          >
            <Upload size={16} />
            {transcribing ? 'Transcribing video...' : 'Upload and transcribe'}
          </button>

          {submissionId && (
            <div className="submission-upload-success">
              <CheckCircle2 size={18} />
              <div>
                <strong>Video transcribed successfully</strong>
                <p>{uploadedFileName}</p>
                <span className="submission-id">Submission ID: {submissionId}</span>
              </div>
            </div>
          )}

          {submissionId && (
            <button
              className="run-button submission-analyze-button"
              onClick={onAnalyze}
              disabled={analyzing}
            >
              <Brain size={16} />
              {analyzing ? 'Analyzing compliance...' : 'Run compliance review'}
            </button>
          )}
        </div>
      )}

      {report && (
        <div className="submission-results">
          <div className="submission-result-heading">
            <div>
              <p className="section-eyebrow">YOUR VIDEO REVIEW</p>
              <h2>Submission results</h2>
              <p>{uploadedFileName}</p>
            </div>
            <span className={`compliance-status ${getComplianceClass(report.overallStatus)}`}>
              {report.overallStatus.replaceAll('_', ' ')}
            </span>
          </div>

          <section
            className={`verdict-card ${
              report.overallStatus === 'needs_revision'
                ? 'verdict-warning'
                : 'verdict-success'
            }`}
          >
            <div className="verdict-content">
              <div className="verdict-icon">
                {report.overallStatus === 'needs_revision' ? (
                  <XCircle size={25} />
                ) : (
                  <CheckCircle2 size={25} />
                )}
              </div>
              <div>
                <h2>{verdictTitle}</h2>
                <p>{verdictExplanation}</p>
              </div>
            </div>

            {scenes.length > 0 && (
              <button
                className="run-button verdict-action"
                onClick={() =>
                  document.getElementById('director-mode')?.scrollIntoView({
                    behavior: 'smooth',
                  })
                }
              >
                <Sparkles size={16} />
                Get my reshoot plan
                <ChevronRight size={16} />
              </button>
            )}
          </section>

          <div className="director-stats">
            <div className="director-stat">
              <CheckCircle2 size={19} />
              <strong>{passedCount} / {totalMessages}</strong>
              <span>Requirements met</span>
            </div>

            <div className="director-stat">
              <Video size={19} />
              <strong>{report.durationCheck.actualDuration.toFixed(1)}s</strong>
              <span>Video duration</span>
              <small>
                {report.durationCheck.status === 'passed'
                  ? 'Within limit'
                  : 'Outside limit'}
              </small>
            </div>

            <div className="director-stat">
              <XCircle size={19} />
              <strong>{missingCount}</strong>
              <span>Messages to improve</span>
            </div>
          </div>

          {scenes.length > 0 && (
            <section className="panel director-panel" id="director-mode">
              <div className="director-heading">
                <div className="panel-icon purple">
                  <Clapperboard size={20} />
                </div>
                <div>
                  <p className="section-eyebrow">DIRECTOR MODE</p>
                  <h2>Your reshoot plan</h2>
                  <p>
                    Follow this {report.reshootPlan?.estimatedDuration ?? 45}-second
                    storyboard to improve your submission.
                  </p>
                </div>
              </div>

              <div className="storyboard">
                {scenes.map((scene, index) => (
                  <article className="storyboard-scene" key={index}>
                    <div className="scene-number">{index + 1}</div>

                    <div className="scene-details">
                      <span className="scene-time">{scene.time}</span>
                      <label>WHAT TO SHOW</label>
                      <textarea
                        value={scene.show}
                        onChange={(event) =>
                          updateScene(index, 'show', event.target.value)
                        }
                        rows={2}
                      />
                    </div>

                    <div className="scene-script">
                      <label>WHAT TO SAY</label>
                      <textarea
                        value={scene.say}
                        onChange={(event) =>
                          updateScene(index, 'say', event.target.value)
                        }
                        rows={2}
                      />
                    </div>
                  </article>
                ))}
              </div>

              <div className="director-actions">
                <button
                  className="run-button"
                  onClick={() => void copyScript()}
                >
                  <FileText size={16} />
                  Copy script
                </button>

                <button
                  className="secondary-action"
                  onClick={() => setShowTeleprompter((value) => !value)}
                >
                  <Video size={16} />
                  {showTeleprompter ? 'Close teleprompter' : 'Open teleprompter'}
                </button>
              </div>

              {showTeleprompter && scenes.length > 0 && (
                <div className="teleprompter">
                  <p className="section-eyebrow">TELEPROMPTER</p>
                  <span>{scenes[activeScene]?.time}</span>
                  <h2>{scenes[activeScene]?.say}</h2>

                  <div className="teleprompter-controls">
                    <button
                      className="secondary-action"
                      disabled={activeScene === 0}
                      onClick={() => setActiveScene((value) => value - 1)}
                    >
                      Previous
                    </button>
                    <span>{activeScene + 1} / {scenes.length}</span>
                    <button
                      className="run-button"
                      disabled={activeScene === scenes.length - 1}
                      onClick={() => setActiveScene((value) => value + 1)}
                    >
                      Next scene
                    </button>
                  </div>
                </div>
              )}
            </section>
          )}

          <section className="full-report-section">
            <button
              className="full-report-toggle"
              onClick={() => setShowFullReport((value) => !value)}
            >
              <span>
                <FileText size={18} />
                {showFullReport ? 'Hide full report' : 'See full report'}
              </span>
              <ChevronRight
                size={18}
                className={showFullReport ? 'rotate-chevron' : ''}
              />
            </button>

            {showFullReport && (
              <div className="full-report-content">
                <section className="panel compliance-section">
                  <p className="section-eyebrow">CAMPAIGN REQUIREMENTS</p>
                  <h3>Key message checks</h3>
                  {report.keyMessageChecks.map((item, index) => (
                    <ComplianceCheckCard key={index} item={item} />
                  ))}
                </section>

                <section className="panel compliance-section">
                  <p className="section-eyebrow">CALL TO ACTION</p>
                  <h3>Download / try the app</h3>
                  <ComplianceCheckCard item={report.callToAction} />
                </section>

                <section className="panel compliance-section">
                  <p className="section-eyebrow">CONTENT SAFETY</p>
                  <h3>Campaign restrictions</h3>
                  {report.restrictionChecks.map((item, index) => (
                    <div className="compliance-check" key={index}>
                      <div className="compliance-check-heading">
                        <strong>{item.restriction}</strong>
                        <span className={`compliance-status ${getComplianceClass(item.status)}`}>
                          {item.status.replaceAll('_', ' ')}
                        </span>
                      </div>
                      <p>{item.explanation}</p>
                      {item.evidence?.map((evidence, evidenceIndex) => (
                        <p className="compliance-evidence-line" key={evidenceIndex}>
                          {formatTime(evidence.start)}–{formatTime(evidence.end)} ·{' '}
                          {evidence.quote || evidence.word || ''}
                        </p>
                      ))}
                    </div>
                  ))}
                </section>

                <section className="panel compliance-section">
                  <p className="section-eyebrow">AUDIENCE FIT</p>
                  <h3>Target audience relevance</h3>
                  <ComplianceCheckCard item={report.audienceRelevance} />
                </section>

                <section className="panel compliance-section">
                  <p className="section-eyebrow">VIDEO REQUIREMENTS</p>
                  <h3>Duration and visual review</h3>
                  <ComplianceCheckCard
                    item={{
                      requirement: report.durationCheck.requirement,
                      status: report.durationCheck.status,
                      explanation: report.durationCheck.explanation,
                    }}
                  />
                  <ComplianceCheckCard
                    item={{
                      requirement: report.visualCheck.requirement,
                      status: report.visualCheck.status,
                      explanation: report.visualCheck.explanation,
                    }}
                  />
                </section>

                <section className="panel compliance-section feedback-section">
                  <p className="section-eyebrow">NEXT STEPS</p>
                  <h3>Recommended improvements</h3>
                  <ol>
                    {report.overallFeedback.map((feedback, index) => (
                      <li key={index}>{feedback}</li>
                    ))}
                  </ol>
                </section>
              </div>
            )}
          </section>

          <button
            className="secondary-action review-another-button"
            onClick={onReset}
          >
            <RefreshCw size={16} />
            Review another video
          </button>
        </div>
      )}
    </section>
  )
}

function getComplianceClass(status: string) {
  switch (status.toLowerCase()) {
    case 'passed':
    case 'clear':
      return 'passed'
    case 'partial':
    case 'manual_review':
    case 'uncertain':
      return 'partial'
    case 'missing':
    case 'potential_issue':
    case 'needs_revision':
      return 'missing'
    default:
      return 'neutral'
  }
}

function ComplianceCheckCard({ item }: { item: RequirementCheck }) {
  return (
    <article className="compliance-check">
      <div className="compliance-check-heading">
        <strong>{item.requirement}</strong>
        <span className={`compliance-status ${getComplianceClass(item.status)}`}>
          {item.status.replaceAll('_', ' ')}
        </span>
      </div>
      <p>{item.explanation}</p>

      {item.evidence && item.evidence.length > 0 && (
        <div className="compliance-evidence">
          <strong>Transcript evidence</strong>
          {item.evidence.map((evidence, index) => (
            <p key={index}>
              <span>{formatTime(evidence.start)}–{formatTime(evidence.end)}</span>
              {evidence.quote || evidence.word || 'Transcript reference'}
            </p>
          ))}
        </div>
      )}

      {item.feedback && (
        <div className="compliance-feedback">
          <strong>Suggested improvement</strong>
          <p>{item.feedback}</p>
        </div>
      )}
    </article>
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
