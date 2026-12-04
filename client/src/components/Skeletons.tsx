export function ClientListSkeleton() {
  return (
    <div className="table-wrap" aria-busy="true" aria-label="Đang tải danh sách hồ sơ">
      <table className="client-table">
        <thead>
          <tr>
            <th>Mã khách</th>
            <th>Ngày lấy mẫu</th>
            <th>Trạng thái</th>
            <th>Lý do / Ghi chú</th>
            <th className="col-action">Báo cáo</th>
          </tr>
        </thead>
        <tbody>
          {Array.from({ length: 5 }).map((_, idx) => (
            <tr key={idx}>
              <td>
                <div className="skeleton-box" style={{ width: '76px', height: '18px' }} />
              </td>
              <td>
                <div className="skeleton-box" style={{ width: '92px', height: '18px' }} />
              </td>
              <td>
                <div className="skeleton-box skeleton-pill" style={{ width: '112px', height: '24px' }} />
              </td>
              <td>
                <div className="skeleton-box" style={{ width: '85%', height: '18px' }} />
              </td>
              <td className="col-action">
                <div className="skeleton-box" style={{ width: '108px', height: '32px', marginLeft: 'auto' }} />
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
}

export function ReportSkeleton() {
  return (
    <div className="report-wrapper" aria-busy="true" aria-label="Đang tải báo cáo sức khỏe">
      <div className="a4-sheet">
        <div className="a4-header">
          <div style={{ flex: 1 }}>
            <div className="skeleton-box" style={{ width: '240px', height: '14px', marginBottom: '8px' }} />
            <div className="skeleton-box" style={{ width: '280px', height: '24px' }} />
          </div>
          <div>
            <div className="skeleton-box" style={{ width: '210px', height: '16px', marginBottom: '6px', marginLeft: 'auto' }} />
            <div className="skeleton-box" style={{ width: '250px', height: '16px', marginLeft: 'auto' }} />
          </div>
        </div>

        <div className="skeleton-box" style={{ width: '92%', height: '18px', marginTop: '4px' }} />

        <div className="a4-age-section">
          <div className="a4-age-cards">
            <div className="a4-age-box">
              <div className="skeleton-box" style={{ width: '100%', height: '42px' }} />
            </div>
            <div className="a4-age-box">
              <div className="skeleton-box" style={{ width: '100%', height: '42px' }} />
            </div>
            <div className="a4-age-box">
              <div className="skeleton-box" style={{ width: '100%', height: '42px' }} />
            </div>
          </div>
          <div className="skeleton-box" style={{ width: '100%', height: '16px' }} />
          <div className="skeleton-box" style={{ width: '100%', height: '16px' }} />
        </div>

        <div style={{ display: 'flex', flexDirection: 'column', gap: '8px', marginTop: '4px' }}>
          {Array.from({ length: 9 }).map((_, idx) => (
            <div key={idx} className="skeleton-box" style={{ width: '100%', height: '24px' }} />
          ))}
        </div>

        <div className="a4-doctor-section" style={{ marginTop: '4px' }}>
          <div className="skeleton-box" style={{ width: '220px', height: '18px', marginBottom: '8px' }} />
          <div className="skeleton-box" style={{ width: '90%', height: '16px' }} />
        </div>
      </div>
    </div>
  );
}
