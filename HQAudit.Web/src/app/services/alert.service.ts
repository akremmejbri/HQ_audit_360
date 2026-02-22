import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { environment } from '../../environments/environment';
import {
  Alert,
  AlertSeverity,
  AlertStats,
  ApiResponse,
  PaginatedResponse
} from '../models';

@Injectable({
  providedIn: 'root'
})
export class AlertService {
  private apiUrl = `${environment.apiUrl}/alerts`;

  constructor(private http: HttpClient) { }

  getAlerts(pageIndex = 0, pageSize = 10, severity?: AlertSeverity): Observable<PaginatedResponse<Alert>> {
    let params = new HttpParams()
      .set('pageIndex', pageIndex.toString())
      .set('pageSize', pageSize.toString());

    if (severity) {
      params = params.set('severity', severity);
    }

    return this.http.get<ApiResponse<PaginatedResponse<Alert>>>(this.apiUrl, { params })
      .pipe(map(response => response.data!));
  }

  getAlert(id: string): Observable<Alert> {
    return this.http.get<ApiResponse<Alert>>(`${this.apiUrl}/${id}`)
      .pipe(map(response => response.data!));
  }

  getUnresolvedAlerts(): Observable<Alert[]> {
    return this.http.get<ApiResponse<Alert[]>>(`${this.apiUrl}/unresolved`)
      .pipe(map(response => response.data || []));
  }

  getCriticalAlerts(): Observable<Alert[]> {
    return this.http.get<ApiResponse<Alert[]>>(`${this.apiUrl}/critical`)
      .pipe(map(response => response.data || []));
  }

  resolveAlert(id: string): Observable<Alert> {
    return this.http.post<ApiResponse<Alert>>(`${this.apiUrl}/${id}/resolve`, {})
      .pipe(map(response => response.data!));
  }

  getAlertStats(): Observable<AlertStats> {
    return this.http.get<ApiResponse<AlertStats>>(`${this.apiUrl}/stats`)
      .pipe(map(response => response.data!));
  }

  getAlertsByDiagnostic(diagnosticId: string): Observable<Alert[]> {
    const params = new HttpParams().set('diagnosticId', diagnosticId);
    return this.http.get<ApiResponse<Alert[]>>(this.apiUrl, { params })
      .pipe(map(response => response.data || []));
  }
}
