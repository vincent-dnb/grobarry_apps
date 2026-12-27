import { Component, OnInit, inject, signal } from '@angular/core';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { DecimalPipe, NgIf } from '@angular/common';
import { VendorInvoice, Vendor, PurchaseOrder, GoodsReceipt } from '../../models/procurement.models';
import { VendorInvoiceService } from '../../services/vendor-invoice';
import { VendorService } from '../../services/vendor';
import { PurchaseOrderService } from '../../services/purchase-order';
import { GoodsReceiptService } from '../../services/goods-receipt';

@Component({
  selector: 'grob-vendor-invoices',
  imports: [ReactiveFormsModule,MatTableModule,MatCardModule,MatButtonModule,MatFormFieldModule,MatInputModule,MatSelectModule,DecimalPipe,NgIf],
  templateUrl: './vendor-invoices.html',
  styleUrl: './vendor-invoices.scss',
})
export class VendorInvoices implements OnInit {
  private service=inject(VendorInvoiceService); private fb=inject(FormBuilder);
  private vendorService=inject(VendorService); private orderService=inject(PurchaseOrderService); private receiptService=inject(GoodsReceiptService);
  readonly items=signal<VendorInvoice[]>([]); readonly vendors=signal<Vendor[]>([]);
  readonly orders=signal<PurchaseOrder[]>([]); readonly receipts=signal<GoodsReceipt[]>([]);
  readonly selected=signal<VendorInvoice|null>(null);
  readonly columns=['number','vendor','amount','status','actions'];
  readonly form=this.fb.group({invoiceNumber:['',Validators.required],vendorId:['',Validators.required],purchaseOrderId:[''],goodsReceiptId:[''],vendorReferenceNumber:[''],netAmount:[0,Validators.required]});
  ngOnInit(){this.load();this.vendorService.getAll().subscribe(v=>this.vendors.set(v));this.orderService.getAll().subscribe(v=>this.orders.set(v));this.receiptService.getAll().subscribe(v=>this.receipts.set(v));}
  load(){this.service.getAll().subscribe(v=>this.items.set(v));}
  save(){if(this.form.invalid)return;this.service.create(this.form.getRawValue()).subscribe(()=>{this.load();this.form.reset({netAmount:0});});}
  select(r:VendorInvoice){this.selected.set(r);}
  verify(r:VendorInvoice){this.service.verify(r.id).subscribe(()=>this.load());}
}
