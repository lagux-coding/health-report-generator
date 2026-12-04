import type { ApiResponse, ClientListItem, ClientReport, ImportBatchResult } from '../types/lab';

const API_BASE_URL = (import.meta.env.VITE_API_BASE_URL ?? '').replace(/\/+$/, '');

function buildApiUrl(path: string): string {
  return `${API_BASE_URL}${path}`;
}

async function safeFetch(input: string, init?: RequestInit): Promise<Response> {
  try {
    return await fetch(input, init);
  } catch {
    throw new Error('Không thể kết nối tới hệ thống. Vui lòng thử lại sau.');
  }
}

async function parseResponse<T>(res: Response): Promise<T> {
  const rawText = await res.text();
  if (!rawText) {
    throw new Error('Hệ thống tạm thời chưa phản hồi. Vui lòng thử lại sau.');
  }

  let payload: ApiResponse<T>;
  try {
    payload = JSON.parse(rawText) as ApiResponse<T>;
  } catch {
    throw new Error('Dữ liệu phản hồi không hợp lệ. Vui lòng thử lại sau.');
  }

  if (!res.ok || !payload.success || payload.data === null) {
    if (res.status >= 500) {
      throw new Error('Hệ thống đang gặp sự cố tạm thời. Vui lòng thử lại sau.');
    }
    throw new Error(payload.message || 'Không thể xử lý yêu cầu.');
  }

  return payload.data;
}

export async function importCsvBatch(file: File): Promise<ImportBatchResult> {
  const formData = new FormData();
  formData.append('file', file);

  const res = await safeFetch(buildApiUrl('/api/batches/import'), {
    method: 'POST',
    body: formData,
  });

  return parseResponse<ImportBatchResult>(res);
}

export async function getLatestClients(): Promise<ClientListItem[]> {
  const res = await safeFetch(buildApiUrl('/api/clients'));
  return parseResponse<ClientListItem[]>(res);
}

export async function getClientReport(clientCode: string, sampleDate?: string | null): Promise<ClientReport> {
  const params = new URLSearchParams();
  if (sampleDate) {
    params.set('sampleDate', sampleDate);
  }
  const query = params.toString();
  const path = `/api/clients/${encodeURIComponent(clientCode)}/report${query ? `?${query}` : ''}`;

  const res = await safeFetch(buildApiUrl(path));
  return parseResponse<ClientReport>(res);
}
