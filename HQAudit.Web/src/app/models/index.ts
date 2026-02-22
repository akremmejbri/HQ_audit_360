// Common Models

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T | null;
  errors: Record<string, string> | null;
}

export interface PaginatedResponse<T> {
  items: T[];
  totalCount: number;
  pageIndex: number;
  pageSize: number;
  totalPages: number;
}

export enum EstablishmentType {
  Restaurant = 'Restaurant',
  Cafe = 'Cafe',
  Bakery = 'Bakery',
  Supermarket = 'Supermarket',
  Other = 'Other'
}

export enum DiagnosticStatus {
  Draft = 'Draft',
  InProgress = 'InProgress',
  Submitted = 'Submitted',
  Approved = 'Approved',
  Rejected = 'Rejected'
}

export enum AlertSeverity {
  Low = 'Low',
  Medium = 'Medium',
  High = 'High',
  Critical = 'Critical'
}

// Establishment Models

export interface Establishment {
  id: string;
  name: string;
  type: EstablishmentType;
  email: string;
  phone: string;
  address: string;
  city: string;
  county: string;
  postalCode: string;
  licenseNumber: string;
  licenseExpiryDate: Date;
  isActive: boolean;
  createdAt: Date;
  updatedAt: Date;
}

export interface CreateEstablishmentRequest {
  name: string;
  type: EstablishmentType;
  email: string;
  phone: string;
  address: string;
  city: string;
  county: string;
  postalCode: string;
  licenseNumber: string;
  licenseExpiryDate: Date;
}

export interface UpdateEstablishmentRequest {
  name: string;
  type: EstablishmentType;
  email: string;
  phone: string;
  address: string;
  city: string;
  county: string;
  postalCode: string;
  licenseNumber: string;
  licenseExpiryDate: Date;
  isActive: boolean;
}

// Criterion Models

export interface Criterion {
  id: string;
  code: string;
  name: string;
  description: string;
  category: string;
  weight: number;
  minScore: number;
  maxScore: number;
  isActive: boolean;
  createdAt: Date;
  updatedAt: Date;
}

export interface CreateCriterionRequest {
  code: string;
  name: string;
  description: string;
  category: string;
  weight: number;
  minScore: number;
  maxScore: number;
}

export interface UpdateCriterionRequest {
  code: string;
  name: string;
  description: string;
  category: string;
  weight: number;
  minScore: number;
  maxScore: number;
  isActive: boolean;
}

// Diagnostic Models

export interface Diagnostic {
  id: string;
  establishmentId: string;
  establishment?: Establishment;
  inspectorId: string;
  inspectorName?: string;
  status: DiagnosticStatus;
  inspectionDate: Date;
  completionDate?: Date;
  totalScore?: number;
  notes?: string;
  items: DiagnosticItem[];
  createdAt: Date;
  updatedAt: Date;
}

export interface DiagnosticItem {
  id: string;
  diagnosticId: string;
  criterionId: string;
  criterion?: Criterion;
  score: number;
  observations: string;
  isConforming: boolean;
  createdAt: Date;
  updatedAt: Date;
}

export interface CreateDiagnosticRequest {
  establishmentId: string;
  inspectionDate: Date;
  notes?: string;
}

export interface AddDiagnosticItemRequest {
  criterionId: string;
  score: number;
  observations: string;
  isConforming: boolean;
}

// Alert Models

export interface Alert {
  id: string;
  diagnosticId: string;
  diagnostic?: Diagnostic;
  severity: AlertSeverity;
  message: string;
  isResolved: boolean;
  resolvedAt?: Date;
  resolvedBy?: string;
  createdAt: Date;
  updatedAt: Date;
}

export interface AlertStats {
  total: number;
  critical: number;
  high: number;
  medium: number;
  low: number;
  resolved: number;
}

// User Models

export interface User {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  role: string;
  isActive: boolean;
  createdAt: Date;
  updatedAt: Date;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  user: User;
  accessToken: string;
  refreshToken: string;
}

export interface RefreshTokenRequest {
  refreshToken: string;
}
