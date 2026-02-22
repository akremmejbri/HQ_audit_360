import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

const API_URL = 'http://localhost:5004/api';

export interface DiagnosticCriteria {
  id: string;
  criteriaId: string;
  name: string;
  compliant: boolean;
  observations: string;
}

export interface Diagnostic {
  id: string;
  establishmentId: string;
  establishmentName: string;
  auditDate: Date;
  auditorId: string;
  auditorName: string;
  criteria: DiagnosticCriteria[];
  score: number;
  status: 'Draft' | 'Submitted' | 'Approved' | 'Rejected';
  observations: string;
}

export interface DiagnosticResponse {
  success: boolean;
  message: string;
  data: Diagnostic | Diagnostic[];
  errors?: string[];
}

@Injectable({
  providedIn: 'root'
})
export class DiagnosticService {
  private apiUrl = `${API_URL}/diagnostics`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<DiagnosticResponse> {
    return this.http.get<DiagnosticResponse>(this.apiUrl);
  }

  getById(id: string): Observable<DiagnosticResponse> {
    return this.http.get<DiagnosticResponse>(`${this.apiUrl}/${id}`);
  }

  getByEstablishment(establishmentId: string): Observable<DiagnosticResponse> {
    return this.http.get<DiagnosticResponse>(`${this.apiUrl}/establishment/${establishmentId}`);
  }

  create(diagnostic: Partial<Diagnostic>): Observable<DiagnosticResponse> {
    return this.http.post<DiagnosticResponse>(this.apiUrl, diagnostic);
  }

  update(id: string, diagnostic: Partial<Diagnostic>): Observable<DiagnosticResponse> {
    return this.http.put<DiagnosticResponse>(`${this.apiUrl}/${id}`, diagnostic);
  }

  submit(id: string): Observable<DiagnosticResponse> {
    return this.http.post<DiagnosticResponse>(`${this.apiUrl}/${id}/submit`, {});
  }

  approve(id: string): Observable<DiagnosticResponse> {
    return this.http.post<DiagnosticResponse>(`${this.apiUrl}/${id}/approve`, {});
  }

  reject(id: string, reason: string): Observable<DiagnosticResponse> {
    return this.http.post<DiagnosticResponse>(`${this.apiUrl}/${id}/reject`, { reason });
  }

  delete(id: string): Observable<DiagnosticResponse> {
    return this.http.delete<DiagnosticResponse>(`${this.apiUrl}/${id}`);
  }
}
