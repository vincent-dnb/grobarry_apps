import { Component, inject, signal } from '@angular/core';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { Material } from '../../models/procurement.models';
import { MaterialService } from '../../services/material';

export type MaterialDialogData =
  | { mode: 'create' }
  | { mode: 'view' | 'edit'; material: Material };

@Component({
  selector: 'grob-material-dialog',
  imports: [ReactiveFormsModule, MatDialogModule, MatButtonModule, MatFormFieldModule, MatInputModule],
  templateUrl: './material-dialog.html',
  styleUrl: './material-dialog.scss',
})
export class MaterialDialog {
  private readonly fb = inject(FormBuilder).nonNullable;
  private readonly service = inject(MaterialService);
  private readonly dialogRef = inject<MatDialogRef<MaterialDialog, boolean>>(MatDialogRef);
  readonly data = inject<MaterialDialogData>(MAT_DIALOG_DATA);
  readonly saving = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly form = this.fb.group({
    materialCode: [this.data.mode === 'create' ? '' : this.data.material.materialCode, Validators.required],
    description: [this.data.mode === 'create' ? '' : this.data.material.description, Validators.required],
    unitOfMeasure: [this.data.mode === 'create' ? '' : this.data.material.unitOfMeasure, Validators.required],
    materialType: [this.data.mode === 'create' ? '' : this.data.material.materialType, Validators.required],
    materialGroup: [this.data.mode === 'create' ? '' : this.data.material.materialGroup, Validators.required],
  });

  save(): void {
    if (this.data.mode === 'view' || this.form.invalid || this.saving()) return;

    this.saving.set(true);
    this.errorMessage.set(null);
    const request = this.form.getRawValue();
    const result = this.data.mode === 'create'
      ? this.service.create(request)
      : this.service.update(this.data.material.id, request);

    result.subscribe({
      next: () => this.dialogRef.close(true),
      error: error => {
        this.errorMessage.set(error instanceof Error ? error.message : 'The request could not be completed.');
        this.saving.set(false);
      },
    });
  }
}
