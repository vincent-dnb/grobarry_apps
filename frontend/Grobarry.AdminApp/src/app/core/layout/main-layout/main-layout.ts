import { Component, HostListener, signal, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatDialogModule, MatDialog } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { TenantContext } from '../../services/tenant-context';

@Component({
  selector: 'grob-main-layout',
  imports: [
    RouterOutlet, RouterLink, RouterLinkActive, FormsModule,
    MatSidenavModule, MatToolbarModule, MatListModule, MatIconModule,
    MatButtonModule, MatDialogModule, MatFormFieldModule, MatInputModule,
  ],
  templateUrl: './main-layout.html',
  styleUrl: './main-layout.scss',
})
export class MainLayout {
  protected readonly isMobile = signal(window.innerWidth <= 800);
  protected readonly tenantContext = inject(TenantContext);
  protected readonly dialog = inject(MatDialog);
  protected readonly creatingTenant = signal(false);
  protected readonly tenantName = signal('');
  protected readonly taxNumber = signal('');
  protected readonly menuGroups = [
    {
      title: 'Masters',
      items: [
        { label: 'Materials', route: '/procurement/materials' },
        { label: 'Vendors', route: '/procurement/vendors' },
      ],
    },
    {
      title: 'Purchase',
      items: [
        { label: 'Dashboard', route: '/procurement/dashboard' },
        { label: 'Requisitions', route: '/procurement/requisitions' },
        { label: 'Purchase Orders', route: '/procurement/purchase-orders' },
        { label: 'Goods Receipts', route: '/procurement/goods-receipts' },
        { label: 'Vendor Invoices', route: '/procurement/vendor-invoices' },
      ],
    },
    {
      title: 'Sales',
      items: [
        { label: 'Storefront', route: '/procurement/dashboard' },
      ],
    },
  ];

  @HostListener('window:resize')
  onResize(): void {
    this.isMobile.set(window.innerWidth <= 800);
  }

  createTenant(): void {
    if (!this.tenantName().trim() || !this.taxNumber().trim()) return;
    this.creatingTenant.set(true);
    this.tenantContext.createTenant(this.tenantName(), this.taxNumber()).subscribe({
      next: result => {
        this.tenantContext.setTenant(result.tenantId);
        this.tenantName.set('');
        this.taxNumber.set('');
        this.creatingTenant.set(false);
      },
      error: () => this.creatingTenant.set(false),
    });
  }
}
