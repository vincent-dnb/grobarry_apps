import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
import { Vendor } from '../models/procurement.models';

@Injectable({ providedIn: 'root' })
export class VendorService {
  constructor(private http: HttpClient) {}
  getAll() { return this.http.get<Vendor[]>(`${environment.apiUrl}/procurement/vendors`); }
  create(request: Omit<Vendor, 'id'>) { return this.http.post<Vendor>(`${environment.apiUrl}/procurement/vendors`, request); }
  update(id: string, request: Omit<Vendor, 'id'>) { return this.http.put<Vendor>(`${environment.apiUrl}/procurement/vendors/${id}`, request); }
}
