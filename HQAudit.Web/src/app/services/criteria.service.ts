import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { environment } from '../../environments/environment';
import {
  Criterion,
  CreateCriterionRequest,
  UpdateCriterionRequest,
  ApiResponse,
  PaginatedResponse
} from '../models';

@Injectable({
  providedIn: 'root'
})
export class CriteriaService {
  private apiUrl = `${environment.apiUrl}/criteria`;

  constructor(private http: HttpClient) { }

  getCriteria(pageIndex = 0, pageSize = 10): Observable<PaginatedResponse<Criterion>> {
    const params = new HttpParams()
      .set('pageIndex', pageIndex.toString())
      .set('pageSize', pageSize.toString());

    return this.http.get<ApiResponse<PaginatedResponse<Criterion>>>(this.apiUrl, { params })
      .pipe(map(response => response.data!));
  }

  getCriterion(id: string): Observable<Criterion> {
    return this.http.get<ApiResponse<Criterion>>(`${this.apiUrl}/${id}`)
      .pipe(map(response => response.data!));
  }

  getCriterionByCode(code: string): Observable<Criterion> {
    return this.http.get<ApiResponse<Criterion>>(`${this.apiUrl}/code/${code}`)
      .pipe(map(response => response.data!));
  }

  createCriterion(request: CreateCriterionRequest): Observable<Criterion> {
    return this.http.post<ApiResponse<Criterion>>(this.apiUrl, request)
      .pipe(map(response => response.data!));
  }

  updateCriterion(id: string, request: UpdateCriterionRequest): Observable<Criterion> {
    return this.http.put<ApiResponse<Criterion>>(`${this.apiUrl}/${id}`, request)
      .pipe(map(response => response.data!));
  }

  deleteCriterion(id: string): Observable<void> {
    return this.http.delete<ApiResponse<void>>(`${this.apiUrl}/${id}`)
      .pipe(map(() => undefined));
  }

  getCategories(): Observable<string[]> {
    return this.http.get<ApiResponse<string[]>>(`${this.apiUrl}/categories`)
      .pipe(map(response => response.data || []));
  }

  getCriteriaByCategory(categoryId: string): Observable<Criterion[]> {
    return this.http.get<ApiResponse<Criterion[]>>(`${this.apiUrl}/category/${categoryId}`)
      .pipe(map(response => response.data || []));
  }

  searchCriteria(query: string): Observable<Criterion[]> {
    const params = new HttpParams().set('query', query);
    return this.http.get<ApiResponse<Criterion[]>>(`${this.apiUrl}/search`, { params })
      .pipe(map(response => response.data || []));
  }
}
