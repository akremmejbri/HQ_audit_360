import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { environment } from '../../environments/environment';
import {
  Establishment,
  CreateEstablishmentRequest,
  UpdateEstablishmentRequest,
  ApiResponse,
  PaginatedResponse
} from '../models';

@Injectable({
  providedIn: 'root'
})
export class EstablishmentService {
  private apiUrl = `${environment.apiUrl}/establishments`;

  constructor(private http: HttpClient) { }

  getEstablishments(pageIndex = 0, pageSize = 10): Observable<PaginatedResponse<Establishment>> {
    const params = new HttpParams()
      .set('pageIndex', pageIndex.toString())
      .set('pageSize', pageSize.toString());

    return this.http.get<ApiResponse<PaginatedResponse<Establishment>>>(this.apiUrl, { params })
      .pipe(map(response => response.data!));
  }

  getEstablishment(id: string): Observable<Establishment> {
    return this.http.get<ApiResponse<Establishment>>(`${this.apiUrl}/${id}`)
      .pipe(map(response => response.data!));
  }

  createEstablishment(request: CreateEstablishmentRequest): Observable<Establishment> {
    return this.http.post<ApiResponse<Establishment>>(this.apiUrl, request)
      .pipe(map(response => response.data!));
  }

  updateEstablishment(id: string, request: UpdateEstablishmentRequest): Observable<Establishment> {
    return this.http.put<ApiResponse<Establishment>>(`${this.apiUrl}/${id}`, request)
      .pipe(map(response => response.data!));
  }

  deleteEstablishment(id: string): Observable<void> {
    return this.http.delete<ApiResponse<void>>(`${this.apiUrl}/${id}`)
      .pipe(map(() => undefined));
  }

  searchEstablishments(query: string): Observable<Establishment[]> {
    const params = new HttpParams().set('query', query);
    return this.http.get<ApiResponse<Establishment[]>>(`${this.apiUrl}/search`, { params })
      .pipe(map(response => response.data || []));
  }
}
