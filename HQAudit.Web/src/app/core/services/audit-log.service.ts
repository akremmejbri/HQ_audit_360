import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

const API_URL = 'http://localhost:5004/api';

export interface AuditLog {
  id: string;
  userId: string;
  userName: string;
  action: string;
  targetType: string;
  targetId: string;
  targetName: string;
  details: string;
  ipAddress: string;
  timestamp: Date;
}

export interface AuditLogResponse {
  success: boolean;
  message: string;
  data: AuditLog | AuditLog[];
  errors?: string[];
}

@Injectable({
  providedIn: 'root'
})
export class AuditLogService {
  private apiUrl = `${API_URL}/audit-logs`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<AuditLogResponse> {
    return this.http.get<AuditLogResponse>(this.apiUrl);
  }

  getById(id: string): Observable<AuditLogResponse> {
    return this.http.get<AuditLogResponse>(`${this.apiUrl}/${id}`);
  }

  getByUser(userId: string): Observable<AuditLogResponse> {
    return this.http.get<AuditLogResponse>(`${this.apiUrl}/user/${userId}`);
  }

  getByTarget(targetId: string): Observable<AuditLogResponse> {
    return this.http.get<AuditLogResponse>(`${this.apiUrl}/target/${targetId}`);
  }

  getByAction(action: string): Observable<AuditLogResponse> {
    return this.http.get<AuditLogResponse>(`${this.apiUrl}/action/${action}`);
  }

  getByDateRange(startDate: Date, endDate: Date): Observable<AuditLogResponse> {
    return this.http.get<AuditLogResponse>(`${this.apiUrl}/range`, {
      params: {
        startDate: startDate.toISOString(),
        endDate: endDate.toISOString()
      }
    });
  }

  search(query: string): Observable<AuditLogResponse> {
    return this.http.get<AuditLogResponse>(`${this.apiUrl}/search`, {
      params: { q: query }
    });
  }

  delete(id: string): Observable<AuditLogResponse> {
    return this.http.delete<AuditLogResponse>(`${this.apiUrl}/${id}`);
  }
}
