import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
import { PurchaseRequisition } from '../models/procurement.models';

@Injectable({ providedIn: 'root' })
export class RequisitionService {
  constructor(private http: HttpClient) {}
  getAll() { return this.http.get<PurchaseRequisition[]>(`${environment.apiUrl}/procurement/requisitions`); }
  create(request: unknown) { return this.http.post<PurchaseRequisition>(`${environment.apiUrl}/procurement/requisitions`, request); }
  approve(id: string) { return this.http.post<PurchaseRequisition>(`${environment.apiUrl}/procurement/requisitions/${id}/approve`, {}); }
}
