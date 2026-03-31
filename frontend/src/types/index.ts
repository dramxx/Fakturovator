// Company types
export interface Company {
  id: number;
  businessName: string;
  street?: string;
  city?: string;
  zip?: string;
  state?: string;
  companyIdICO?: string;
  taxNumberDIC?: string;
  vatIdICDPH?: string;
  vatPayer: boolean;
  phone?: string;
  email?: string;
  website?: string;
  defaultBankAccount?: string;
  noteAboveItems?: string;
  noteBelowItems?: string;
  issuedBy?: string;
  details?: string;
  createdAt: string;
  updatedAt?: string;
}

export interface CreateCompanyRequest {
  businessName: string;
  street?: string;
  city?: string;
  zip?: string;
  state?: string;
  companyIdICO?: string;
  taxNumberDIC?: string;
  vatIdICDPH?: string;
  vatPayer: boolean;
  phone?: string;
  email?: string;
  website?: string;
  defaultBankAccount?: string;
  noteAboveItems?: string;
  noteBelowItems?: string;
  issuedBy?: string;
  details?: string;
}

export interface UpdateCompanyRequest extends CreateCompanyRequest {}

// Client types
export interface Client {
  id: number;
  businessName: string;
  street?: string;
  city?: string;
  zip?: string;
  state?: string;
  companyIdICO?: string;
  taxNumberDIC?: string;
  vatIdICDPH?: string;
  email?: string;
  details?: string;
  deliveryBusinessName?: string;
  deliveryStreet?: string;
  deliveryCity?: string;
  deliveryZIP?: string;
  deliveryState?: string;
  totalDiscountPercent: number;
  dueDateDays: number;
  defaultPriceLevel?: string;
  defaultPaymentMethod?: string;
  defaultLanguage?: string;
  defaultCurrency?: string;
  noteAboveItems?: string;
  noteBelowItems?: string;
  createdAt: string;
  updatedAt?: string;
}

export interface CreateClientRequest {
  businessName: string;
  street?: string;
  city?: string;
  zip?: string;
  state?: string;
  companyIdICO?: string;
  taxNumberDIC?: string;
  vatIdICDPH?: string;
  email?: string;
  details?: string;
  deliveryBusinessName?: string;
  deliveryStreet?: string;
  deliveryCity?: string;
  deliveryZIP?: string;
  deliveryState?: string;
  totalDiscountPercent?: number;
  dueDateDays?: number;
  defaultPriceLevel?: string;
  defaultPaymentMethod?: string;
  defaultLanguage?: string;
  defaultCurrency?: string;
  noteAboveItems?: string;
  noteBelowItems?: string;
}

export interface UpdateClientRequest extends CreateClientRequest {}

// Invoice types
export interface InvoiceItem {
  id: number;
  itemDescription: string;
  unit: string;
  quantity: number;
  pricePerUnit: number;
  vatRate: number;
  lineTotal: number;
  lineVat: number;
  lineTotalWithVat: number;
}

export interface CreateInvoiceItemRequest {
  itemDescription: string;
  unit?: string;
  quantity?: number;
  pricePerUnit?: number;
  vatRate?: number;
}

export interface Invoice {
  id: number;
  supplierCompanyId: number;
  supplierCompanyName?: string;
  customerClientId: number;
  customerClientName?: string;
  invoiceNumber: string;
  invoiceType: string;
  dateOfIssue: string;
  dateOfDelivery?: string;
  dueDate?: string;
  orderNumber?: string;
  serviceOrSymbol?: string;
  currency: string;
  paymentMethod?: string;
  alreadyPaid: number;
  alreadyPaidCurrency?: string;
  discountPercent: number;
  displayMessage?: string;
  language?: string;
  noteAboveItems?: string;
  noteBeforeItems?: string;
  internalNote?: string;
  issuedBy?: string;
  labels?: string;
  invoiceStyle?: string;
  items: InvoiceItem[];
  subtotal: number;
  totalVat: number;
  totalWithVat: number;
  totalDue: number;
  createdAt: string;
  updatedAt?: string;
}

export interface CreateInvoiceRequest {
  supplierCompanyId: number;
  customerClientId: number;
  invoiceNumber: string;
  invoiceType?: string;
  dateOfIssue: string;
  dateOfDelivery?: string;
  dueDate?: string;
  orderNumber?: string;
  serviceOrSymbol?: string;
  currency?: string;
  paymentMethod?: string;
  alreadyPaid?: number;
  alreadyPaidCurrency?: string;
  discountPercent?: number;
  displayMessage?: string;
  language?: string;
  noteAboveItems?: string;
  noteBeforeItems?: string;
  internalNote?: string;
  issuedBy?: string;
  labels?: string;
  invoiceStyle?: string;
  items: CreateInvoiceItemRequest[];
}

export interface UpdateInvoiceRequest extends CreateInvoiceRequest {}

// API Query Keys
export const COMPANIES_QUERY_KEY = 'companies';
export const CLIENTS_QUERY_KEY = 'clients';
export const INVOICES_QUERY_KEY = 'invoices';