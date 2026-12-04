import { useEffect, useState } from 'react';
import { ArrowLeft, Printer, ShieldCheck, Stethoscope } from 'lucide-react';
import { Link, useParams, useSearchParams } from 'react-router-dom';
import { getClientReport } from '../api/labApi';
import { ReportSkeleton } from '../components/Skeletons';
import type { ClientReport } from '../types/lab';

function formatNumber(value: number, decimals?: number): string {
  const rounded = decimals !== undefined ? value.toFixed(decimals) : String(value);
  return rounded.replace('.', ',');
}

export function ReportPage() {
  const { clientCode } = useParams<{ clientCode: string }>();
  const [searchParams] = useSearchParams();
  const sampleDate = searchParams.get('sampleDate');

  const [report, setReport] = useState<ClientReport | null>(null);
  const [isLoading, setIsLoading] = useState(true);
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

    getClientReport(clientCode, sampleDate)
      .then((data) => {
        if (!cancelled) {
          setReport(data);
        }
      })
      .catch((err) => {
        if (!cancelled) {
          setErrorMessage(err instanceof Error ? err.message : 'Không tải được báo cáo.');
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

  useEffect(() => {
    if (!report) return;
    const prevTitle = document.title;
    document.title = `Bao-cao-${report.clientCode}-${report.sampleDate}`;
    return () => {
      document.title = prevTitle;
    };
  }, [report]);

  if (isLoading) {
    return <ReportSkeleton />;
  }

  if (errorMessage || !report) {
    const doctorQuery = sampleDate ? `?sampleDate=${encodeURIComponent(sampleDate)}` : '';
    return (
      <div className="page-stack">
        <div className="report-toolbar no-print">
          <Link to="/" className="btn btn-outline">
            <ArrowLeft size={16} />
            <span>Quay lại danh sách</span>
          </Link>
          {clientCode && (
            <Link to={`/doctor/${encodeURIComponent(clientCode)}${doctorQuery}`} className="btn btn-primary">
              <ShieldCheck size={16} />
              <span>Mở màn hình bác sĩ</span>
            </Link>
          )}
        </div>
        <div className="alert-banner alert-banner--error" role="alert">
          {errorMessage ?? 'Không có dữ liệu báo cáo.'}
        </div>
      </div>
    );
  }

  const maxBarAge = Math.max(100, Math.ceil(Math.max(report.chronologicalAge, report.biologicalAge) / 10) * 10);
  const chronoPercent = Math.min(100, (report.chronologicalAge / maxBarAge) * 100);
  const bioPercent = Math.min(100, (report.biologicalAge / maxBarAge) * 100);
  const isBioHigher = report.ageDifference > 0;
  const absDiff = Math.abs(report.ageDifference);

  const summarySentence =
    report.ageDifference < 0
      ? `Tuổi sinh học ước tính của Anh/Chị đang thấp hơn tuổi theo năm sinh ${formatNumber(absDiff, 1)} năm.`
      : report.ageDifference > 0
        ? `Tuổi sinh học ước tính của Anh/Chị đang cao hơn tuổi theo năm sinh ${formatNumber(absDiff, 1)} năm.`
        : 'Tuổi sinh học ước tính của Anh/Chị đang tương đương với tuổi theo năm sinh.';

  const diffDisplay =
    report.ageDifference > 0
      ? `+${formatNumber(report.ageDifference, 1)} năm`
      : `${formatNumber(report.ageDifference, 1)} năm`;

  return (
    <div className="report-wrapper">
      <div className="report-toolbar no-print">
        <Link to="/" className="btn btn-outline">
          <ArrowLeft size={16} />
          <span>Quay lại danh sách</span>
        </Link>

        <button type="button" className="btn btn-primary" onClick={() => window.print()}>
          <Printer size={17} />
          <span>In / Xuất PDF (A4)</span>
        </button>
      </div>

      <article className="a4-sheet">
        <header className="a4-header">
          <div>
            <div className="a4-clinic">CTMEDTECH · PHÒNG KHÁM SỨC KHỎE DỰ PHÒNG</div>
            <h1 className="a4-title">Báo cáo sức khỏe tổng quát</h1>
          </div>
          <div className="a4-meta">
            <div>
              <strong>Khách hàng:</strong> {report.fullName}
            </div>
            <div className="a4-meta-line">
              <strong>Mã khách:</strong> {report.clientCode} &nbsp;·&nbsp; <strong>Ngày lấy mẫu:</strong>{' '}
              {report.sampleDate}
            </div>
          </div>
        </header>

        <p className="a4-greeting">
          Kính gửi Anh/Chị <strong>{report.fullName}</strong>, đây là bản tổng hợp 9 chỉ số xét nghiệm máu và{' '}
          <strong>tuổi sinh học ước tính từ xét nghiệm máu</strong> của Anh/Chị.
        </p>

        <section className="a4-age-section">
          <div className="a4-age-cards">
            <div className="a4-age-box">
              <div className="a4-age-label">Tuổi theo năm sinh</div>
              <div className="a4-age-value">{formatNumber(report.chronologicalAge, 2)} tuổi</div>
            </div>
            <div className="a4-age-box a4-age-box--highlight">
              <div className="a4-age-label">Tuổi sinh học ước tính</div>
              <div className={`a4-age-value ${isBioHigher ? 'text-warn' : 'text-teal'}`}>
                {formatNumber(report.biologicalAge, 1)} tuổi
              </div>
            </div>
            <div className="a4-age-box">
              <div className="a4-age-label">Mức chênh lệch</div>
              <div className={`a4-age-value ${isBioHigher ? 'text-warn' : 'text-teal'}`}>{diffDisplay}</div>
            </div>
          </div>

          <div className="a4-bars">
            <div className="a4-bar-row">
              <span className="a4-bar-name">Tuổi theo năm sinh</span>
              <svg
                className="a4-bar-svg"
                viewBox="0 0 300 14"
                preserveAspectRatio="none"
                role="img"
                aria-label={`Tuổi theo năm sinh ${formatNumber(report.chronologicalAge, 2)}`}
              >
                <defs>
                  <pattern id="chronoHatch" width="6" height="6" patternUnits="userSpaceOnUse" patternTransform="rotate(45)">
                    <line x1="0" y1="0" x2="0" y2="6" stroke="#000000" strokeWidth="2.5" />
                  </pattern>
                </defs>
                <rect x="0.75" y="0.75" width="298.5" height="12.5" rx="6" fill="#ffffff" stroke="#000000" strokeWidth="1.5" />
                <rect x="1.5" y="1.5" width={Math.max(4, (chronoPercent / 100) * 297)} height="11" rx="5" fill="url(#chronoHatch)" stroke="#000000" strokeWidth="1" />
              </svg>
              <span className="a4-bar-num">{formatNumber(report.chronologicalAge, 2)}</span>
            </div>

            <div className="a4-bar-row">
              <span className="a4-bar-name">Tuổi sinh học ước tính</span>
              <svg
                className="a4-bar-svg"
                viewBox="0 0 300 14"
                preserveAspectRatio="none"
                role="img"
                aria-label={`Tuổi sinh học ước tính ${formatNumber(report.biologicalAge, 1)}`}
              >
                <rect x="0.75" y="0.75" width="298.5" height="12.5" rx="6" fill="#ffffff" stroke="#000000" strokeWidth="1.5" />
                <rect
                  x="1.5"
                  y="1.5"
                  width={Math.max(4, (bioPercent / 100) * 297)}
                  height="11"
                  rx="5"
                  className={isBioHigher ? 'svg-bar-warn' : 'svg-bar-bio'}
                />
              </svg>
              <span className="a4-bar-num">{formatNumber(report.biologicalAge, 1)}</span>
            </div>
          </div>

          <p className="a4-age-summary">{summarySentence}</p>
        </section>

        <section className="a4-markers-section">
          <h2 className="a4-section-heading">9 chỉ số máu đã dùng (quy đổi về đơn vị chuẩn)</h2>
          <table className="a4-table">
            <thead>
              <tr>
                <th>Chỉ số</th>
                <th className="a4-col-val">Kết quả</th>
                <th>Giải thích ngắn</th>
              </tr>
            </thead>
            <tbody>
              {report.markers.map((marker) => (
                <tr key={marker.code} className={marker.isFlagged ? 'a4-row-flagged' : ''}>
                  <td className="a4-cell-name">
                    <span>{marker.name}</span>
                    {marker.isFlagged && <span className="a4-flag-tag">Lưu ý</span>}
                  </td>
                  <td className="a4-col-val">
                    <strong>{formatNumber(marker.value)}</strong> {marker.unit}
                  </td>
                  <td>{marker.explanation}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </section>

        <section className="a4-doctor-section">
          <h2 className="a4-section-heading a4-doctor-heading">
            <Stethoscope size={16} />
            <span>Điều nên trao đổi với bác sĩ</span>
          </h2>
          {report.doctorFlags.length === 0 ? (
            <p className="a4-doctor-empty">
              Chưa ghi nhận chỉ số nào cần trao đổi thêm trong đợt xét nghiệm này. Anh/Chị nên duy trì kiểm tra sức
              khỏe định kỳ theo hướng dẫn của bác sĩ.
            </p>
          ) : (
            <ul className="a4-doctor-list">
              {report.doctorFlags.map((flag) => (
                <li key={flag.markerCode}>{flag.message}</li>
              ))}
            </ul>
          )}
        </section>

        <footer className="a4-footer">
          <div className="a4-disclaimer">{report.disclaimer}</div>
          <div className="a4-page-num">Trang 1 / 1</div>
        </footer>
      </article>
    </div>
  );
}
