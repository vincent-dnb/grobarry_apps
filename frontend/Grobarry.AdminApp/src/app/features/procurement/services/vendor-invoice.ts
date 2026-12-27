import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
import { VendorInvoice } from '../models/procurement.models';

@Injectable({ providedIn: 'root' })
export class VendorInvoiceService {
  constructor(private http: HttpClient) {}
  getAll() { return this.http.get<VendorInvoice[]>(`${environment.apiUrl}/procurement/vendor-invoices`); }
  create(request: unknown) { return this.http.post<VendorInvoice>(`${environment.apiUrl}/procurement/vendor-invoices`, request); }
  verify(id: string) { return this.http.post<VendorInvoice>(`${environment.apiUrl}/procurement/vendor-invoices/${id}/verify`, {}); }
}
