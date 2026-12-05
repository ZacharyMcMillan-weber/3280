using System;
using System.Collections.Generic;
using System.Text;

namespace groupProject.Search
{
    /// <summary>
    /// Contains the SQL used by the Search Window
    /// </summary>
    internal class clsSearchSQL
    {
        // invoice SQL
        public string SelectAllInvoices()
        {
            try
            {
                return "SELECT * FROM Invoices ORDER BY InvoiceNum";
            }
            catch (Exception ex)
            {
                throw new Exception("Could not build the invoice list query.", ex);
            }
        }

        // SQL for the three dropdowns

        /// <summary>
        /// Gets distinct invoice numbers in ascending order
        /// </summary>
        public string SelectInvoiceNumbers()
        {
            try
            {
                return "SELECT DISTINCT InvoiceNum FROM Invoices ORDER BY InvoiceNum";
            }
            catch (Exception ex)
            {
                throw new Exception("Could not build the invoice numbers query.", ex);
            }
        }

        /// <summary>
        /// Gets distinct invoice dates in ascending order
        /// </summary>
        public string SelectInvoiceDates()
        {
            try
            {
                return "SELECT DISTINCT InvoiceDate FROM Invoices ORDER BY InvoiceDate";
            }
            catch (Exception ex)
            {
                throw new Exception("Could not build the invoice dates query.", ex);
            }
        }

        /// <summary>
        /// Gets distinct invoice totals from lowest to highest
        /// </summary>
        public string SelectInvoiceTotals()
        {
            try
            {
                return "SELECT DISTINCT TotalCost FROM Invoices ORDER BY TotalCost";
            }
            catch (Exception ex)
            {
                throw new Exception("Could not build the invoice totals query.", ex);
            }
        }
    }
}
