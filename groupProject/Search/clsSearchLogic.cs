using System;
using System.Collections.Generic;
using System.Text;
using System.Data;

namespace groupProject.Search
{
    /// <summary>
    /// Contains the logic for the Search Window
    /// </summary>
    internal class clsSearchLogic
    {
        private readonly clsDataAccess dataAccess = new clsDataAccess();
        private readonly clsSearchSQL searchSQL = new clsSearchSQL();

        /// <summary>
        /// Gets all invoices for the Search Window
        /// </summary>
        public DataTable GetAllInvoices()
        {
            try
            {
                return RunQuery(searchSQL.SelectAllInvoices());
            }
            catch (Exception ex)
            {
                throw new Exception("Could not load invoices", ex);
            }
        }

        /// <summary>
        /// Gets all invoices numbers for the dropdown
        /// </summary>
        public DataTable GetInvoiceNumbers()
        {
            try
            {
                return RunQuery(searchSQL.SelectInvoiceNumbers());
            }
            catch (Exception ex)
            {
                throw new Exception("Could not load invoice numbers", ex);
            }
        }

        /// <summary>
        /// Gets the invoice dates for the dropdown
        /// </summary>
        public DataTable GetInvoiceDates()
        {
            try
            {
                return RunQuery(searchSQL.SelectInvoiceDates());
            }
            catch (Exception ex)
            {
                throw new Exception("Could not load invoice dates", ex);
            }
        }

        /// <summary>
        /// Gets the invoice totals for the dropdown
        /// </summary>
        public DataTable GetInvoiceTotals()
        {
            try
            {
                return RunQuery(searchSQL.SelectInvoiceTotals());
            }
            catch (Exception ex)
            {
                throw new Exception("Could not load invoice totals", ex);
            }
        }

        /// <summary>
        /// Gets invoices that matches selected filters
        /// </summary>
        public DataTable GetMatchingInvoices(
            int? invoiceNumber, DateTime? invoiceDate, decimal? totalCost)
        {
            try
            {
                DataTable invoices = GetAllInvoices();
                DataTable matches = invoices.Clone();

                foreach (DataRow invoice in invoices.Rows)
                {
                    if (invoiceNumber.HasValue &&
                        Convert.ToInt32(invoice["InvoiceNum"]) != invoiceNumber.Value)
                    {
                        continue;
                    }

                    if (invoiceDate.HasValue &&
                        (invoice.IsNull("InvoiceDate") ||
                         Convert.ToDateTime(invoice["InvoiceDate"]).Date != invoiceDate.Value.Date))
                    {
                        continue;
                    }

                    if (totalCost.HasValue &&
                        (invoice.IsNull("TotalCost") ||
                         Convert.ToDecimal(invoice["TotalCost"]) != totalCost.Value))
                    {
                        continue;
                    }

                    matches.ImportRow(invoice);
                }

                return matches;
            }
            catch (Exception ex)
            {
                throw new Exception("Could not filter invoices", ex);
            }
        }

        /// <summary>
        /// Runs a search query and returns its result table
        /// </summary>
        /// <param name="sql">The SQL statement</param>
        /// <returns>The table the query returns</returns>
        private DataTable RunQuery(string sql)
        {
            try
            {
                int rowCount = 0;
                DataSet results = dataAccess.ExecuteSQLStatement(sql, ref rowCount);
                return results.Tables[0];
            }
            catch (Exception ex)
            {
                throw new Exception("Could not run the search query.", ex);
            }
        }
    }
}
