<template>
  <div class="landing-container animate-fade-in">
    <!-- Header Hero Banner -->
    <header class="hero-section">
      <div style="display: flex; align-items: center; gap: 12px; margin-bottom: 24px;">
        <img src="../Assets/img/BIMASAKTI_logo.png" class="logo-img hero-logo" alt="BIMASAKTI Logo" />
        <span style="font-family: 'Outfit', sans-serif; font-size: 1.6rem; font-weight: 850; color: var(--text-dark); letter-spacing: 0.05em;">BIMASAKTI</span>
      </div>
      <h1 class="hero-title">BIMASAKTI Repository. <br><span class="gradient-text">Internal Corporate Hub.</span></h1>
      <p class="hero-tagline">
        PT Realta Chakradarma's secure internal document administration platform. Exclusively designed for operations, accounting, and legal teams to securely compile, audit, and manage corporate property leases, utility invoices, and tenant logs.
      </p>
      
      <div class="cta-actions">
        <button class="btn btn-primary btn-lg" @click="enterPortal" style="padding: 14px 32px; font-size: 1rem; border-radius: 8px;">
          Enter Enterprise Portal
          <svg xmlns="http://www.w3.org/2000/svg" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2.5" stroke-linecap="round" stroke-linejoin="round"><line x1="5" y1="12" x2="19" y2="12"></line><polyline points="12 5 19 12 12 19"></polyline></svg>
        </button>
      </div>

      <!-- SaaS Interactive Product Dashboard Mockup Preview -->
      <div class="mockup-window">
        <div class="mockup-header">
          <div class="mockup-dots">
            <span class="mockup-dot red"></span>
            <span class="mockup-dot yellow"></span>
            <span class="mockup-dot green"></span>
          </div>
          <div class="mockup-address">https://realta.co.id/bimasakti-hub</div>
        </div>
        <div class="mockup-body">
          <!-- Mini Mock Sidebar -->
          <div class="mockup-sidebar">
            <div class="mockup-brand">
              <span class="mockup-brand-dot"></span>
              <span class="mockup-brand-text">BIMASAKTI PMS</span>
            </div>
            <div class="mockup-menu">
              <div class="mockup-menu-item active">📊 Workspace</div>
              <div class="mockup-menu-item">📂 Tenant Leases</div>
              <div class="mockup-menu-item">🔍 Billing Audits</div>
              <div class="mockup-menu-item">🔮 API Scalar</div>
            </div>
          </div>
          <!-- Mini Mock Dashboard Content -->
          <div class="mockup-content">
            <div class="mockup-content-header">
              <span style="font-weight: 700; font-size: 0.85rem;">Dashboard Workspace</span>
              <span class="mockup-user-badge">👤 staff@realta.co.id</span>
            </div>
            <!-- Mock Info Boxes -->
            <div class="mockup-info-grid">
              <div class="mockup-info-card">
                <span style="font-size: 0.65rem; color: var(--text-muted); font-weight: 600;">ACTIVE LEASES</span>
                <span style="font-size: 1.1rem; font-weight: 800;">12</span>
              </div>
              <div class="mockup-info-card pending">
                <span style="font-size: 0.65rem; color: #b45309; font-weight: 600;">PENDING AUDIT</span>
                <span style="font-size: 1.1rem; font-weight: 800; color: #b45309;">2</span>
              </div>
              <div class="mockup-info-card approved">
                <span style="font-size: 0.65rem; color: #325d0c; font-weight: 600;">APPROVED CONTRACTS</span>
                <span style="font-size: 1.1rem; font-weight: 800; color: #325d0c;">10</span>
              </div>
            </div>
            <!-- Mock Table -->
            <div class="mockup-table">
              <div class="mockup-table-row header">
                <span>File Name</span>
                <span>Audit State</span>
                <span>Actions</span>
              </div>
              <div class="mockup-table-row">
                <span style="font-weight: 600;">Lease_Agreement_Suite_401.xlsx</span>
                <span class="mockup-badge approved">Approved</span>
                <span class="mockup-action-btn">📥 Download</span>
              </div>
              <div class="mockup-table-row">
                <span style="font-weight: 600;">Annual_Facility_Maintenance_Audit.pdf</span>
                <span class="mockup-badge pending">Pending</span>
                <span class="mockup-action-btn">⏳ Reviewing</span>
              </div>
            </div>
          </div>
        </div>
      </div>
    </header>

    <!-- Realta Corporate Ecosystem Showcase -->
    <section class="realta-showcase glass-card animate-fade-in" style="margin-bottom: 80px; padding: 40px; border-radius: 12px; border: 1px solid var(--border-color); background: var(--bg-card); text-align: left;">
      <div class="realta-grid">
        <div>
          <span class="section-pill" style="margin-bottom: 12px;">PT REALTA CHAKRADARMA</span>
          <h3 style="font-size: 2rem; font-weight: 850; color: var(--text-dark); margin-bottom: 16px; font-family: 'Outfit', sans-serif;">Empowering Properties Since 1983</h3>
          <p style="color: var(--text-muted); font-size: 0.95rem; line-height: 1.7; margin-bottom: 24px;">
            PT Realta Chakradarma is Indonesia's premier ICT systems provider, recognized for building world-class hospitality systems (Rhapsody) and the widely adopted <strong>BIMASAKTI Property Management System (PMS)</strong>. This secure repository acts as our centralized internal document clearinghouse and compliance audits center.
          </p>
          <div style="display: flex; gap: 24px; align-items: center;">
            <div style="display: flex; flex-direction: column; gap: 4px;">
              <span style="font-size: 1.6rem; font-weight: 850; color: var(--primary); font-family: 'Outfit', sans-serif;">40+ Years</span>
              <span style="font-size: 0.72rem; color: var(--text-muted); font-weight: 700; text-transform: uppercase; letter-spacing: 0.05em;">ICT Excellence</span>
            </div>
            <div style="width: 1px; height: 40px; background: var(--border-color);"></div>
            <div style="display: flex; flex-direction: column; gap: 4px;">
              <span style="font-size: 1.6rem; font-weight: 850; color: var(--status-approved); font-family: 'Outfit', sans-serif;">Microsoft</span>
              <span style="font-size: 0.72rem; color: var(--text-muted); font-weight: 700; text-transform: uppercase; letter-spacing: 0.05em;">Azure Cloud Partner</span>
            </div>
          </div>
        </div>
        <div style="display: flex; flex-direction: column; gap: 20px;">
          <div style="border-radius: 8px; overflow: hidden; border: 1px solid var(--border-color); box-shadow: 0 8px 24px rgba(112,144,192,0.06); background: #ffffff; padding: 6px; height: 160px;">
            <img src="../Assets/img/realta_showcase.png" style="width: 100%; height: 100%; object-fit: cover; border-radius: 6px;" alt="Realta Bimasakti PMS Illustration" />
          </div>
          <div style="background: rgba(59, 125, 236, 0.03); border: 1px solid var(--border-color); padding: 24px; border-radius: 8px; text-align: left;">
            <h4 style="font-size: 1.15rem; font-weight: 800; color: var(--text-dark); margin-bottom: 12px; display: flex; align-items: center; gap: 8px; font-family: 'Outfit', sans-serif;">
              🏢 Unified Property & Document Hub
            </h4>
            <p style="color: var(--text-muted); font-size: 0.88rem; line-height: 1.6; margin-bottom: 12px;">
              The <strong>BIMASAKTI Repository</strong> is the core secure document module within Realta's Property Management System. It handles vital digital assets:
            </p>
            <ul style="list-style: none; display: flex; flex-direction: column; gap: 10px; padding: 0; margin: 0;">
              <li style="font-size: 0.85rem; font-weight: 600; color: var(--text-main); display: flex; align-items: center; gap: 8px;">
                <span style="color: var(--primary); font-weight: 800;">✔</span> <strong>Lease & Tenant Contracts:</strong> Automated OpenXML compilation of tenancy agreements.
              </li>
              <li style="font-size: 0.85rem; font-weight: 600; color: var(--text-main); display: flex; align-items: center; gap: 8px;">
                <span style="color: var(--primary); font-weight: 800;">✔</span> <strong>Billing & Invoices:</strong> Dynamic sheet generation for utility and service charge penagihan (billing).
              </li>
              <li style="font-size: 0.85rem; font-weight: 600; color: var(--text-main); display: flex; align-items: center; gap: 8px;">
                <span style="color: var(--primary); font-weight: 800;">✔</span> <strong>Compliance & Audits:</strong> Seamless review loops mapping tenant submissions to building supervisors.
              </li>
            </ul>
          </div>
        </div>
      </div>
    </section>

    <!-- Core Features Grid -->
    <section class="features-section">
      <div class="section-header">
        <span class="section-pill">SYSTEM CAPABILITIES</span>
        <h3 style="font-family: 'Outfit', sans-serif;">Built for secure data pipelines.</h3>
        <p>Engineered for secure corporate asset compiling, database tracking, and compliant audit states.</p>
      </div>
      
      <div class="features-grid">
        <div class="feature-card glass-card">
          <div class="feature-icon">🔒</div>
          <h4>SAKTI Security Mappings</h4>
          <p>Claims-based JWT token protection with 16-field enterprise user schemas mapping corporate companies, job roles, and department hierarchies automatically.</p>
        </div>
        
        <div class="feature-card glass-card">
          <div class="feature-icon">🛠️</div>
          <h4>Zero-Dependency CRUD Engine</h4>
          <p>Direct OpenXML compilation and stream controllers to generate, parse, update, and delete Word, Excel, PowerPoint, and PDF structures instantly.</p>
        </div>
        
        <div class="feature-card glass-card">
          <div class="feature-icon">⚡</div>
          <h4>Audit Compliance Restarts</h4>
          <p>Automatic document audit states reset to Pending upon document file updates, preserving strict compliancy records and compliance tracks.</p>
        </div>
      </div>
    </section>

    <!-- Specialized Plan-style Role Workspaces -->
    <section class="roles-section">
      <div class="section-header">
        <span class="section-pill">ACCESS TIERS</span>
        <h3 style="font-family: 'Outfit', sans-serif;">Three specialized workflow desks.</h3>
        <p>Three visual dashboard layout modules custom-tailored to provide personalized workspace tools.</p>
      </div>

      <div class="roles-grid">
        <!-- Staff desk card -->
        <div class="role-card staff-theme">
          <div class="role-header-block">
            <span class="role-badge">STAFF DESK</span>
            <h4 class="role-title">Operations Officer</h4>
          </div>
          <p class="role-desc">Full file operations authority. Submit new tenant agreements, update pending contract logs, and trigger direct word-density audits via the CRUD engine.</p>
          <hr class="role-divider">
          <ul class="role-features">
            <li>✔️ Upload and submit contracts</li>
            <li>✔️ Re-compile document text</li>
            <li>✔️ Auto-extract page metrics</li>
            <li>✔️ Sync personal logs</li>
          </ul>
        </div>

        <!-- Superior desk card -->
        <div class="role-card superior-theme">
          <div class="role-header-block">
            <span class="role-badge">SUPERIOR DESK</span>
            <h4 class="role-title">Executive Auditor</h4>
          </div>
          <p class="role-desc">Full compliance auditor authorization. Access the global document registry logs, verify metadata, and issue lease approval verdicts with comments.</p>
          <hr class="role-divider">
          <ul class="role-features">
            <li>✔️ Audit all system files</li>
            <li>✔️ Issue Approved release verdicts</li>
            <li>✔️ Log rejection audits with comments</li>
            <li>✔️ Synchronize review states</li>
          </ul>
        </div>

        <!-- Customer desk card -->
        <div class="role-card customer-theme">
          <div class="role-header-block">
            <span class="role-badge">CLIENT PORTAL</span>
            <h4 class="role-title">Verified Tenant</h4>
          </div>
          <p class="role-desc">Secure release workspace. Safely access, view, search, and download approved lease agreements or monthly billing reports with absolute tracking.</p>
          <hr class="role-divider">
          <ul class="role-features">
            <li>✔️ Direct approved directory access</li>
            <li>✔️ High-performance secure downloads</li>
            <li>✔️ Detailed metadata verification</li>
            <li>✔️ Claims-based encryption protection</li>
          </ul>
        </div>
      </div>
    </section>

    <!-- Footer -->
    <footer class="landing-footer">
      <p>© 2026 PT Realta Chakradarma - BIMASAKTI PMS Workspace. All rights reserved under SAKTI Corporate Data Engines.</p>
    </footer>
  </div>
</template>

<script setup>
import { useRouter } from 'vue-router'

const router = useRouter()

const enterPortal = () => {
  const token = localStorage.getItem('bimasakti_token')
  if (token) {
    router.push('/dashboard')
  } else {
    router.push('/login')
  }
}
</script>

<style scoped>
.landing-container {
  max-width: 1200px;
  margin: 0 auto;
  padding: 40px 24px;
}

/* SaaS Hero section layout */
.hero-section {
  display: flex;
  flex-direction: column;
  align-items: center;
  text-align: center;
  padding: 60px 0 100px;
  position: relative;
}

.hero-section::before {
  content: '';
  position: absolute;
  top: -40px;
  left: 50%;
  transform: translateX(-50%);
  width: 100vw;
  height: 120%;
  background: url('../Assets/img/bimasakti_hero_bg.png') no-repeat center top;
  background-size: cover;
  opacity: 0.16;
  z-index: -1;
  pointer-events: none;
  filter: blur(1px);
}

.hero-logo {
  width: 56px;
  height: 56px;
  object-fit: contain;
}

.hero-title {
  font-size: 3.8rem;
  line-height: 1.1;
  font-weight: 850;
  margin-bottom: 24px;
  letter-spacing: -0.02em;
  color: var(--text-dark);
}

.gradient-text {
  color: var(--primary);
}

.hero-tagline {
  font-size: 1.25rem;
  color: var(--text-muted);
  max-width: 720px;
  line-height: 1.6;
  margin-bottom: 40px;
}

.btn-lg {
  padding: 16px 36px;
  font-size: 1.1rem;
  border-radius: 8px;
}

/* SaaS Dashboard Mockup Frame styling */
.mockup-window {
  margin-top: 60px;
  width: 100%;
  max-width: 900px;
  background: #ffffff;
  border: 1px solid var(--border-color);
  border-radius: 12px;
  box-shadow: 0 20px 50px rgba(112, 144, 192, 0.16);
  overflow: hidden;
  display: flex;
  flex-direction: column;
  animation: floatMockup 6s ease-in-out infinite;
}

@keyframes floatMockup {
  0% { transform: translateY(0px); }
  50% { transform: translateY(-8px); }
  100% { transform: translateY(0px); }
}

.mockup-header {
  height: 40px;
  background: #eef3fc;
  border-bottom: 1px solid var(--border-color);
  display: flex;
  align-items: center;
  padding: 0 16px;
  gap: 20px;
}

.mockup-dots {
  display: flex;
  gap: 6px;
}

.mockup-dot {
  width: 11px;
  height: 11px;
  border-radius: 50%;
}

.mockup-dot.red { background: #ff5f56; }
.mockup-dot.yellow { background: #ffbd2e; }
.mockup-dot.green { background: #27c93f; }

.mockup-address {
  flex: 1;
  background: #ffffff;
  border: 1px solid var(--border-color);
  border-radius: 6px;
  padding: 4px 12px;
  font-size: 0.72rem;
  color: var(--text-muted);
  text-align: left;
  max-width: 500px;
  font-family: monospace;
}

.mockup-body {
  display: flex;
  height: 420px;
  background: #f4f6f9;
}

.mockup-sidebar {
  width: 180px;
  background: #ffffff;
  border-right: 1px solid var(--border-color);
  display: flex;
  flex-direction: column;
  padding: 16px 8px;
  text-align: left;
}

.mockup-brand {
  display: flex;
  align-items: center;
  gap: 8px;
  font-weight: 800;
  font-size: 0.72rem;
  margin-bottom: 24px;
  color: var(--text-dark);
  padding: 0 8px;
}

.mockup-brand-dot {
  width: 10px;
  height: 10px;
  border-radius: 50%;
  background: var(--primary);
}

.mockup-menu {
  display: flex;
  flex-direction: column;
  gap: 6px;
}

.mockup-menu-item {
  padding: 8px 12px;
  font-size: 0.75rem;
  border-radius: 6px;
  color: var(--text-main);
  font-weight: 600;
}

.mockup-menu-item.active {
  background: var(--primary-glow);
  color: var(--primary);
}

.mockup-content {
  flex: 1;
  padding: 20px;
  display: flex;
  flex-direction: column;
  gap: 16px;
  overflow: hidden;
}

.mockup-content-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  border-bottom: 1px solid var(--border-color);
  padding-bottom: 10px;
}

.mockup-user-badge {
  font-size: 0.7rem;
  padding: 2px 8px;
  background: #e1ecff;
  border-radius: 4px;
  color: var(--primary-hover);
  font-weight: 600;
}

.mockup-info-grid {
  display: flex;
  gap: 12px;
}

.mockup-info-card {
  flex: 1;
  background: #ffffff;
  border: 1px solid var(--border-color);
  border-radius: 6px;
  padding: 12px;
  display: flex;
  flex-direction: column;
  align-items: flex-start;
  gap: 4px;
}

.mockup-info-card.pending {
  border-left: 3px solid var(--status-pending);
}

.mockup-info-card.approved {
  border-left: 3px solid var(--status-approved);
}

.mockup-table {
  background: #ffffff;
  border: 1px solid var(--border-color);
  border-radius: 6px;
  display: flex;
  flex-direction: column;
  overflow: hidden;
}

.mockup-table-row {
  display: grid;
  grid-template-columns: 2fr 1fr 1fr;
  padding: 10px 16px;
  font-size: 0.72rem;
  border-bottom: 1px solid var(--border-color);
  align-items: center;
  text-align: left;
}

.mockup-table-row.header {
  background: #fcfdfe;
  font-weight: 700;
  color: var(--text-muted);
}

.mockup-table-row:last-child {
  border-bottom: none;
}

.mockup-badge {
  display: inline-block;
  padding: 2px 6px;
  border-radius: 20px;
  font-size: 0.65rem;
  font-weight: 700;
  text-transform: uppercase;
  text-align: center;
  width: fit-content;
}

.mockup-badge.approved {
  background: var(--status-approved-glow);
  color: var(--status-approved);
}

.mockup-badge.pending {
  background: var(--status-pending-glow);
  color: var(--status-pending);
}

.mockup-action-btn {
  background: #f1f6ff;
  border: 1px solid var(--border-color);
  border-radius: 4px;
  padding: 4px 8px;
  font-size: 0.65rem;
  color: var(--primary);
  font-weight: 600;
  text-align: center;
}

/* Feature grid section */
.features-section, .roles-section {
  padding: 80px 0;
  border-top: 1px solid var(--border-color);
}

.section-header {
  text-align: center;
  margin-bottom: 56px;
  display: flex;
  flex-direction: column;
  align-items: center;
}

.section-pill {
  font-size: 0.72rem;
  font-weight: 800;
  background: var(--primary-glow);
  color: var(--primary);
  padding: 6px 12px;
  border-radius: 20px;
  letter-spacing: 0.08em;
  margin-bottom: 16px;
  width: fit-content;
}

.section-header h3 {
  font-size: 2.2rem;
  margin-bottom: 12px;
  font-weight: 800;
}

.section-header p {
  color: var(--text-muted);
  font-size: 1.1rem;
  max-width: 600px;
}

.features-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(320px, 1fr));
  gap: 32px;
}

.feature-card {
  padding: 40px;
  border-radius: 8px;
  text-align: left;
}

.feature-icon {
  font-size: 2.5rem;
  margin-bottom: 24px;
}

.feature-card h4 {
  font-size: 1.3rem;
  margin-bottom: 12px;
  font-weight: 750;
}

.feature-card p {
  color: var(--text-muted);
  font-size: 0.95rem;
  line-height: 1.6;
}

/* Role layout grid styled like Tiers */
.roles-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(320px, 1fr));
  gap: 32px;
}

.role-card {
  background: var(--bg-card);
  border: 1px solid var(--border-color);
  border-radius: 8px;
  padding: 40px;
  display: flex;
  flex-direction: column;
  align-items: flex-start;
  transition: all var(--transition-normal);
  position: relative;
  overflow: hidden;
  text-align: left;
}

.role-header-block {
  margin-bottom: 20px;
}

.role-badge {
  font-size: 0.72rem;
  font-weight: 800;
  letter-spacing: 0.05em;
  padding: 4px 10px;
  border-radius: 4px;
  margin-bottom: 12px;
  display: inline-block;
}

.staff-theme .role-badge {
  background: var(--primary-glow);
  color: var(--primary);
  border: 1px solid rgba(76, 138, 248, 0.3);
}

.superior-theme .role-badge {
  background: var(--status-pending-glow);
  color: var(--status-pending);
  border: 1px solid rgba(217, 119, 6, 0.3);
}

.customer-theme .role-badge {
  background: var(--status-approved-glow);
  color: var(--status-approved);
  border: 1px solid rgba(88, 162, 35, 0.3);
}

.role-title {
  font-size: 1.5rem;
  font-weight: 800;
  margin-top: 8px;
}

.role-desc {
  color: var(--text-muted);
  font-size: 0.92rem;
  line-height: 1.6;
  min-height: 80px;
  margin-bottom: 24px;
}

.role-divider {
  width: 100%;
  border: 0;
  height: 1px;
  background: var(--border-color);
  margin-bottom: 24px;
}

.role-features {
  list-style: none;
  display: flex;
  flex-direction: column;
  gap: 12px;
  width: 100%;
}

.role-features li {
  font-size: 0.9rem;
  font-weight: 600;
  color: var(--text-main);
  display: flex;
  align-items: center;
  gap: 10px;
}

.role-card::after {
  content: '';
  position: absolute;
  top: 0;
  left: 0;
  width: 100%;
  height: 4px;
}

.staff-theme::after { background: var(--royale-blue-glossy); }
.superior-theme::after { background: var(--status-pending); }
.customer-theme::after { background: var(--status-approved); }

.role-card:hover {
  transform: translateY(-8px);
  background: var(--bg-card-hover);
  border-color: var(--border-hover);
  box-shadow: 0 20px 40px rgba(112, 144, 192, 0.12);
}

.landing-footer {
  text-align: center;
  padding: 40px 0 20px;
  border-top: 1px solid var(--border-color);
  margin-top: 80px;
}

.landing-footer p {
  font-size: 0.85rem;
  color: var(--text-muted);
}

.realta-grid {
  display: grid;
  grid-template-columns: 1.2fr 0.8fr;
  gap: 40px;
  align-items: center;
}

@media (max-width: 992px) {
  .realta-grid {
    grid-template-columns: 1fr;
    gap: 30px;
  }
}
</style>
