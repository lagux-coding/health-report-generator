import { Activity } from 'lucide-react';
import { BrowserRouter, Link, Route, Routes } from 'react-router-dom';
import { DoctorReviewPage } from './pages/DoctorReviewPage';
import { HomePage } from './pages/HomePage';
import { ReportPage } from './pages/ReportPage';

export default function App() {
  return (
    <BrowserRouter>
      <div className="app-shell">
        <header className="top-nav no-print">
          <div className="top-nav-inner">
            <Link to="/" className="brand">
              <span className="brand-badge">
                <Activity size={19} />
              </span>
              <span>CTMEDTECH · Phòng khám dự phòng 50+</span>
            </Link>
            <span style={{ fontSize: '14px', color: 'var(--text-muted)' }}>
              Công cụ bác sĩ
            </span>
          </div>
        </header>

        <main className="main-container">
          <Routes>
            <Route path="/" element={<HomePage />} />
            <Route path="/doctor/:clientCode" element={<DoctorReviewPage />} />
            <Route path="/clients/:clientCode" element={<ReportPage />} />
          </Routes>
        </main>
      </div>
    </BrowserRouter>
  );
}
