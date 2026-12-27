namespace Procurement.Domain;

public enum PurchaseRequisitionStatus { Draft, Approved, ConvertedToPO, Rejected }
public enum PurchaseOrderStatus { Draft, Issued, PartiallyReceived, Completed, Cancelled }
public enum VendorInvoiceStatus { PendingVerification, Verified, Disputed, Paid }
