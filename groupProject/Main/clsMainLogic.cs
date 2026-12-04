using System.Data;
using System.Reflection;
using groupProject.Common;

namespace groupProject.Main
{
    /// <summary>
    /// Provides the primary application logic for retrieving item data.
    /// </summary>
    internal class clsMainLogic
    {
        /// <summary>
        /// Provides access to the main SQL database operations.
        /// </summary>
        private readonly clsMainSQL sql = new clsMainSQL();

        /// <summary>
        /// Provides access to application data.
        /// </summary>
        private readonly clsDataAccess db = new clsDataAccess();

        /// <summary>
        /// Retrieves all items.
        /// </summary>
        /// <returns>A list of items.</returns>
        /// <exception cref="Exception">Thrown when an error occurs while retrieving or converting item data.</exception>
        public List<clsItem> GetAllItems()
        {
            try
            {
                List<clsItem> lstItems = new List<clsItem>();
                int iRowCount = 0;
                DataSet ds = db.ExecuteSQLStatement(sql.SelectAllItems(), ref iRowCount);

                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    lstItems.Add(new clsItem
                    {
                        ItemCode = row["ItemCode"].ToString() ?? "",
                        ItemDesc = row["ItemDesc"].ToString() ?? "",
                        Cost = Convert.ToDecimal(row["Cost"])
                    });
                }
                return lstItems;
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod()!.DeclaringType!.Name + "." + MethodInfo.GetCurrentMethod()!.Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// Adds a copy of an item to an invoice's line items.
        /// </summary>
        /// <param name="invoice">The invoice to which the item is added.</param>
        /// <param name="item">The item to copy and add to the invoice.</param>
        /// <exception cref="Exception">Thrown when the item cannot be added to the invoice.</exception>
        public void AddInvoiceItem(clsInvoice invoice, clsItem item)
        {
            try
            {
                clsItem newItem = new clsItem
                {
                    ItemCode = item.ItemCode,
                    ItemDesc = item.ItemDesc,
                    Cost = item.Cost
                };
                invoice.LineItems.Add(newItem);
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod()!.DeclaringType!.Name + "." + MethodInfo.GetCurrentMethod()!.Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// Removes an item from an invoice.
        /// </summary>
        /// <param name="invoice">The invoice from which to remove the item.</param>
        /// <param name="item">The item to remove.</param>
        /// <exception cref="Exception">Thrown when the item cannot be removed from the invoice.</exception>
        public void RemoveInvoiceItem(clsInvoice invoice, clsItem item)
        {
            try
            {
                invoice.LineItems.Remove(item);
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod()!.DeclaringType!.Name + "." + MethodInfo.GetCurrentMethod()!.Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// Calculates the total cost of all invoice line items.
        /// </summary>
        /// <param name="invoice">The invoice whose line item costs are totaled.</param>
        /// <returns>The sum of the costs of all invoice line items.</returns>
        /// <exception cref="Exception">Thrown when an error occurs while calculating the total.</exception>
        public decimal GetTotal(clsInvoice invoice)
        {
            try
            {
                return invoice.LineItems.Sum(item => item.Cost);
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod()!.DeclaringType!.Name + "." + MethodInfo.GetCurrentMethod()!.Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// Saves an invoice and its line items to the database.
        /// </summary>
        /// <param name="invoice">The invoice to save.</param>
        /// <exception cref="Exception">Thrown when the invoice cannot be saved.</exception>
        public void SaveInvoice(clsInvoice invoice)
        {
            try
            {
                DateTime dtDate = invoice.InvoiceDate!.Value;
                decimal dTotal = GetTotal(invoice);

                if (invoice.InvoiceNum == null)
                {
                    db.ExecuteNonQuery(sql.InsertInvoice(dtDate, dTotal));
                    invoice.InvoiceNum = Convert.ToInt32(db.ExecuteScalarSQL(sql.SelectMaxInvoiceNum()));
                }
                else
                {
                    db.ExecuteNonQuery(sql.UpdateInvoice(invoice.InvoiceNum.Value, dtDate, dTotal));
                    db.ExecuteNonQuery(sql.DeleteLineItems(invoice.InvoiceNum.Value));
                }

                for (int i = 0; i < invoice.LineItems.Count; i++)
                {
                    db.ExecuteNonQuery(sql.InsertLineItem(invoice.InvoiceNum.Value, i + 1, invoice.LineItems[i].ItemCode));
                }
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod()!.DeclaringType!.Name + "." + MethodInfo.GetCurrentMethod()!.Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// Loads an invoice and its line items by invoice number.
        /// </summary>
        /// <param name="iInvoiceNum">The invoice number to load.</param>
        /// <returns>The loaded invoice.</returns>
        /// <exception cref="Exception">Thrown when the invoice cannot be found or an error occurs while loading the invoice.</exception>
        public clsInvoice LoadInvoice(int iInvoiceNum)
        {
            try
            {
                int iRowCount = 0;
                DataSet dsInvoice = db.ExecuteSQLStatement(sql.SelectInvoice(iInvoiceNum), ref iRowCount);

                if (iRowCount == 0)
                {
                    throw new Exception("Invoice " + iInvoiceNum + " not found.");
                }

                clsInvoice invoice = new clsInvoice
                {
                    InvoiceNum = iInvoiceNum,
                    InvoiceDate = Convert.ToDateTime(dsInvoice.Tables[0].Rows[0]["InvoiceDate"])
                };

                DataSet dsLines = db.ExecuteSQLStatement(sql.SelectLineItems(iInvoiceNum), ref iRowCount);

                foreach (DataRow row in dsLines.Tables[0].Rows)
                {
                    invoice.LineItems.Add(new clsItem
                    {
                        ItemCode = row["ItemCode"].ToString() ?? "",
                        ItemDesc = row["ItemDesc"].ToString() ?? "",
                        Cost = Convert.ToDecimal(row["Cost"])
                    });
                }
                return invoice;
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod()!.DeclaringType!.Name + "." + MethodInfo.GetCurrentMethod()!.Name + " -> " + ex.Message);
            }
        }
    }
}
