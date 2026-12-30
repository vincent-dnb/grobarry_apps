import { Component, OnInit, ViewChild, signal, inject } from '@angular/core';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { MatPaginator, MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatSort, MatSortModule, Sort } from '@angular/material/sort';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { Material as MaterialModel, MaterialSortField } from '../../models/procurement.models';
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
  readonly mode = signal<'local' | 'server'>('server');
  readonly pageIndex = signal(0);
  readonly pageSize = signal(5);
  readonly totalCount = signal(0);
  readonly sortBy = signal<MaterialSortField>('materialCode');
  readonly sortDirection = signal<'asc' | 'desc'>('asc');
  readonly columns = ['code','description','uom','type','group','actions'];
  readonly dataSource = new MatTableDataSource<MaterialModel>([]);
  private paginator: MatPaginator | null = null;
  private sort: MatSort | null = null;

  @ViewChild(MatPaginator)
  set paginatorView(paginator: MatPaginator | undefined) {
    this.paginator = paginator ?? null;
    this.configureLocalDataSource();
  }

  @ViewChild(MatSort)
  set sortView(sort: MatSort | undefined) {
    this.sort = sort ?? null;
    this.configureLocalDataSource();
  }

  ngOnInit(): void { this.load(); }

  load(): void {
    this.loading.set(true);
    this.errorMessage.set(null);
    if (this.mode() === 'local') {
      this.service.getAll().subscribe({
        next: items => this.showItems(items, items.length),
        error: error => this.handleLoadError(error),
      });
      return;
    }

    this.service.getPage(this.pageIndex(), this.pageSize(), this.sortBy(), this.sortDirection()).subscribe({
      next: page => this.showItems(page.items, page.totalCount),
      error: error => this.handleLoadError(error),
    });
  }

  setMode(mode: 'local' | 'server'): void {
    if (this.mode() === mode) return;
    this.mode.set(mode);
    this.pageIndex.set(0);
    this.load();
  }

  onPage(event: PageEvent): void {
    this.pageIndex.set(event.pageIndex);
    this.pageSize.set(event.pageSize);
    if (this.mode() === 'server') this.load();
  }

  onSort(sort: Sort): void {
    if (!this.isSortField(sort.active) || (sort.direction !== 'asc' && sort.direction !== 'desc')) return;
    this.sortBy.set(sort.active);
    this.sortDirection.set(sort.direction);
    this.pageIndex.set(0);
    if (this.mode() === 'server') {
      this.load();
    } else {
      this.paginator?.firstPage();
    }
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
        if (data.mode === 'create') this.pageIndex.set(0);
        this.load();
      }
    });
  }

  private configureLocalDataSource(): void {
    const useLocalOperations = this.mode() === 'local';
    this.dataSource.paginator = useLocalOperations ? this.paginator : null;
    this.dataSource.sort = useLocalOperations ? this.sort : null;
  }

  private showItems(items: MaterialModel[], totalCount: number): void {
    this.items.set(items);
    this.dataSource.data = items;
    this.totalCount.set(totalCount);
    this.loading.set(false);
    this.configureLocalDataSource();
  }

  private handleLoadError(error: unknown): void {
    this.errorMessage.set(this.getErrorMessage(error));
    this.loading.set(false);
  }

  private isSortField(field: string): field is MaterialSortField {
    return ['materialCode', 'description', 'unitOfMeasure', 'materialType', 'materialGroup'].includes(field);
  }

  private getErrorMessage(error: unknown): string {
    return error instanceof Error ? error.message : 'The request could not be completed.';
  }
}
