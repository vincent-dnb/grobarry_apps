import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment';
import { Material, MaterialSortField, PageResult } from '../models/procurement.models';

@Injectable({ providedIn: 'root' })
export class MaterialService {
  constructor(private http: HttpClient) {}

  getAll() {
    return this.http.get<Material[]>(`${environment.apiUrl}/procurement/materials`);
  }

  getPage(pageIndex: number, pageSize: number, sortBy: MaterialSortField, sortDirection: 'asc' | 'desc') {
    return this.http.get<PageResult<Material>>(`${environment.apiUrl}/procurement/materials/paged`, {
      params: {
        pageIndex,
        pageSize,
        sortBy,
        sortDirection,
      },
    });
  }

  create(request: Omit<Material, 'id'>) {
    return this.http.post<Material>(`${environment.apiUrl}/procurement/materials`, request);
  }

  update(id: string, request: Omit<Material, 'id'>) {
    return this.http.put<Material>(`${environment.apiUrl}/procurement/materials/${id}`, request);
  }
}
