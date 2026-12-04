import { AlertCircle, CheckCircle2, FileWarning } from 'lucide-react';
import type { RecordStatus } from '../types/lab';

interface StatusBadgeProps {
  status: RecordStatus;
  label: string;
}

export function StatusBadge({ status, label }: StatusBadgeProps) {
  const icon =
    status === 'Ready' ? (
      <CheckCircle2 size={15} />
    ) : status === 'MissingData' ? (
      <FileWarning size={15} />
    ) : (
      <AlertCircle size={15} />
    );

  const variantClass =
    status === 'Ready'
      ? 'status-badge--ready'
      : status === 'MissingData'
        ? 'status-badge--missing'
        : 'status-badge--review';

  return (
    <span className={`status-badge ${variantClass}`}>
      {icon}
      <span>{label}</span>
    </span>
  );
}
