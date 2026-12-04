import { Activity } from 'lucide-react';
import { BrowserRouter, Link, Route, Routes } from 'react-router-dom';

function HomePlaceholder() {
  return (
    <div className="card" style={{ padding: '24px' }}>
      <h1 style={{ marginTop: 0 }}>Nhập tệp xét nghiệm &amp; Danh sách khách</h1>
      <p style={{ color: 'var(--text-secondary)', marginBottom: 0 }}>
        Khung giao diện Med-Tech nền trắng đã sẵn sàng cho Bước 5b.
      </p>
    </div>
  );
}

function ReportPlaceholder() {
  return (
    <div className="card" style={{ padding: '24px' }}>
      <h1 style={{ marginTop: 0 }}>Báo cáo sức khỏe một trang A4</h1>
      <p style={{ color: 'var(--text-secondary)', marginBottom: 0 }}>
        Sẵn sàng triển khai ở Bước 5c.
      </p>
    </div>
  );
}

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
            <Route path="/" element={<HomePlaceholder />} />
            <Route path="/clients/:clientCode" element={<ReportPlaceholder />} />
          </Routes>
        </main>
      </div>
    </BrowserRouter>
  );
}
