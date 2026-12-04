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
  isDoctorApproved: boolean;
  doctorApprovedAtUtc: string | null;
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

export interface DoctorMeasurementItem {
  code: string;
  name: string;
  rawValue: string | null;
  rawUnit: string | null;
  standardValue: number | null;
  standardUnit: string;
  isFlagged: boolean;
}

export interface DoctorReview {
  clientCode: string;
  fullName: string;
  dob: string | null;
  sex: string | null;
  sampleDate: string | null;
  status: RecordStatus;
  statusLabel: string;
  chronologicalAge: number | null;
  biologicalAge: number | null;
  isDoctorApproved: boolean;
  doctorApprovedAtUtc: string | null;
  measurements: DoctorMeasurementItem[];
  doctorFlags: DoctorFlag[];
  issues: string[];
}

export interface ApprovalResult {
  clientCode: string;
  sampleDate: string;
  isDoctorApproved: boolean;
  doctorApprovedAtUtc: string;
}
