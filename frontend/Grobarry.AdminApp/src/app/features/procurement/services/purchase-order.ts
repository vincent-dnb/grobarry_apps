import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
import { PurchaseOrder } from '../models/procurement.models';

@Injectable({ providedIn: 'root' })
export class PurchaseOrderService {
  constructor(private http: HttpClient) {}
  getAll() { return this.http.get<PurchaseOrder[]>(`${environment.apiUrl}/procurement/purchase-orders`); }
  create(request: unknown) { return this.http.post<PurchaseOrder>(`${environment.apiUrl}/procurement/purchase-orders`, request); }
}
