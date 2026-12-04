import { useEffect, useRef, useState, type ChangeEvent, type FormEvent } from 'react';
import { FileSpreadsheet, FileText, RefreshCw, ShieldCheck, Upload } from 'lucide-react';
import { Link } from 'react-router-dom';
import { getLatestClients, importCsvBatch } from '../api/labApi';
import { ClientListSkeleton } from '../components/Skeletons';
import { StatusBadge } from '../components/StatusBadge';
import type { ClientListItem, ImportBatchResult, RecordStatus } from '../types/lab';

type FilterValue = 'ALL' | RecordStatus;

export function HomePage() {
  const fileInputRef = useRef<HTMLInputElement | null>(null);
  const [selectedFile, setSelectedFile] = useState<File | null>(null);
  const [clients, setClients] = useState<ClientListItem[]>([]);
  const [batchInfo, setBatchInfo] = useState<Omit<ImportBatchResult, 'clients'> | null>(null);
  const [filter, setFilter] = useState<FilterValue>('ALL');
  const [isLoadingList, setIsLoadingList] = useState(true);
  const [isImporting, setIsImporting] = useState(false);
  const [importError, setImportError] = useState<string | null>(null);
  const [listError, setListError] = useState<string | null>(null);

  useEffect(() => {
    void loadClients();
  }, []);

  async function loadClients() {
    setIsLoadingList(true);
    setListError(null);
    try {
      const list = await getLatestClients();
      setClients(list);
    } catch (err) {
      setListError(err instanceof Error ? err.message : 'Không tải được danh sách khách hàng.');
    } finally {
      setIsLoadingList(false);
    }
  }

  function handleFileChange(event: ChangeEvent<HTMLInputElement>) {
    const file = event.target.files?.[0] ?? null;
    setSelectedFile(file);
    setImportError(null);
  }

  async function handleSubmit(event: FormEvent) {
    event.preventDefault();
    if (!selectedFile) {
      setImportError('Vui lòng chọn tệp CSV trước khi nhập.');
      return;
    }

    setIsImporting(true);
    setImportError(null);
    setListError(null);
    try {
      const result = await importCsvBatch(selectedFile);
      setClients(result.clients);
      setBatchInfo({
        batchId: result.batchId,
        fileName: result.fileName,
        importedAtUtc: result.importedAtUtc,
        totalRows: result.totalRows,
        readyCount: result.readyCount,
        missingDataCount: result.missingDataCount,
        needsReviewCount: result.needsReviewCount,
      });
      setFilter('ALL');
      setSelectedFile(null);
      if (fileInputRef.current) {
        fileInputRef.current.value = '';
      }
    } catch (err) {
      setImportError(err instanceof Error ? err.message : 'Nhập tệp CSV thất bại.');
    } finally {
      setIsImporting(false);
    }
  }

  const readyCount = clients.filter((c) => c.status === 'Ready').length;
  const missingCount = clients.filter((c) => c.status === 'MissingData').length;
  const reviewCount = clients.filter((c) => c.status === 'NeedsReview').length;

  const filteredClients =
    filter === 'ALL' ? clients : clients.filter((c) => c.status === filter);

  return (
    <div className="page-stack">
      <section className="card upload-card">
        <div className="section-head">
          <div>
            <h1 className="page-title">Nhập kết quả xét nghiệm máu</h1>
            <p className="page-subtitle">
              Chọn tệp CSV từ phòng xét nghiệm để phân loại hồ sơ và tạo báo cáo một trang cho khách hàng 50+.
            </p>
          </div>
        </div>

        <form onSubmit={handleSubmit} className="upload-form">
          <label className="file-picker">
            <FileSpreadsheet size={20} className="file-picker-icon" />
            <span className="file-picker-text">
              {selectedFile ? selectedFile.name : 'Chọn tệp .csv từ máy tính...'}
            </span>
            <input
              ref={fileInputRef}
              type="file"
              accept=".csv,text/csv"
              onChange={handleFileChange}
              className="file-input-hidden"
            />
          </label>

          <button type="submit" className="btn btn-primary" disabled={isImporting || !selectedFile}>
            <Upload size={17} />
            <span>{isImporting ? 'Đang nhập...' : 'Nhập tệp'}</span>
          </button>
        </form>

        {importError && (
          <div className="alert-banner alert-banner--error" role="alert">
            {importError}
          </div>
        )}

        {batchInfo && (
          <div className="alert-banner alert-banner--success">
            Đã nhập tệp <strong>{batchInfo.fileName}</strong> ({batchInfo.totalRows} dòng dữ liệu).
          </div>
        )}
      </section>

      <section className="card list-card">
        <div className="list-toolbar">
          <div>
            <h2 className="section-title">Danh sách hồ sơ khách hàng</h2>
            <p className="section-note">
              Chỉ các hồ sơ ở trạng thái <strong>Sẵn sàng</strong> mới được mở và in báo cáo.
            </p>
          </div>

          <button
            type="button"
            className="btn btn-outline"
            onClick={() => void loadClients()}
            disabled={isLoadingList}
          >
            <RefreshCw size={15} />
            <span>Làm mới</span>
          </button>
        </div>

        {listError && (
          <div className="alert-banner alert-banner--error" role="alert">
            {listError}
          </div>
        )}

        <div className="filter-bar">
          <button
            type="button"
            className={`filter-pill ${filter === 'ALL' ? 'filter-pill--active' : ''}`}
            onClick={() => setFilter('ALL')}
          >
            Tất cả ({clients.length})
          </button>
          <button
            type="button"
            className={`filter-pill ${filter === 'Ready' ? 'filter-pill--active' : ''}`}
            onClick={() => setFilter('Ready')}
          >
            Sẵn sàng ({readyCount})
          </button>
          <button
            type="button"
            className={`filter-pill ${filter === 'MissingData' ? 'filter-pill--active' : ''}`}
            onClick={() => setFilter('MissingData')}
          >
            Thiếu dữ liệu ({missingCount})
          </button>
          <button
            type="button"
            className={`filter-pill ${filter === 'NeedsReview' ? 'filter-pill--active' : ''}`}
            onClick={() => setFilter('NeedsReview')}
          >
            Cần kiểm tra lại ({reviewCount})
          </button>
        </div>

        {isLoadingList || isImporting ? (
          <ClientListSkeleton />
        ) : filteredClients.length === 0 ? (
          <div className="empty-state">
            {clients.length === 0
              ? 'Chưa có dữ liệu. Hãy chọn tệp CSV và bấm "Nhập tệp".'
              : 'Không có hồ sơ nào trong bộ lọc này.'}
          </div>
        ) : (
          <div className="table-wrap">
            <table className="client-table">
              <thead>
                <tr>
                  <th>Mã khách</th>
                  <th>Ngày lấy mẫu</th>
                  <th>Trạng thái</th>
                  <th>Lý do / Ghi chú</th>
                  <th className="col-action">Kiểm duyệt &amp; Báo cáo</th>
                </tr>
              </thead>
              <tbody>
                {filteredClients.map((item) => {
                  const reportQuery = item.sampleDate
                    ? `?sampleDate=${encodeURIComponent(item.sampleDate)}`
                    : '';
                  const doctorUrl = `/doctor/${encodeURIComponent(item.clientCode)}${reportQuery}`;
                  const reportUrl = `/clients/${encodeURIComponent(item.clientCode)}${reportQuery}`;

                  return (
                    <tr key={`${item.clientCode}-${item.sampleDate ?? 'none'}-${item.rowNumbers.join('-')}`}>
                      <td className="cell-code">{item.clientCode}</td>
                      <td className="cell-date">{item.sampleDate ?? '—'}</td>
                      <td>
                        <StatusBadge status={item.status} label={item.statusLabel} />
                        {item.status === 'Ready' && (
                          <div style={{ marginTop: '6px' }}>
                            <span
                              className={`approval-pill ${
                                item.isDoctorApproved ? 'approval-pill--done' : 'approval-pill--pending'
                              }`}
                            >
                              {item.isDoctorApproved ? 'Đã duyệt in' : 'Chờ bác sĩ duyệt'}
                            </span>
                          </div>
                        )}
                      </td>
                      <td className="cell-reasons">
                        {item.reasons.length === 0 ? (
                          <span className="reason-ok">Đủ chỉ số hợp lệ.</span>
                        ) : (
                          <ul className="reason-list">
                            {item.reasons.map((reason, idx) => (
                              <li key={idx}>{reason}</li>
                            ))}
                          </ul>
                        )}
                      </td>
                      <td className="col-action">
                        <div className="action-group">
                          <Link to={doctorUrl} className="btn btn-outline btn-sm">
                            <ShieldCheck size={15} />
                            <span>Bác sĩ xem</span>
                          </Link>

                          {item.status === 'Ready' && item.isDoctorApproved ? (
                            <Link to={reportUrl} className="btn btn-primary btn-sm">
                              <FileText size={15} />
                              <span>In báo cáo</span>
                            </Link>
                          ) : (
                            <span className="action-disabled">
                              {item.status === 'Ready' ? 'Chưa duyệt' : 'Chưa đủ điều kiện'}
                            </span>
                          )}
                        </div>
                      </td>
                    </tr>
                  );
                })}
              </tbody>
            </table>
          </div>
        )}
      </section>
    </div>
  );
}
