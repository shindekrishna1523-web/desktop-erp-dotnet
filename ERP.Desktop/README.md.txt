# Desktop ERP System (.NET 8)

## 📌 Objective
A desktop-based ERP application for small/medium businesses covering:
- Accounting
- Billing
- Inventory
- GST (Indian compliance)

The system works completely offline using SQL Server LocalDB.

---

## 🛠 Technology Stack
- .NET 8
- WPF (MVVM Architecture)
- Entity Framework Core
- SQL Server LocalDB
- C#

---

## 🧩 Modules Implemented

### 1️⃣ Company Master
- Single company configuration
- Stores GSTIN and State Code
- Used for GST calculation logic

### 2️⃣ Party Master
- Customer / Supplier
- GSTIN and State Code
- Auto ledger creation
- Used in sales, payment, outstanding

### 3️⃣ Item Master
- Item Name, HSN, GST %
- Rate and Opening Stock
- Stock auto updated on sales

### 4️⃣ Sales Invoice
- Party selection
- Item-wise billing
- Automatic GST breakup:
  - Same State → CGST + SGST
  - Other State → IGST
- Stock reduction
- Ledger posting (Double Entry)
- No hard delete (Cancel bill supported)

### 5️⃣ Payment Entry
- Receive payment against party
- Cash / Bank ledger debit
- Party ledger credit
- Outstanding auto reduced

### 6️⃣ Reports
- Sales Report
- GST Report (CGST / SGST / IGST)
- Outstanding Report

---

## 📊 Accounting Rules
- Double Entry Accounting
- Every transaction posts ledger entries
- No delete of financial data
- Cancel bill reverses entries
- Inventory & Ledger handled in DB transaction

---

## 🇮🇳 GST Logic
- GST calculated per item
- Company StateCode compared with Party StateCode
- DB-driven (no hardcoded state)
- Fully compliant with Indian GST rules

---

## 🧱 Architecture
- MVVM Pattern
- Views (XAML)
- ViewModels (Business logic + Commands)
- Services (Accounting, GST, Reports)
- EF Core for data access

---

## 🔒 Data Safety
- Transactions used for sales & cancel
- Consistent stock & ledger
- Validation before save

---

## ✅ Status
✔ Fully functional  
✔ Interview ready  
✔ Submission ready  

---

## 👨‍💻 Developer Notes
This project demonstrates:
- Real-world ERP logic
- Accounting fundamentals
- GST compliance
- Clean MVVM separation

