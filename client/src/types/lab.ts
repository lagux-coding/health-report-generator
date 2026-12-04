export type RecordStatus = 'Ready' | 'MissingData' | 'NeedsReview';

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T | null;
  errors?: string[] | null;
}

export interface ClientListItem {
  clientCode: string;
  sampleDate: string | null;
  status: RecordStatus;
  statusLabel: string;
  reasons: string[];
  rowNumbers: number[];
}

export interface ImportBatchResult {
  batchId: string;
  fileName: string;
  importedAtUtc: string;
  totalRows: number;
  readyCount: number;
  missingDataCount: number;
  needsReviewCount: number;
  clients: ClientListItem[];
}

export interface BiomarkerReportItem {
  code: string;
  name: string;
  value: number;
  unit: string;
  explanation: string;
  isFlagged: boolean;
}

export interface DoctorFlag {
  markerCode: string;
  message: string;
}

export interface ClientReport {
  clientCode: string;
  fullName: string;
  sampleDate: string;
  chronologicalAge: number;
  biologicalAge: number;
  ageDifference: number;
  markers: BiomarkerReportItem[];
  doctorFlags: DoctorFlag[];
  disclaimer: string;
}
