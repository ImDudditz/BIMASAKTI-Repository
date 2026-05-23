<template>
  <div class="container animate-fade-in">
    <!-- Main Dashboard Header Info Page Name -->
    <div class="dashboard-header" style="margin-bottom: 24px;">
      <div class="header-text">
        <h2 style="font-size: 1.8rem; font-weight: 750; color: var(--text-dark);">{{ getRoleTitle }} Workspace</h2>
        <p class="subtitle" style="color: var(--text-muted); font-size: 0.95rem; margin-top: 4px;">Manage secure documents, submissions, and approvals under SAKTI pipelines.</p>
      </div>
    </div>

    <!-- ==================== ADMINLTE INFO BOXES ==================== -->
    <div class="info-box-grid" v-if="documents.length > 0">
      <!-- Info Box: Total Docs -->
      <div class="info-box">
        <span class="info-box-icon bg-info">📂</span>
        <div class="info-box-content">
          <span class="info-box-text">Total Documents</span>
          <span class="info-box-number">{{ documents.length }}</span>
        </div>
      </div>

      <!-- Info Box: Pending Review (only shown to Staff and Superior) -->
      <div class="info-box" v-if="userRole === 'Superior' || userRole === 'Staff'">
        <span class="info-box-icon bg-warning">⏳</span>
        <div class="info-box-content">
          <span class="info-box-text">Pending Audit</span>
          <span class="info-box-number">{{ getPendingCount }}</span>
        </div>
      </div>

      <!-- Info Box: Approved Release -->
      <div class="info-box">
        <span class="info-box-icon bg-success">✅</span>
        <div class="info-box-content">
          <span class="info-box-text">Approved & Released</span>
          <span class="info-box-number">{{ getApprovedCount }}</span>
        </div>
      </div>
    </div>

    <!-- Feedback Alerts -->
    <div class="alert alert-success" v-if="successMessage">
      <svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M22 11.08V12a10 10 0 1 1-5.93-9.14"></path><polyline points="22 4 12 14.01 9 11.01"></polyline></svg>
      <span>{{ successMessage }}</span>
    </div>
    <div class="alert alert-danger" v-if="errorMessage">
      <svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="12" cy="12" r="10"></circle><line x1="12" y1="8" x2="12" y2="12"></line><line x1="12" y1="16" x2="12.01" y2="16"></line></svg>
      <span>{{ errorMessage }}</span>
    </div>

    <!-- ==================== STAFF WORKSPACE ==================== -->
    <div class="workspace-grid" v-if="userRole === 'Staff'">
      <!-- Submit File Section -->
      <div class="card card-primary submit-card">
        <div class="card-header">
          <h3 class="card-title">Submit New Document</h3>
        </div>
        <div class="card-body">
          <form @submit.prevent="handleUpload" class="upload-form">
            <div class="form-group">
              <label class="form-label">Document Title</label>
              <input 
                type="text" 
                class="form-control" 
                v-model="uploadForm.title" 
                placeholder="e.g. Q3 Financial Report" 
                required 
              />
            </div>

            <div class="form-group">
              <label class="form-label">Description / Summary</label>
              <textarea 
                class="form-control" 
                v-model="uploadForm.description" 
                placeholder="Provide a summary of the uploaded document contents..."
              ></textarea>
            </div>

            <div class="form-group">
              <label class="form-label">Attach File</label>
              <div 
                class="drop-zone" 
                :class="{ 'drag-over': isDragging }"
                @dragover.prevent="isDragging = true"
                @dragleave.prevent="isDragging = false"
                @drop.prevent="handleFileDrop"
                @click="triggerFileInput"
              >
                <div class="drop-zone-content" v-if="!uploadForm.file">
                  <span class="upload-icon">📂</span>
                  <span class="drop-text">Drag & drop your file here or <span class="browse">browse</span></span>
                  <span class="file-limits">PDF, Word, Excel, Images up to 25MB</span>
                </div>
                <div class="selected-file" v-else>
                  <span class="file-icon">📄</span>
                  <span class="file-name">{{ uploadForm.file.name }}</span>
                  <span class="file-size">({{ formatBytes(uploadForm.file.size) }})</span>
                  <button type="button" class="btn-clear" @click.stop="clearSelectedFile">✕</button>
                </div>
                <input 
                  type="file" 
                  ref="fileInputRef" 
                  class="hidden-file-input" 
                  @change="handleFileSelect" 
                />
              </div>
            </div>

            <button type="submit" class="btn btn-primary w-100" :disabled="uploadLoading">
              <span v-if="uploadLoading" class="btn-spinner"></span>
              <span v-else>Submit for Superior Review</span>
            </button>
          </form>
        </div>
      </div>

      <!-- Staff Personal Submissions -->
      <div class="card card-primary table-card">
        <div class="card-header">
          <h3 class="card-title">Your Submissions</h3>
          <div class="card-tools">
            <button class="btn btn-secondary btn-sm" @click="fetchDocuments" style="padding: 4px 10px;">🔄 Sync</button>
          </div>
        </div>
        <div class="card-body">
          <div v-if="loading" class="loading-state">
            <div class="skeleton-ring"></div>
            <span>Loading submissions...</span>
          </div>

          <div v-else-if="documents.length === 0" class="empty-state">
            <span class="empty-icon">📭</span>
            <h4>No submissions found</h4>
            <p>You haven't uploaded any documents yet.</p>
          </div>

          <div v-else class="table-container">
            <table class="data-table">
              <thead>
                <tr>
                  <th>Document</th>
                  <th>Status</th>
                  <th>Submitted At</th>
                  <th>Comments / Notes</th>
                  <th>Actions</th>
                </tr>
              </thead>
              <tbody>
                <tr v-for="doc in sortedDocuments" :key="doc.id">
                  <td>
                    <div class="doc-info">
                      <span class="doc-title">{{ doc.title }}</span>
                      <span class="doc-file-meta">📁 {{ doc.fileName }}</span>
                    </div>
                  </td>
                  <td>
                    <span :class="['badge', getStatusBadgeClass(doc.status)]">
                      {{ doc.status }}
                    </span>
                  </td>
                  <td>{{ formatDate(doc.submittedAt) }}</td>
                  <td>
                    <span class="review-comment" v-if="doc.comments">
                      "{{ doc.comments }}"
                    </span>
                    <span class="text-muted italic" v-else-if="doc.status === 'Pending'">
                      Awaiting review
                    </span>
                    <span class="text-muted" v-else>No comments</span>
                  </td>
                  <td>
                    <button 
                      class="btn btn-secondary btn-xs" 
                      @click="downloadDocument(doc)"
                      title="Download File"
                    >
                      📥 Download
                    </button>
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        </div>
      </div>
    </div>

    <!-- ==================== SUPERIOR WORKSPACE ==================== -->
    <div class="card card-warning full-workspace-card" v-if="userRole === 'Superior'">
      <div class="card-header">
        <div>
          <h3 class="card-title" style="margin-bottom: 0;">Repository Documents Manager</h3>
        </div>
        
        <!-- Filter Tabs -->
        <div class="card-tools">
          <div class="filter-tabs" style="margin-right: 12px;">
            <button 
              :class="['tab-btn', { active: superiorTab === 'pending' }]"
              @click="superiorTab = 'pending'"
              style="padding: 6px 12px; font-size: 0.8rem;"
            >
              Pending Action ({{ getPendingCount }})
            </button>
            <button 
              :class="['tab-btn', { active: superiorTab === 'all' }]"
              @click="superiorTab = 'all'"
              style="padding: 6px 12px; font-size: 0.8rem;"
            >
              All Documents ({{ documents.length }})
            </button>
          </div>
          <button class="btn btn-secondary btn-sm" @click="fetchDocuments" style="padding: 4px 10px;">🔄 Sync</button>
        </div>
      </div>
      <div class="card-body">
        <div v-if="loading" class="loading-state">
          <div class="skeleton-ring"></div>
          <span>Fetching repository data...</span>
        </div>

        <div v-else-if="filteredSuperiorDocs.length === 0" class="empty-state">
          <span class="empty-icon">🎉</span>
          <h4>All clear!</h4>
          <p>No documents require immediate attention.</p>
        </div>

        <div v-else class="table-container">
          <table class="data-table">
            <thead>
              <tr>
                <th>Document Details</th>
                <th>Submitted By</th>
                <th>Status</th>
                <th>Submitted At</th>
                <th>Audit Summary</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="doc in filteredSuperiorDocs" :key="doc.id">
                <td>
                  <div class="doc-info">
                    <span class="doc-title">{{ doc.title }}</span>
                    <span class="doc-file-meta">📄 {{ doc.fileName }}</span>
                    <p class="doc-desc" v-if="doc.description">{{ doc.description }}</p>
                  </div>
                </td>
                <td>
                  <span class="user-badge">{{ doc.submittedBy?.username || 'Staff' }}</span>
                </td>
                <td>
                  <span :class="['badge', getStatusBadgeClass(doc.status)]">
                    {{ doc.status }}
                  </span>
                </td>
                <td>{{ formatDate(doc.submittedAt) }}</td>
                <td>
                  <div v-if="doc.status !== 'Pending'" class="audit-info">
                    <span class="reviewer-badge">Reviewed by: {{ doc.approvedBy?.username || 'Superior' }}</span>
                    <span class="review-date">On: {{ formatDate(doc.reviewedAt) }}</span>
                    <p class="review-feedback" v-if="doc.comments">"{{ doc.comments }}"</p>
                  </div>
                  <span class="text-muted italic" v-else>Awaiting Review</span>
                </td>
                <td>
                  <div class="action-buttons">
                    <button 
                      v-if="doc.status === 'Pending'" 
                      class="btn btn-primary btn-xs" 
                      @click="openReviewModal(doc)"
                    >
                      🔍 Review & Action
                    </button>
                    <button 
                      class="btn btn-secondary btn-xs" 
                      @click="downloadDocument(doc)"
                      title="Download File"
                    >
                      📥 File
                    </button>
                  </div>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>
    </div>

    <!-- ==================== CUSTOMER WORKSPACE ==================== -->
    <div class="card card-success full-workspace-card" v-if="userRole === 'Customer'">
      <div class="card-header">
        <div>
          <h3 class="card-title" style="margin-bottom: 0;">Approved Documents Directory</h3>
        </div>
        <div class="card-tools">
          <button class="btn btn-secondary btn-sm" @click="fetchDocuments" style="padding: 4px 10px;">🔄 Sync Directory</button>
        </div>
      </div>
      <div class="card-body">
        <div v-if="loading" class="loading-state">
          <div class="skeleton-ring"></div>
          <span>Syncing document directory...</span>
        </div>

        <div v-else-if="documents.length === 0" class="empty-state">
          <span class="empty-icon">🔒</span>
          <h4>No files available</h4>
          <p>There are currently no approved files in the repository directory.</p>
        </div>

        <div v-else class="document-grid">
          <div 
            class="doc-card" 
            v-for="doc in documents" 
            :key="doc.id"
          >
            <div class="doc-card-header">
              <span class="doc-card-icon">📄</span>
              <div class="doc-card-details">
                <h4 class="doc-card-title">{{ doc.title }}</h4>
                <span class="doc-card-filename">{{ doc.fileName }}</span>
              </div>
            </div>
            <p class="doc-card-desc" v-if="doc.description">{{ doc.description }}</p>
            <p class="doc-card-desc italic text-muted" v-else>No description provided.</p>
            
            <div class="doc-card-footer">
              <div class="approval-meta">
                <span class="authorized-label">Authorized On</span>
                <span class="authorized-date">{{ formatDate(doc.reviewedAt) }}</span>
              </div>
              <button class="btn btn-primary btn-sm" @click="downloadDocument(doc)">
                📥 Download File
              </button>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- ==================== SUPERIOR REVIEW MODAL ==================== -->
    <div class="modal-overlay" v-if="reviewModal.visible">
      <div class="glass-card modal-card animate-fade-in" style="padding: 24px;">
        <div class="modal-header" style="margin-bottom: 16px;">
          <h3>Review Document</h3>
          <button class="btn-clear" @click="closeReviewModal">✕</button>
        </div>

        <div class="modal-body" v-if="reviewModal.document">
          <div class="review-details">
            <div class="detail-row">
              <span class="detail-label">Title</span>
              <span class="detail-value">{{ reviewModal.document.title }}</span>
            </div>
            <div class="detail-row">
              <span class="detail-label">File</span>
              <span class="detail-value text-primary">{{ reviewModal.document.fileName }}</span>
            </div>
            <div class="detail-row" v-if="reviewModal.document.description">
              <span class="detail-label">Description</span>
              <p class="detail-desc">{{ reviewModal.document.description }}</p>
            </div>
            <div class="detail-row">
              <span class="detail-label">Submitted By</span>
              <span class="detail-value">{{ reviewModal.document.submittedBy?.username || 'Staff' }}</span>
            </div>
            <div class="detail-row">
              <span class="detail-label">Submitted On</span>
              <span class="detail-value">{{ formatDate(reviewModal.document.submittedAt) }}</span>
            </div>
          </div>

          <hr class="modal-divider" />

          <div class="review-action-form">
            <div class="form-group">
              <label class="form-label">Review Verdict Comments</label>
              <textarea 
                class="form-control" 
                v-model="reviewModal.comments" 
                placeholder="Provide reasons, annotations, or audit details for your decision..."
                required
              ></textarea>
            </div>

            <div class="modal-actions">
              <button 
                class="btn btn-secondary" 
                @click="closeReviewModal" 
                :disabled="reviewModal.loading"
              >
                Cancel
              </button>
              <button 
                class="btn btn-danger" 
                @click="submitReview('Rejected')" 
                :disabled="reviewModal.loading"
              >
                Reject Document
              </button>
              <button 
                class="btn btn-success" 
                @click="submitReview('Approved')" 
                :disabled="reviewModal.loading"
              >
                Approve & Release
              </button>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted } from 'vue'
import api from '../src/api.js'

// User session variables
const userId = ref(null)
const username = ref('')
const userRole = ref('')

// State variables
const documents = ref([])
const loading = ref(false)
const superiorTab = ref('pending') // 'pending' or 'all'

// Alert helpers
const successMessage = ref('')
const errorMessage = ref('')

// Upload state (Staff)
const fileInputRef = ref(null)
const isDragging = ref(false)
const uploadLoading = ref(false)
const uploadForm = reactive({
  title: '',
  description: '',
  file: null
})

// Review state (Superior)
const reviewModal = reactive({
  visible: false,
  document: null,
  comments: '',
  loading: false
})

onMounted(() => {
  const userJson = localStorage.getItem('bimasakti_user')
  if (userJson) {
    const user = JSON.parse(userJson)
    userId.value = user.id
    username.value = user.username
    userRole.value = user.role
    
    // Fetch document list
    fetchDocuments()
  }
})

// Titles based on active Roles
const getRoleTitle = computed(() => {
  if (userRole.value === 'Staff') return 'Staff Document Submission'
  if (userRole.value === 'Superior') return 'Executive Approval Hub'
  if (userRole.value === 'Customer') return 'Client Document Repository'
  return 'User'
})

// Document counts helpers
const getPendingCount = computed(() => {
  return documents.value.filter(d => d.status === 'Pending').length
})

const getApprovedCount = computed(() => {
  return documents.value.filter(d => d.status === 'Approved').length
})

// Sort documents by date (newest first)
const sortedDocuments = computed(() => {
  return [...documents.value].sort((a, b) => new Date(b.submittedAt) - new Date(a.submittedAt))
})

// Filter documents for superior view
const filteredSuperiorDocs = computed(() => {
  if (superiorTab.value === 'pending') {
    return sortedDocuments.value.filter(d => d.status === 'Pending')
  }
  return sortedDocuments.value
})

// Fetch documents from backend API
const fetchDocuments = async () => {
  loading.value = true
  errorMessage.value = ''
  try {
    const response = await api.get('/api/documents')
    documents.value = response.data
  } catch (error) {
    console.error('Fetch error:', error)
    errorMessage.value = 'Failed to synchronize repository documents.'
  } finally {
    loading.value = false
  }
}

// Format date nicely
const formatDate = (dateStr) => {
  if (!dateStr) return '-'
  return new Date(dateStr).toLocaleString('en-US', {
    year: 'numeric',
    month: 'short',
    day: 'numeric',
    hour: '2-digit',
    minute: '2-digit'
  })
}

// Convert bytes to readable file size
const formatBytes = (bytes, decimals = 2) => {
  if (!bytes) return '0 Bytes'
  const k = 1024
  const dm = decimals < 0 ? 0 : decimals
  const sizes = ['Bytes', 'KB', 'MB', 'GB']
  const i = Math.floor(Math.log(bytes) / Math.log(k))
  return parseFloat((bytes / Math.pow(k, i)).toFixed(dm)) + ' ' + sizes[i]
}

// Class selectors for Status badges
const getStatusBadgeClass = (status) => {
  if (status === 'Pending') return 'badge-pending'
  if (status === 'Approved') return 'badge-approved'
  if (status === 'Rejected') return 'badge-rejected'
  return ''
}

// --- FILE UPLOADER LOGIC (Staff) ---
const triggerFileInput = () => {
  fileInputRef.value.click()
}

const handleFileSelect = (event) => {
  const file = event.target.files[0]
  if (file) {
    uploadForm.file = file
  }
}

const handleFileDrop = (event) => {
  isDragging.value = false
  const file = event.dataTransfer.files[0]
  if (file) {
    uploadForm.file = file
  }
}

const clearSelectedFile = () => {
  uploadForm.file = null
  if (fileInputRef.value) {
    fileInputRef.value.value = ''
  }
}

const handleUpload = async () => {
  if (!uploadForm.file || !uploadForm.title) return

  uploadLoading.value = true
  errorMessage.value = ''
  successMessage.value = ''

  const formData = new FormData()
  formData.append('title', uploadForm.title)
  formData.append('description', uploadForm.description)
  formData.append('file', uploadForm.file)

  try {
    await api.post('/api/documents/submit', formData, {
      headers: {
        'Content-Type': 'multipart/form-data'
      }
    })

    successMessage.value = `Document "${uploadForm.title}" submitted successfully!`
    uploadForm.title = ''
    uploadForm.description = ''
    uploadForm.file = null
    if (fileInputRef.value) {
      fileInputRef.value.value = ''
    }

    // Refresh list
    await fetchDocuments()
  } catch (error) {
    console.error('Upload failed:', error)
    errorMessage.value = 'Failed to upload document. Please try again.'
  } finally {
    uploadLoading.value = false
  }
}

// --- SECURE DOWNLOAD PROCESS (All Roles) ---
const downloadDocument = async (doc) => {
  try {
    // Request raw array buffer to attach the JWT headers securely
    const response = await api.get(`/api/documents/${doc.id}/download`, {
      responseType: 'blob'
    })

    // Create localized blob object url
    const blob = new Blob([response.data], { type: response.headers['content-type'] })
    const link = document.createElement('a')
    link.href = window.URL.createObjectURL(blob)
    link.download = doc.fileName
    document.body.appendChild(link)
    link.click()
    document.body.removeChild(link)
    window.URL.revokeObjectURL(link.href)
  } catch (error) {
    console.error('Download error:', error)
    errorMessage.value = `Unauthorized or missing file download: "${doc.title}".`
  }
}

// --- REVIEW MODAL WORKFLOW (Superior) ---
const openReviewModal = (doc) => {
  reviewModal.document = doc
  reviewModal.comments = ''
  reviewModal.visible = true
}

const closeReviewModal = () => {
  reviewModal.visible = false
  reviewModal.document = null
  reviewModal.comments = ''
}

const submitReview = async (status) => {
  if (!reviewModal.document) return
  if (!reviewModal.comments.trim()) {
    alert('Please enter review comments to justify your decision.')
    return
  }

  reviewModal.loading = true
  errorMessage.value = ''
  successMessage.value = ''

  try {
    await api.post(`/api/documents/${reviewModal.document.id}/review`, {
      status: status,
      comments: reviewModal.comments
    })

    successMessage.value = `Document "${reviewModal.document.title}" reviewed successfully: status set to ${status}.`
    closeReviewModal()
    await fetchDocuments()
  } catch (error) {
    console.error('Review failed:', error)
    errorMessage.value = 'Failed to submit review verdict.'
  } finally {
    reviewModal.loading = false
  }
}
</script>

<style scoped>
.dashboard-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  margin-bottom: 32px;
  flex-wrap: wrap;
  gap: 20px;
}

.header-text h2 {
  font-size: 1.8rem;
  color: var(--text-dark);
}

.subtitle {
  color: var(--text-muted);
  font-size: 0.95rem;
  margin-top: 4px;
}

.stats-bar {
  display: flex;
  gap: 16px;
}

.stat-card {
  background: var(--bg-card);
  border: 1px solid var(--border-color);
  padding: 12px 20px;
  border-radius: 8px;
  text-align: center;
  min-width: 100px;
}

.stat-num {
  display: block;
  font-size: 1.5rem;
  font-family: 'Outfit', sans-serif;
  font-weight: 800;
}

.stat-lbl {
  font-size: 0.72rem;
  color: var(--text-muted);
  text-transform: uppercase;
  font-weight: 600;
  letter-spacing: 0.05em;
}

.text-pending { color: var(--status-pending); }
.text-approved { color: var(--status-approved); }

.workspace-grid {
  display: grid;
  grid-template-columns: 1fr 2fr;
  gap: 32px;
}

@media (max-width: 900px) {
  .workspace-grid {
    grid-template-columns: 1fr;
  }
}

.card-subtitle {
  font-size: 0.85rem;
  color: var(--text-muted);
  margin-bottom: 24px;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
  flex-wrap: wrap;
  gap: 16px;
}

/* Dropzone uploader area */
.drop-zone {
  border: 2px dashed var(--border-color);
  border-radius: 8px;
  padding: 30px 20px;
  text-align: center;
  cursor: pointer;
  background: var(--bg-card);
  transition: all var(--transition-fast);
  position: relative;
}

.drop-zone:hover, .drop-zone.drag-over {
  background: var(--bg-card-hover);
  border-color: var(--primary);
  box-shadow: 0 0 12px var(--primary-glow);
}

.drop-zone-content {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 8px;
}

.upload-icon {
  font-size: 2.2rem;
}

.drop-text {
  font-size: 0.9rem;
  color: var(--text-main);
}

.drop-text .browse {
  color: var(--primary);
  font-weight: 600;
  text-decoration: underline;
}

.file-limits {
  font-size: 0.72rem;
  color: var(--text-muted);
}

.selected-file {
  display: flex;
  align-items: center;
  justify-content: center;
  gap: 8px;
  padding: 10px 0;
  background: var(--primary-glow);
  border-radius: 8px;
  border: 1px solid var(--border-color);
}

.file-icon {
  font-size: 1.3rem;
}

.file-name {
  font-size: 0.85rem;
  font-weight: 600;
  max-width: 150px;
  overflow: hidden;
  text-overflow: ellipsis;
  white-space: nowrap;
}

.file-size {
  font-size: 0.75rem;
  color: var(--text-muted);
}

.btn-clear {
  background: transparent;
  border: none;
  color: var(--text-muted);
  cursor: pointer;
  font-weight: bold;
  padding: 4px;
}
.btn-clear:hover {
  color: var(--status-rejected);
}

.hidden-file-input {
  display: none;
}

/* Loading, empty state skeletons */
.loading-state, .empty-state {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  padding: 60px 20px;
  text-align: center;
}

.skeleton-ring {
  width: 40px;
  height: 40px;
  border: 3px solid var(--border-color);
  border-radius: 50%;
  border-top-color: var(--primary);
  animation: spin 1s linear infinite;
  margin-bottom: 16px;
}

.empty-icon {
  font-size: 3rem;
  margin-bottom: 16px;
}

.empty-state h4 {
  margin-bottom: 4px;
}

.empty-state p {
  color: var(--text-muted);
  font-size: 0.9rem;
}

/* Details Table Styling */
.table-container {
  overflow-x: auto;
}

.doc-info {
  display: flex;
  flex-direction: column;
  gap: 2px;
}

.doc-title {
  font-weight: 600;
  color: var(--text-main);
  font-size: 0.95rem;
}

.doc-file-meta {
  font-size: 0.72rem;
  color: var(--text-muted);
  font-family: monospace;
}

.doc-desc {
  font-size: 0.8rem;
  color: var(--text-muted);
  margin-top: 4px;
  max-width: 320px;
}

.review-comment {
  font-size: 0.85rem;
  color: var(--text-main);
  font-style: italic;
  max-width: 250px;
  display: inline-block;
  word-break: break-word;
}

.btn-xs {
  padding: 6px 12px;
  font-size: 0.75rem;
  border-radius: 6px;
}

/* Filter tabs for superior */
.filter-tabs {
  display: flex;
  background: var(--bg-card);
  padding: 4px;
  border-radius: 8px;
  border: 1px solid var(--border-color);
}

.tab-btn {
  background: transparent;
  border: none;
  padding: 8px 16px;
  font-size: 0.82rem;
  color: var(--text-muted);
  font-weight: 600;
  cursor: pointer;
  border-radius: 6px;
  transition: all var(--transition-fast);
}

.tab-btn:hover {
  color: var(--text-main);
}

.tab-btn.active {
  background: var(--primary);
  color: #ffffff;
  box-shadow: 0 4px 10px var(--primary-glow);
}

.user-badge {
  background: var(--bg-card);
  border: 1px solid var(--border-color);
  padding: 4px 10px;
  border-radius: 12px;
  font-size: 0.8rem;
  text-transform: capitalize;
}

.audit-info {
  display: flex;
  flex-direction: column;
  gap: 2px;
  max-width: 250px;
}

.reviewer-badge {
  font-size: 0.72rem;
  color: var(--text-muted);
  font-weight: 600;
  text-transform: capitalize;
}

.review-date {
  font-size: 0.65rem;
  color: var(--text-muted);
}

.review-feedback {
  font-size: 0.85rem;
  color: var(--text-main);
  font-style: italic;
  margin-top: 4px;
  word-break: break-word;
}

.action-buttons {
  display: flex;
  gap: 8px;
}

/* Customer card grid styles */
.doc-card {
  background: var(--bg-card);
  border: 1px solid var(--border-color);
  border-radius: 8px;
  padding: 24px;
  display: flex;
  flex-direction: column;
  justify-content: space-between;
  transition: all var(--transition-normal);
  position: relative;
  overflow: hidden;
}

.doc-card::before {
  content: '';
  position: absolute;
  top: 0;
  left: 0;
  width: 100%;
  height: 4px;
  background: linear-gradient(90deg, var(--status-approved), var(--primary));
}

.doc-card:hover {
  transform: translateY(-5px);
  border-color: var(--border-hover);
  background: var(--bg-card-hover);
  box-shadow: 0 6px 16px rgba(0, 0, 0, 0.05);
}

.doc-card-header {
  display: flex;
  gap: 16px;
  align-items: flex-start;
  margin-bottom: 16px;
}

.doc-card-icon {
  font-size: 2rem;
}

.doc-card-title {
  font-size: 1.1rem;
  font-weight: 700;
  color: var(--text-main);
  line-height: 1.2;
}

.doc-card-filename {
  font-size: 0.72rem;
  color: var(--text-muted);
  font-family: monospace;
}

.doc-card-desc {
  font-size: 0.88rem;
  color: var(--text-muted);
  margin-bottom: 24px;
  line-height: 1.5;
  flex: 1;
}

.doc-card-footer {
  display: flex;
  justify-content: space-between;
  align-items: center;
  border-top: 1px solid var(--border-color);
  padding-top: 16px;
  margin-top: auto;
}

.approval-meta {
  display: flex;
  flex-direction: column;
}

.authorized-label {
  font-size: 0.65rem;
  text-transform: uppercase;
  color: var(--text-muted);
  font-weight: 700;
  letter-spacing: 0.05em;
}

.authorized-date {
  font-size: 0.75rem;
  color: var(--status-approved);
  font-weight: 600;
}

/* Modal Overlay Review System */
.modal-overlay {
  position: fixed;
  top: 0;
  left: 0;
  width: 100vw;
  height: 100vh;
  background: rgba(0, 0, 0, 0.5);
  backdrop-filter: blur(8px);
  z-index: 1000;
  display: flex;
  justify-content: center;
  align-items: center;
}

.modal-card {
  width: 95%;
  max-width: 550px;
  border-radius: 8px;
  border: 1px solid var(--border-color);
  background: var(--bg-card);
}

.modal-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 24px;
  border-bottom: 1px solid var(--border-color);
  padding-bottom: 16px;
}

.modal-body {
  text-align: left;
}

.review-details {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.detail-row {
  display: flex;
  flex-direction: column;
  gap: 4px;
}

.detail-label {
  font-size: 0.72rem;
  text-transform: uppercase;
  color: var(--text-muted);
  font-weight: 700;
  letter-spacing: 0.05em;
}

.detail-value {
  font-size: 0.95rem;
  font-weight: 600;
}

.detail-desc {
  font-size: 0.88rem;
  color: var(--text-muted);
  background: var(--bg-card-hover);
  padding: 10px;
  border-radius: 6px;
  border: 1px solid var(--border-color);
}

.modal-divider {
  border: 0;
  height: 1px;
  background: var(--border-color);
  margin: 20px 0;
}

.modal-actions {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
  margin-top: 24px;
}

/* Spin animations */
@keyframes spin {
  to { transform: rotate(360deg); }
}

.btn-spinner {
  display: inline-block;
  width: 14px;
  height: 14px;
  border: 2px solid rgba(255, 255, 255, 0.3);
  border-radius: 50%;
  border-top-color: #fff;
  animation: spin 1s ease-in-out infinite;
}
</style>
