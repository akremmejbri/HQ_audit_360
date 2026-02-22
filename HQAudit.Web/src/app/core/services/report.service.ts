import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

const API_URL = 'http://localhost:5004/api';

export interface Report {
  id: string;
  title: string;
  type: 'Compliance' | 'Trends' | 'Statistics' | 'Custom';
  description: string;
  createdDate: Date;
  generatedBy: string;
  establishments: number;
  diagnostics: number;
  criticalAlerts: number;
  url?: string;
}

export interface ReportResponse {
  success: boolean;
  message: string;
  data: Report | Report[];
  errors?: string[];
}

@Injectable({
  providedIn: 'root'
})
export class ReportService {
  private apiUrl = `${API_URL}/reports`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<ReportResponse> {
    return this.http.get<ReportResponse>(this.apiUrl);
  }

  getById(id: string): Observable<ReportResponse> {
    return this.http.get<ReportResponse>(`${this.apiUrl}/${id}`);
  }

  generate(type: string, filters?: any): Observable<ReportResponse> {
    return this.http.post<ReportResponse>(`${this.apiUrl}/generate`, { type, filters });
  }

  generateCompliance(establishmentIds?: string[]): Observable<ReportResponse> {
    return this.http.post<ReportResponse>(`${this.apiUrl}/generate/compliance`, { establishmentIds });
  }

  generateTrends(days: number = 30): Observable<ReportResponse> {
    return this.http.post<ReportResponse>(`${this.apiUrl}/generate/trends`, { days });
  }

  generateStatistics(): Observable<ReportResponse> {
    return this.http.post<ReportResponse>(`${this.apiUrl}/generate/statistics`, {});
  }

  export(id: string, format: 'pdf' | 'excel' | 'csv'): Observable<Blob> {
    return this.http.get(`${this.apiUrl}/${id}/export/${format}`, { responseType: 'blob' });
  }

  delete(id: string): Observable<ReportResponse> {
    return this.http.delete<ReportResponse>(`${this.apiUrl}/${id}`);
  }
}
