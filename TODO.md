# TODO - Next Features

## Phase 1: PDF Generation (High Priority)

- [ ] PDF Generation - Generate invoice PDFs with react-pdf
- [ ] Default Template - One default invoice template
- [ ] PDF Download - Download invoice as PDF from UI

## Phase 2: Payment Features (High Priority)

- [ ] QR Code Payment - SEPA/IBAN QR codes with qrcode.react
- [ ] Bank Account Display - Show IBAN on invoice PDF

## Phase 3: Invoice Management (Medium Priority)

- [ ] Sequential Numbering - Auto-increment with prefix/year
- [ ] Invoice Templates - Multiple styles (classic, modern, D-style)
- [ ] Invoice Status - Mark as paid/unpaid/overdue

## Phase 4: User Experience (Medium Priority)

- [ ] Multi-language - Slovak, English support
- [ ] Dashboard - Overview with statistics
- [ ] Search & Filter - Search invoices, clients, companies

## Phase 5: Advanced Features (Low Priority)

- [ ] Recurring Invoices - Auto-generate recurring invoices
- [ ] Email Invoices - Send invoices via email
- [ ] Client Portal - Clients view their own invoices
- [ ] Data Export - Export to CSV/Excel

---

## Implementation Notes

### PDF Generation
- Use `react-pdf` for PDF generation
- Create a default template component
- Render PDF server-side or client-side
- Add download button to invoice list and detail

### QR Code
- Use `qrcode.react` for QR generation
- Include: IBAN, amount, currency, variable symbol
- Display in PDF footer

### Sequential Numbering
- Store last invoice number per user
- Format: `INV-2026-0001`
- Auto-increment on create

### Multi-language
- Use `react-i18next` for translations
- Add translation files for SK/EN
- Language selector in settings