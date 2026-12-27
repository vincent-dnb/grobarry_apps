import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
import { GoodsReceipt } from '../models/procurement.models';

@Injectable({ providedIn: 'root' })
export class GoodsReceiptService {
  constructor(private http: HttpClient) {}
  getAll() { return this.http.get<GoodsReceipt[]>(`${environment.apiUrl}/procurement/goods-receipts`); }
  create(request: unknown) { return this.http.post<GoodsReceipt>(`${environment.apiUrl}/procurement/goods-receipts`, request); }
}
