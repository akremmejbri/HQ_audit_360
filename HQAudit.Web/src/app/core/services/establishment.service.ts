import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

const API_URL = 'http://localhost:5004/api';

export interface Establishment {
  id: string;
  name: string;
  address?: {
    street?: string;
    city?: string;
    postalCode?: string;
    country?: string;
  };
  street?: string;
  city?: string;
  type: string;
  licenseNumber?: string;
  manager?: string;
  managerId?: string;
  email?: string;
  phone?: string;
  lastAuditDate?: Date;
  lastDiagnosticDate?: Date;
  lastDiagnosticScore?: number;
  status?: 'Compliant' | 'Non-Compliant' | 'Under Review';
}

export interface EstablishmentResponse {
  success: boolean;
  message: string;
  data: Establishment | Establishment[];
  errors?: string[];
}

@Injectable({
  providedIn: 'root'
})
export class EstablishmentService {
  private apiUrl = `${API_URL}/establishments`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<EstablishmentResponse> {
    return this.http.get<EstablishmentResponse>(this.apiUrl);
  }

  getById(id: string): Observable<EstablishmentResponse> {
    return this.http.get<EstablishmentResponse>(`${this.apiUrl}/${id}`);
  }

  create(establishment: Partial<Establishment>): Observable<EstablishmentResponse> {
    return this.http.post<EstablishmentResponse>(this.apiUrl, establishment);
  }

  update(id: string, establishment: Partial<Establishment>): Observable<EstablishmentResponse> {
    return this.http.put<EstablishmentResponse>(`${this.apiUrl}/${id}`, establishment);
  }

  delete(id: string): Observable<EstablishmentResponse> {
    return this.http.delete<EstablishmentResponse>(`${this.apiUrl}/${id}`);
  }

  search(query: string): Observable<EstablishmentResponse> {
    return this.http.get<EstablishmentResponse>(`${this.apiUrl}/search`, {
      params: { q: query }
    });
  }
}
