using System.Data;
using groupProject.Common;

namespace groupProject.Items
{
    public class clsItemsLogic
    {
        private clsItemsSQL sql = new clsItemsSQL(); // sql statements
        private clsDataAccess db = new clsDataAccess(); //db statements

        /// <summary>
        /// take all db items and put them into a list keeping each one as an object
        /// </summary>
        /// <returns></returns>
        public List<clsItems> GetAllItems()
        {
            List<clsItems> lstItems = new List<clsItems>();
            int iRowCount = 0;

            DataSet ds = db.ExecuteSQLStatement(sql.GetAllItems(), ref iRowCount);

            foreach (DataRow row in ds.Tables[0].Rows)
            {
                lstItems.Add(new clsItems
                {
                    ItemCode = row["ItemCode"].ToString() ?? "",
                    ItemDesc = row["ItemDesc"].ToString() ?? "",
                    Cost = Convert.ToDecimal(row["Cost"])
                });
            }

            return lstItems;
        }
        /// <summary>
        /// Checks whether an item code already exists in the database.
        /// </summary>
        /// <param name="sItemCode">The item code to check.</param>
        /// <returns>True if the item code already exists.</returns>
        public bool ItemCodeExists(string sItemCode)
        {
            // Get all existing items from the database.
            List<clsItems> lstItems = GetAllItems();

            try
            {
                // Check each item for a matching item code.
                foreach (clsItems item in lstItems)
                {
                    if (item.ItemCode.Equals(sItemCode, StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }

                return false;

            }
            catch (Exception ex)
            {
                // Log the exception and rethrow it.
                Console.WriteLine($"Error checking item code existence: {ex.Message}");
                throw;
            }
        }
        /// <summary>
        /// add new item 
        /// </summary>
        /// <param name="clsNewItem"></param>
        public void AddItem(clsItems clsNewItem)
        {
            //Add new item to database
            db.ExecuteNonQuery(sql.AddItem(clsNewItem));
        }
        /// <summary>
        /// edit either existing or new item 
        /// </summary>
        /// <param name="clsOldItem"></param>
        /// <param name="clsNewItem"></param>
        public void EditItem(clsItems clsOldItem, clsItems clsNewItem)
        {
            //Edit item in database
            db.ExecuteNonQuery(sql.EditItem(clsOldItem, clsNewItem));
        }
        /// <summary>
        /// delte selected item
        /// </summary>
        /// <param name="clsItemToDelete"></param>
        public void DeleteItem(clsItems clsItemToDelete)
        {
            //Delete item from database
            db.ExecuteNonQuery(sql.DeleteItem(clsItemToDelete));
        }
        /// <summary>
        /// Gets the distinct invoice numbers that use the selected item.
        /// </summary>
        /// <param name="clsItemToCheck">The item being checked.</param>
        /// <returns>A list of invoice numbers containing this item.</returns>
        public List<string> GetInvoicesForItem(clsItems clsItemToCheck)
        {
            // Create a list to hold the invoice numbers.
            List<string> lstInvoices = new List<string>();

            // Variable to hold the number of rows returned.
            int iRowCount = 0;

            // Run the SQL query to get invoices containing this item.
            DataSet ds = db.ExecuteSQLStatement(
                sql.GetInvoicesForItem(clsItemToCheck), ref iRowCount);

            // Add each invoice number to the list.
            foreach (DataRow row in ds.Tables[0].Rows)
            {
                lstInvoices.Add(row["InvoiceNum"].ToString() ?? "");
            }

            // Return the list of invoice numbers.
            return lstInvoices;
        }
    }
}
