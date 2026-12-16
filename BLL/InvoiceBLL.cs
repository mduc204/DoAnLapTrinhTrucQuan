using System;
using System.Collections.Generic;
using DoAnLapTrinhTrucQuan.DAL;
using DoAnLapTrinhTrucQuan.Models;

namespace DoAnLapTrinhTrucQuan.BLL
{
    public class InvoiceBLL
    {
        private readonly InvoiceDAL _invoiceDal = new();

        internal List<Invoice> LoadInvoices(DateTime fromDate, DateTime toDate)
        {
            return _invoiceDal.GetInvoices(fromDate, toDate);
        }

        internal Invoice? GetInvoiceByCode(string invoiceCode)
        {
            return _invoiceDal.GetByCode(invoiceCode);
        }
    }
}
