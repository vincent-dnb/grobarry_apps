import { Component } from '@angular/core';
import { OnInit, signal, inject } from '@angular/core';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { Vendor as VendorModel } from '../../models/procurement.models';
import { VendorService } from '../../services/vendor';

@Component({
  selector: 'grob-vendors',
  imports: [ReactiveFormsModule,MatCardModule,MatTableModule,MatFormFieldModule,MatInputModule,MatButtonModule,MatIconModule],
  templateUrl: './vendors.html',
  styleUrl: './vendors.scss',
})
export class Vendors implements OnInit {
  private fb=inject(FormBuilder); private service=inject(VendorService);
  readonly items=signal<VendorModel[]>([]); readonly editingId=signal<string|null>(null);
  readonly columns=['code','name','address','bank','actions'];
  readonly form=this.fb.group({vendorCode:['',Validators.required],name:['',Validators.required],address:[''],bankAccountNumber:['']});
  ngOnInit(){ this.load(); }
  load(){ this.service.getAll().subscribe(items=>this.items.set(items)); }
  edit(v:VendorModel){ this.editingId.set(v.id); this.form.reset(v); }
  save(){ if(this.form.invalid)return; const r=this.form.getRawValue() as Omit<VendorModel,'id'>; const x=this.editingId()?this.service.update(this.editingId()!,r):this.service.create(r); x.subscribe(()=>{this.form.reset();this.editingId.set(null);this.load();}); }
}
