import { Component, OnInit, ViewChild, signal, inject } from '@angular/core';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { MatPaginator, MatPaginatorModule } from '@angular/material/paginator';
import { MatSort, MatSortModule } from '@angular/material/sort';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { Material as MaterialModel } from '../../models/procurement.models';
import { MaterialService } from '../../services/material';
import { MaterialDialog, MaterialDialogData } from '../../components/material-dialog/material-dialog';

@Component({
  selector: 'grob-materials',
  imports: [MatTableModule, MatPaginatorModule, MatSortModule, MatButtonModule, MatCardModule, MatDialogModule],
  templateUrl: './materials.html',
  styleUrl: './materials.scss',
})
export class Materials implements OnInit {
  private readonly service = inject(MaterialService);
  private readonly dialog = inject(MatDialog);
  readonly items = signal<MaterialModel[]>([]);
  readonly loading = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly successMessage = signal<string | null>(null);
  readonly columns = ['code','description','uom','type','group','actions'];
  readonly dataSource = new MatTableDataSource<MaterialModel>([]);

  @ViewChild(MatPaginator)
  set paginator(paginator: MatPaginator | undefined) {
    if (paginator) this.dataSource.paginator = paginator;
  }

  @ViewChild(MatSort)
  set sort(sort: MatSort | undefined) {
    if (sort) this.dataSource.sort = sort;
  }

  ngOnInit(): void { this.load(); }

  load(): void {
    this.loading.set(true);
    this.errorMessage.set(null);
    this.service.getAll().subscribe({
      next: items => {
        this.items.set(items);
        this.dataSource.data = items;
        this.dataSource.paginator?.firstPage();
        this.loading.set(false);
      },
      error: error => {
        this.errorMessage.set(this.getErrorMessage(error));
        this.loading.set(false);
      },
    });
  }

  create(): void {
    this.openDialog({ mode: 'create' });
  }

  view(item: MaterialModel): void {
    this.dialog.open(MaterialDialog, {
      data: { mode: 'view', material: item } satisfies MaterialDialogData,
      width: 'min(560px, calc(100vw - 32px))',
    });
  }

  edit(item: MaterialModel): void {
    this.openDialog({ mode: 'edit', material: item });
  }

  private openDialog(data: MaterialDialogData): void {
    this.errorMessage.set(null);
    this.successMessage.set(null);
    this.dialog.open(MaterialDialog, {
      data,
      width: 'min(560px, calc(100vw - 32px))',
    }).afterClosed().subscribe(saved => {
      if (saved) {
        this.successMessage.set('Material saved successfully.');
        this.load();
      }
    });
  }

  private getErrorMessage(error: unknown): string {
    return error instanceof Error ? error.message : 'The request could not be completed.';
  }
}
