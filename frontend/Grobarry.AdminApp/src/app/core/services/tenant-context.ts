import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class TenantContext {
  readonly tenantId = signal<string | null>(localStorage.getItem('tenantId'));

  constructor(private http: HttpClient) {}

  setTenant(id: string): void {
    localStorage.setItem('tenantId', id);
    this.tenantId.set(id);
  }

  createTenant(businessName: string, taxRegistrationNumber: string) {
    return this.http.post<{ tenantId: string }>(`${environment.apiUrl}/tenants`, {
      businessName,
      taxRegistrationNumber,
    });
  }
}
