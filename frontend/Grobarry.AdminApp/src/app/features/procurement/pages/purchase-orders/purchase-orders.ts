import { Component, OnInit, inject, signal } from '@angular/core';
import { ReactiveFormsModule, FormArray, FormBuilder, Validators } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatCardModule } from '@angular/material/card';
import { DecimalPipe } from '@angular/common';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { PurchaseOrder, PurchaseRequisition, Material, Vendor } from '../../models/procurement.models';
import { PurchaseOrderService } from '../../services/purchase-order';
import { RequisitionService } from '../../services/requisition';
import { VendorService } from '../../services/vendor';
import { MaterialService } from '../../services/material';

@Component({
  selector: 'grob-purchase-orders',
  imports: [ReactiveFormsModule,MatTableModule,MatCardModule,MatFormFieldModule,MatInputModule,MatSelectModule,MatIconModule,MatButtonModule,DecimalPipe],
  templateUrl: './purchase-orders.html',
  styleUrl: './purchase-orders.scss',
})
export class PurchaseOrders implements OnInit {
  private service=inject(PurchaseOrderService); private fb=inject(FormBuilder); private requisitions=inject(RequisitionService); private vendors=inject(VendorService); private materials=inject(MaterialService);
  readonly items=signal<PurchaseOrder[]>([]); readonly approved=signal<PurchaseRequisition[]>([]); readonly vendorItems=signal<Vendor[]>([]); readonly materialItems=signal<Material[]>([]);
  readonly columns=['number','vendor','status','total'];
  readonly form=this.fb.group({orderNumber:['',Validators.required],vendorId:['',Validators.required],purchaseRequisitionId:[''],referenceDocumentNumber:[''],items:this.fb.array([])});
  get lineItems(){return this.form.get('items') as FormArray;}
  ngOnInit(){this.load();this.requisitions.getAll().subscribe(v=>this.approved.set(v.filter(r=>r.status==='Approved')));this.vendors.getAll().subscribe(v=>this.vendorItems.set(v));this.materials.getAll().subscribe(v=>this.materialItems.set(v));this.addLine();}
  load(){this.service.getAll().subscribe(v=>this.items.set(v));}
  addLine(){this.lineItems.push(this.fb.group({lineNumber:[this.lineItems.length+1],materialId:['',Validators.required],materialDescription:['',Validators.required],quantity:[1,Validators.required],unitOfMeasure:['',Validators.required],unitPrice:[0,Validators.required]}));}
  removeLine(i:number){if(this.lineItems.length>1)this.lineItems.removeAt(i);}
  materialChanged(i:number){const line=this.lineItems.at(i);const m=this.materialItems().find(v=>v.id===line.value.materialId);if(m)line.patchValue({materialDescription:m.description,unitOfMeasure:m.unitOfMeasure});}
  convertFromRequisition(id:string){const r=this.approved().find(v=>v.id===id);if(!r)return;this.form.patchValue({purchaseRequisitionId:id,referenceDocumentNumber:r.requisitionNumber});this.lineItems.clear();for(const i of r.items){this.lineItems.push(this.fb.group({lineNumber:[i.lineNumber],materialId:[i.materialId,Validators.required],materialDescription:[i.materialDescription,Validators.required],quantity:[i.quantity,Validators.required],unitOfMeasure:[i.unitOfMeasure,Validators.required],unitPrice:[i.estimatedNetPrice,Validators.required]}));if(i.preferredVendorId)this.form.patchValue({vendorId:i.preferredVendorId});}}
  save(){if(this.form.invalid)return;this.service.create(this.form.getRawValue()).subscribe(()=>{this.load();this.form.reset();this.lineItems.clear();this.addLine();});}
}
