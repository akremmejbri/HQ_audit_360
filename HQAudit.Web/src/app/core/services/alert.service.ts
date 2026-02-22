import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

const API_URL = 'http://localhost:5004/api';

export interface Alert {
  id: string;
  establishmentId: string;
  establishmentName: string;
  severity: 'Critical' | 'Warning' | 'Info';
  title: string;
  description: string;
  diagnosticId?: string;
  createdDate: Date;
  resolvedDate?: Date;
  status: 'Open' | 'Resolved' | 'In Progress';
  assignedTo?: string;
}

export interface AlertResponse {
  success: boolean;
  message: string;
  data: Alert | Alert[];
  errors?: string[];
}

@Injectable({
  providedIn: 'root'
})
export class AlertService {
  private apiUrl = `${API_URL}/alerts`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<AlertResponse> {
    return this.http.get<AlertResponse>(this.apiUrl);
  }

  getById(id: string): Observable<AlertResponse> {
    return this.http.get<AlertResponse>(`${this.apiUrl}/${id}`);
  }

  getByStatus(status: string): Observable<AlertResponse> {
    return this.http.get<AlertResponse>(`${this.apiUrl}/status/${status}`);
  }

  getBySeverity(severity: string): Observable<AlertResponse> {
    return this.http.get<AlertResponse>(`${this.apiUrl}/severity/${severity}`);
  }

  create(alert: Partial<Alert>): Observable<AlertResponse> {
    return this.http.post<AlertResponse>(this.apiUrl, alert);
  }

  update(id: string, alert: Partial<Alert>): Observable<AlertResponse> {
    return this.http.put<AlertResponse>(`${this.apiUrl}/${id}`, alert);
  }

  resolve(id: string): Observable<AlertResponse> {
    return this.http.post<AlertResponse>(`${this.apiUrl}/${id}/resolve`, {});
  }

  assign(id: string, userId: string): Observable<AlertResponse> {
    return this.http.post<AlertResponse>(`${this.apiUrl}/${id}/assign`, { userId });
  }

  delete(id: string): Observable<AlertResponse> {
    return this.http.delete<AlertResponse>(`${this.apiUrl}/${id}`);
  }
}
