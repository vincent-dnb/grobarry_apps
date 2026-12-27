import { Component, OnInit, inject, signal } from '@angular/core';
import { ReactiveFormsModule, FormArray, FormBuilder, Validators } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { DecimalPipe, NgIf } from '@angular/common';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatIconModule } from '@angular/material/icon';
import { PurchaseRequisition } from '../../models/procurement.models';
import { RequisitionService } from '../../services/requisition';
import { MaterialService } from '../../services/material';
import { VendorService } from '../../services/vendor';
import { Material, Vendor } from '../../models/procurement.models';

@Component({
  selector: 'grob-requisitions',
  imports: [ReactiveFormsModule,MatTableModule,MatButtonModule,MatCardModule,MatFormFieldModule,MatInputModule,MatSelectModule,MatIconModule,DecimalPipe,NgIf],
  templateUrl: './requisitions.html',
  styleUrl: './requisitions.scss',
})
export class Requisitions implements OnInit {
  private service=inject(RequisitionService); private fb=inject(FormBuilder); private materialService=inject(MaterialService); private vendorService=inject(VendorService);
  readonly items=signal<PurchaseRequisition[]>([]); readonly materials=signal<Material[]>([]); readonly vendors=signal<Vendor[]>([]);
  readonly columns=['number','status','total','actions'];
  readonly form=this.fb.group({requisitionNumber:['',Validators.required],items:this.fb.array([])});
  get lineItems(){return this.form.get('items') as FormArray;}
  ngOnInit(){this.load();this.materialService.getAll().subscribe(v=>this.materials.set(v));this.vendorService.getAll().subscribe(v=>this.vendors.set(v));this.addLine();}
  load(){this.service.getAll().subscribe(v=>this.items.set(v));}
  addLine(){
    this.lineItems.push(this.fb.group({lineNumber:[this.lineItems.length+1,Validators.required],materialId:['',Validators.required],materialDescription:['',Validators.required],quantity:[1,Validators.required],unitOfMeasure:['',Validators.required],preferredVendorId:[''],estimatedNetPrice:[0,Validators.required]}));
  }
  removeLine(i:number){if(this.lineItems.length>1)this.lineItems.removeAt(i);}
  materialChanged(i:number){
    const line=this.lineItems.at(i); const material=this.materials().find(v=>v.id===line.value.materialId);
    if(material) line.patchValue({materialDescription:material.description,unitOfMeasure:material.unitOfMeasure});
  }
  save(){if(this.form.invalid)return; this.service.create(this.form.getRawValue()).subscribe(()=>{this.form.reset({requisitionNumber:''});this.lineItems.clear();this.addLine();this.load();});}
  approve(id:string){this.service.approve(id).subscribe(()=>this.load());}
}
