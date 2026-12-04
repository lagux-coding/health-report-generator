import type { ApiResponse, ClientListItem, ClientReport, ImportBatchResult } from '../types/lab';

async function parseResponse<T>(res: Response): Promise<T> {
  const payload = (await res.json()) as ApiResponse<T>;
  if (!res.ok || !payload.success || payload.data === null) {
    throw new Error(payload.message || 'Không thể xử lý yêu cầu.');
  }
  return payload.data;
}

export async function importCsvBatch(file: File): Promise<ImportBatchResult> {
  const formData = new FormData();
  formData.append('file', file);

  const res = await fetch('/api/batches/import', {
    method: 'POST',
    body: formData,
  });

  return parseResponse<ImportBatchResult>(res);
}

export async function getLatestClients(): Promise<ClientListItem[]> {
  const res = await fetch('/api/clients');
  return parseResponse<ClientListItem[]>(res);
}

export async function getClientReport(clientCode: string, sampleDate?: string | null): Promise<ClientReport> {
  const params = new URLSearchParams();
  if (sampleDate) {
    params.set('sampleDate', sampleDate);
  }
  const query = params.toString();
  const url = `/api/clients/${encodeURIComponent(clientCode)}/report${query ? `?${query}` : ''}`;

  const res = await fetch(url);
  return parseResponse<ClientReport>(res);
}
