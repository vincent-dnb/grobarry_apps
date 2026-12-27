import { Component, OnInit, signal, inject } from '@angular/core';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatCardModule } from '@angular/material/card';
import { Material as MaterialModel } from '../../models/procurement.models';
import { MaterialService } from '../../services/material';

@Component({
  selector: 'grob-materials',
  imports: [ReactiveFormsModule, MatTableModule, MatButtonModule, MatIconModule, MatFormFieldModule, MatInputModule, MatCardModule],
  templateUrl: './materials.html',
  styleUrl: './materials.scss',
})
export class Materials implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly service = inject(MaterialService);
  readonly items = signal<MaterialModel[]>([]);
  readonly loading = signal(false);
  readonly editingId = signal<string|null>(null);
  readonly columns = ['code','description','uom','type','group','actions'];
  readonly form = this.fb.group({
    materialCode: ['', Validators.required],
    description: ['', Validators.required],
    unitOfMeasure: ['', Validators.required],
    materialType: ['', Validators.required],
    materialGroup: ['', Validators.required],
  });

  ngOnInit(): void { this.load(); }

  load(): void {
    this.loading.set(true);
    this.service.getAll().subscribe({
      next: items => { this.items.set(items); this.loading.set(false); },
      error: () => this.loading.set(false),
    });
  }

  edit(item: MaterialModel): void {
    this.editingId.set(item.id);
    this.form.reset(item);
  }

  save(): void {
    if (this.form.invalid) return;
    const request = this.form.getRawValue() as Omit<MaterialModel,'id'>;
    const result = this.editingId()
      ? this.service.update(this.editingId()!, request)
      : this.service.create(request);
    result.subscribe({ next: () => { this.form.reset(); this.editingId.set(null); this.load(); } });
  }
}
