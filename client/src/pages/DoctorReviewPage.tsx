import { useEffect, useState } from 'react';
import { ArrowLeft, CheckCircle2, FileText, ShieldCheck, Stethoscope } from 'lucide-react';
import { Link, useParams, useSearchParams } from 'react-router-dom';
import { approveClientReport, getDoctorReview } from '../api/labApi';
import { ConfirmModal } from '../components/ConfirmModal';
import { ReportSkeleton } from '../components/Skeletons';
import { StatusBadge } from '../components/StatusBadge';
import type { DoctorReview } from '../types/lab';

function formatNumber(value: number, decimals?: number): string {
  const rounded = decimals !== undefined ? value.toFixed(decimals) : String(value);
  return rounded.replace('.', ',');
}

function formatSex(sex: string | null): string {
  if (!sex) return '—';
  const normalized = sex.trim().toUpperCase();
  if (normalized === 'M') return 'Nam';
  if (normalized === 'F') return 'Nữ';
  return sex;
}

export function DoctorReviewPage() {
  const { clientCode } = useParams<{ clientCode: string }>();
  const [searchParams] = useSearchParams();
  const sampleDate = searchParams.get('sampleDate');

  const [review, setReview] = useState<DoctorReview | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [isConfirmOpen, setIsConfirmOpen] = useState(false);
  const [isApproving, setIsApproving] = useState(false);
  const [errorMessage, setErrorMessage] = useState<string | null>(null);

  useEffect(() => {
    if (!clientCode) {
      setErrorMessage('Không tìm thấy mã khách hàng.');
      setIsLoading(false);
      return;
    }

    let cancelled = false;
    setIsLoading(true);
    setErrorMessage(null);

    getDoctorReview(clientCode, sampleDate)
      .then((data) => {
        if (!cancelled) {
          setReview(data);
        }
      })
      .catch((err) => {
        if (!cancelled) {
          setErrorMessage(err instanceof Error ? err.message : 'Không tải được hồ sơ kiểm duyệt.');
        }
      })
      .finally(() => {
        if (!cancelled) {
          setIsLoading(false);
        }
      });

    return () => {
      cancelled = true;
    };
  }, [clientCode, sampleDate]);

  async function handleConfirmApprove() {
    if (!review) return;
    setIsApproving(true);
    setErrorMessage(null);
    try {
      const res = await approveClientReport(review.clientCode, review.sampleDate);
      setReview({
        ...review,
        isDoctorApproved: res.isDoctorApproved,
        doctorApprovedAtUtc: res.doctorApprovedAtUtc,
      });
      setIsConfirmOpen(false);
    } catch (err) {
      setErrorMessage(err instanceof Error ? err.message : 'Không thể duyệt hồ sơ.');
    } finally {
      setIsApproving(false);
    }
  }

  if (isLoading) {
    return <ReportSkeleton />;
  }

  if (errorMessage && !review) {
    return (
      <div className="page-stack">
        <div>
          <Link to="/" className="btn btn-outline">
            <ArrowLeft size={16} />
            <span>Quay lại danh sách</span>
          </Link>
        </div>
        <div className="alert-banner alert-banner--error" role="alert">
          {errorMessage}
        </div>
      </div>
    );
  }

  if (!review) return null;

  const reportQuery = review.sampleDate ? `?sampleDate=${encodeURIComponent(review.sampleDate)}` : '';
  const reportUrl = `/clients/${encodeURIComponent(review.clientCode)}${reportQuery}`;

  return (
    <div className="page-stack">
      <div className="doctor-toolbar">
        <Link to="/" className="btn btn-outline">
          <ArrowLeft size={16} />
          <span>Quay lại danh sách</span>
        </Link>

        <div className="doctor-actions">
          {review.status === 'Ready' && !review.isDoctorApproved && (
            <button
              type="button"
              className="btn btn-primary"
              onClick={() => setIsConfirmOpen(true)}
              disabled={isApproving}
            >
              <ShieldCheck size={17} />
              <span>Duyệt báo cáo</span>
            </button>
          )}

          {review.status === 'Ready' && review.isDoctorApproved && (
            <Link to={reportUrl} className="btn btn-primary">
              <FileText size={17} />
              <span>Mở báo cáo để in (A4)</span>
            </Link>
          )}
        </div>
      </div>

      {errorMessage && (
        <div className="alert-banner alert-banner--error" role="alert">
          {errorMessage}
        </div>
      )}

      <section className="card doctor-card">
        <div className="doctor-header">
          <div>
            <div className="doctor-eyebrow">MÀN HÌNH DÀNH CHO BÁC SĨ · KIỂM DUYỆT SỐ LIỆU GỐC</div>
            <h1 className="page-title">
              Hồ sơ {review.clientCode} — {review.fullName || '(Chưa có họ tên)'}
            </h1>
            <p className="page-subtitle">
              Ngày sinh: <strong>{review.dob ?? '—'}</strong> · Giới tính:{' '}
              <strong>{formatSex(review.sex)}</strong> · Ngày lấy mẫu:{' '}
              <strong>{review.sampleDate ?? '—'}</strong>
            </p>
          </div>

          <div className="doctor-badges">
            <StatusBadge status={review.status} label={review.statusLabel} />
            {review.status === 'Ready' && (
              <span className={`approval-pill ${review.isDoctorApproved ? 'approval-pill--done' : 'approval-pill--pending'}`}>
                <CheckCircle2 size={14} />
                <span>{review.isDoctorApproved ? 'Bác sĩ đã duyệt' : 'Chờ bác sĩ duyệt'}</span>
              </span>
            )}
          </div>
        </div>

        <div className="doctor-formula-box">
          <div>
            <strong>Thang đo ước tính:</strong> PhenoAge (Levine và cộng sự, 2018)
          </div>
          {review.status === 'Ready' && review.chronologicalAge !== null && review.biologicalAge !== null ? (
            <div className="doctor-ages">
              <span>
                Tuổi theo năm sinh: <strong>{formatNumber(review.chronologicalAge, 2)}</strong>
              </span>
              <span>
                Tuổi sinh học (PhenoAge): <strong>{formatNumber(review.biologicalAge, 1)}</strong>
              </span>
            </div>
          ) : (
            <div style={{ color: 'var(--review-text)', marginTop: '4px' }}>
              Không tính tuổi sinh học vì hồ sơ chưa ở trạng thái Sẵn sàng.
            </div>
          )}
        </div>

        {review.issues.length > 0 && (
          <div className="doctor-issues-box">
            <strong>Vấn đề phát hiện từ CSV gốc:</strong>
            <ul className="reason-list" style={{ marginTop: '6px' }}>
              {review.issues.map((msg, idx) => (
                <li key={idx}>{msg}</li>
              ))}
            </ul>
          </div>
        )}

        <div>
          <h2 className="section-title" style={{ marginBottom: '10px' }}>
            Đối chiếu số liệu gốc (CSV) và đơn vị chuẩn
          </h2>
          <div className="table-wrap">
            <table className="client-table">
              <thead>
                <tr>
                  <th>Chỉ số</th>
                  <th>Giá trị gốc (CSV)</th>
                  <th>Đơn vị gốc</th>
                  <th>Giá trị chuẩn hóa</th>
                  <th>Đơn vị chuẩn</th>
                  <th>Cờ đánh dấu</th>
                </tr>
              </thead>
              <tbody>
                {review.measurements.map((m) => (
                  <tr key={m.code} className={m.isFlagged ? 'a4-row-flagged' : ''}>
                    <td className="cell-code">{m.name}</td>
                    <td>{m.rawValue ?? <span className="action-disabled">(trống)</span>}</td>
                    <td>{m.rawUnit ?? <span className="action-disabled">(trống)</span>}</td>
                    <td>
                      {m.standardValue !== null ? (
                        <strong>{formatNumber(m.standardValue)}</strong>
                      ) : (
                        <span className="action-disabled">—</span>
                      )}
                    </td>
                    <td>{m.standardUnit}</td>
                    <td>
                      {m.isFlagged ? (
                        <span className="a4-flag-tag">Cần lưu ý</span>
                      ) : (
                        <span className="action-disabled">—</span>
                      )}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>

        <div className="a4-doctor-section" style={{ marginTop: '6px' }}>
          <h2 className="a4-section-heading a4-doctor-heading">
            <Stethoscope size={16} />
            <span>Các cờ “Điều nên trao đổi với bác sĩ”</span>
          </h2>
          {review.doctorFlags.length === 0 ? (
            <p className="a4-doctor-empty">Không có cờ cảnh báo nào được kích hoạt.</p>
          ) : (
            <ul className="a4-doctor-list">
              {review.doctorFlags.map((flag) => (
                <li key={flag.markerCode}>{flag.message}</li>
              ))}
            </ul>
          )}
        </div>
      </section>

      <ConfirmModal
        isOpen={isConfirmOpen}
        title="Xác nhận duyệt báo cáo"
        message={`Bác sĩ xác nhận đã kiểm tra số liệu gốc, đơn vị quy đổi và các cờ cho hồ sơ ${review.clientCode} (${review.fullName || 'khách hàng'})? Sau khi duyệt, báo cáo sẽ được mở khóa để in.`}
        confirmLabel={isApproving ? 'Đang duyệt...' : 'Xác nhận duyệt'}
        cancelLabel="Hủy"
        isLoading={isApproving}
        onConfirm={() => void handleConfirmApprove()}
        onCancel={() => setIsConfirmOpen(false)}
      />
    </div>
  );
}
