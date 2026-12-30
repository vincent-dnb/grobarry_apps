export interface Material {
  id: string; materialCode: string; description: string;
  unitOfMeasure: string; materialType: string; materialGroup: string;
}
export type MaterialSortField =
  | 'materialCode'
  | 'description'
  | 'unitOfMeasure'
  | 'materialType'
  | 'materialGroup';
export interface PageResult<T> {
  items: T[];
  totalCount: number;
  pageIndex: number;
  pageSize: number;
}
export interface Vendor {
  id: string; vendorCode: string; name: string; address?: string; bankAccountNumber?: string;
}
export interface RequisitionItem {
  lineNumber: number; materialId: string; materialDescription: string; quantity: number;
  unitOfMeasure: string; preferredVendorId?: string; estimatedNetPrice: number;
}
export interface PurchaseRequisition {
  id: string; requisitionNumber: string;
  status: 'Draft'|'Approved'|'ConvertedToPO'|'Rejected';
  totalEstimatedAmount: number; items: RequisitionItem[];
}
export interface PurchaseOrderItem {
  id: string;
  lineNumber: number; materialId: string; materialDescription: string; quantity: number;
  unitOfMeasure: string; unitPrice: number; netPrice: number;
}
export interface PurchaseOrder {
  id: string; orderNumber: string; vendorId: string; vendorName?: string;
  purchaseRequisitionId?: string; referenceDocumentNumber?: string;
  status: 'Draft'|'Issued'|'PartiallyReceived'|'Completed'|'Cancelled';
  totalNetAmount: number; items: PurchaseOrderItem[];
}
export interface GoodsReceiptItem {
  lineNumber: number; purchaseOrderItemId: string; materialId: string;
  receivedQuantity: number; netAmount: number;
}
export interface GoodsReceipt {
  id: string; documentNumber: string; purchaseOrderId: string; purchaseOrderNumber?: string;
  referenceNumber?: string; receivedDateUtc: string; totalNetAmount: number; items: GoodsReceiptItem[];
}
export interface VendorInvoice {
  id: string; invoiceNumber: string; vendorId: string; vendorName?: string;
  purchaseOrderId?: string; goodsReceiptId?: string; vendorReferenceNumber?: string;
  netAmount: number; status: 'PendingVerification'|'Verified'|'Disputed'|'Paid';
}
