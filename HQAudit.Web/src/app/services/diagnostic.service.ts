import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { environment } from '../../environments/environment';
import {
  Diagnostic,
  DiagnosticItem,
  CreateDiagnosticRequest,
  AddDiagnosticItemRequest,
  ApiResponse,
  PaginatedResponse
} from '../models';

@Injectable({
  providedIn: 'root'
})
export class DiagnosticService {
  private apiUrl = `${environment.apiUrl}/diagnostics`;

  constructor(private http: HttpClient) { }

  getDiagnostics(pageIndex = 0, pageSize = 10): Observable<PaginatedResponse<Diagnostic>> {
    const params = new HttpParams()
      .set('pageIndex', pageIndex.toString())
      .set('pageSize', pageSize.toString());

    return this.http.get<ApiResponse<PaginatedResponse<Diagnostic>>>(this.apiUrl, { params })
      .pipe(map(response => response.data!));
  }

  getDiagnostic(id: string): Observable<Diagnostic> {
    return this.http.get<ApiResponse<Diagnostic>>(`${this.apiUrl}/${id}`)
      .pipe(map(response => response.data!));
  }

  createDiagnostic(request: CreateDiagnosticRequest): Observable<Diagnostic> {
    return this.http.post<ApiResponse<Diagnostic>>(this.apiUrl, request)
      .pipe(map(response => response.data!));
  }

  updateDiagnostic(id: string, request: Partial<Diagnostic>): Observable<Diagnostic> {
    return this.http.put<ApiResponse<Diagnostic>>(`${this.apiUrl}/${id}`, request)
      .pipe(map(response => response.data!));
  }

  deleteDiagnostic(id: string): Observable<void> {
    return this.http.delete<ApiResponse<void>>(`${this.apiUrl}/${id}`)
      .pipe(map(() => undefined));
  }

  addItem(diagnosticId: string, request: AddDiagnosticItemRequest): Observable<DiagnosticItem> {
    return this.http.post<ApiResponse<DiagnosticItem>>(`${this.apiUrl}/${diagnosticId}/items`, request)
      .pipe(map(response => response.data!));
  }

  updateItem(diagnosticId: string, itemId: string, request: Partial<DiagnosticItem>): Observable<DiagnosticItem> {
    return this.http.put<ApiResponse<DiagnosticItem>>(`${this.apiUrl}/${diagnosticId}/items/${itemId}`, request)
      .pipe(map(response => response.data!));
  }

  removeItem(diagnosticId: string, itemId: string): Observable<void> {
    return this.http.delete<ApiResponse<void>>(`${this.apiUrl}/${diagnosticId}/items/${itemId}`)
      .pipe(map(() => undefined));
  }

  submitDiagnostic(id: string): Observable<Diagnostic> {
    return this.http.post<ApiResponse<Diagnostic>>(`${this.apiUrl}/${id}/submit`, {})
      .pipe(map(response => response.data!));
  }

  generateReport(id: string): Observable<Blob> {
    return this.http.get(`${this.apiUrl}/${id}/report`, { responseType: 'blob' });
  }

  getDiagnosticsByEstablishment(establishmentId: string): Observable<Diagnostic[]> {
    const params = new HttpParams().set('establishmentId', establishmentId);
    return this.http.get<ApiResponse<Diagnostic[]>>(this.apiUrl, { params })
      .pipe(map(response => response.data || []));
  }
}
