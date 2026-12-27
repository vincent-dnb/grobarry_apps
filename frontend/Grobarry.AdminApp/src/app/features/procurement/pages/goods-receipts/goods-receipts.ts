import { Component, OnInit, inject, signal } from '@angular/core';
import { ReactiveFormsModule, FormArray, FormBuilder, Validators } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatCardModule } from '@angular/material/card';
import { DecimalPipe, DatePipe } from '@angular/common';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { GoodsReceipt, PurchaseOrder } from '../../models/procurement.models';
import { GoodsReceiptService } from '../../services/goods-receipt';
import { PurchaseOrderService } from '../../services/purchase-order';

@Component({
  selector: 'grob-goods-receipts',
  imports: [ReactiveFormsModule,MatTableModule,MatCardModule,MatFormFieldModule,MatInputModule,MatSelectModule,MatButtonModule,MatIconModule,DecimalPipe,DatePipe],
  templateUrl: './goods-receipts.html',
  styleUrl: './goods-receipts.scss',
})
export class GoodsReceipts implements OnInit {
  private service=inject(GoodsReceiptService); private poService=inject(PurchaseOrderService); private fb=inject(FormBuilder);
  readonly items=signal<GoodsReceipt[]>([]); readonly orders=signal<PurchaseOrder[]>([]);
  readonly columns=['number','po','date','total'];
  readonly form=this.fb.group({documentNumber:['',Validators.required],purchaseOrderId:['',Validators.required],referenceNumber:[''],receivedDateUtc:[new Date().toISOString()],items:this.fb.array([])});
  get lineItems(){return this.form.get('items') as FormArray;}
  ngOnInit(){this.load();this.poService.getAll().subscribe(v=>this.orders.set(v.filter(o=>o.status!=='Completed'&&o.status!=='Cancelled')));}
  load(){this.service.getAll().subscribe(v=>this.items.set(v));}
  selectOrder(id:string){const po=this.orders().find(v=>v.id===id);if(!po)return;this.lineItems.clear();for(const i of po.items)this.lineItems.push(this.fb.group({lineNumber:[i.lineNumber],purchaseOrderItemId:[i.id||'',Validators.required],materialId:[i.materialId,Validators.required],receivedQuantity:[i.quantity,Validators.required],netAmount:[i.netPrice,Validators.required]}));}
  save(){if(this.form.invalid)return;this.service.create(this.form.getRawValue()).subscribe(()=>{this.load();this.form.reset({receivedDateUtc:new Date().toISOString()});this.lineItems.clear();});}
}
