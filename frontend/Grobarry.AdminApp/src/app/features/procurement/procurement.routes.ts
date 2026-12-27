import { Routes } from '@angular/router';
import { Dashboard } from './pages/dashboard/dashboard';
import { Materials } from './pages/materials/materials';
import { Vendors } from './pages/vendors/vendors';
import { Requisitions } from './pages/requisitions/requisitions';
import { PurchaseOrders } from './pages/purchase-orders/purchase-orders';
import { GoodsReceipts } from './pages/goods-receipts/goods-receipts';
import { VendorInvoices } from './pages/vendor-invoices/vendor-invoices';

export const PROCUREMENT_ROUTES: Routes = [
  { path: 'dashboard', component: Dashboard },
  { path: 'materials', component: Materials },
  { path: 'vendors', component: Vendors },
  { path: 'requisitions', component: Requisitions },
  { path: 'purchase-orders', component: PurchaseOrders },
  { path: 'goods-receipts', component: GoodsReceipts },
  { path: 'vendor-invoices', component: VendorInvoices },
];
