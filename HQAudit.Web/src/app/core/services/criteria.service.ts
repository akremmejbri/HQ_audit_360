import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

const API_URL = 'http://localhost:5004/api';

export interface Criteria {
  id: string;
  category: string;
  title: string;
  description: string;
  orderIndex: number;
  active: boolean;
}

export interface CriteriaResponse {
  success: boolean;
  message: string;
  data: Criteria | Criteria[];
  errors?: string[];
}

@Injectable({
  providedIn: 'root'
})
export class CriteriaService {
  private apiUrl = `${API_URL}/criteria`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<CriteriaResponse> {
    return this.http.get<CriteriaResponse>(this.apiUrl);
  }

  getById(id: string): Observable<CriteriaResponse> {
    return this.http.get<CriteriaResponse>(`${this.apiUrl}/${id}`);
  }

  getByCategory(category: string): Observable<CriteriaResponse> {
    return this.http.get<CriteriaResponse>(`${this.apiUrl}/category/${category}`);
  }

  create(criteria: Partial<Criteria>): Observable<CriteriaResponse> {
    return this.http.post<CriteriaResponse>(this.apiUrl, criteria);
  }

  update(id: string, criteria: Partial<Criteria>): Observable<CriteriaResponse> {
    return this.http.put<CriteriaResponse>(`${this.apiUrl}/${id}`, criteria);
  }

  delete(id: string): Observable<CriteriaResponse> {
    return this.http.delete<CriteriaResponse>(`${this.apiUrl}/${id}`);
  }

  reorder(criteriaIds: string[]): Observable<CriteriaResponse> {
    return this.http.post<CriteriaResponse>(`${this.apiUrl}/reorder`, { criteriaIds });
  }
}
