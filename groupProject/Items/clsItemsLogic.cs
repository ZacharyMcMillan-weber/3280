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
        public List<clsItem> GetAllItems()
        {
            List<clsItem> lstItems = new List<clsItem>();
            int iRowCount = 0;

            DataSet ds = db.ExecuteSQLStatement(sql.GetAllItems(), ref iRowCount);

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
        /// <summary>
        /// add new item 
        /// </summary>
        /// <param name="clsNewItem"></param>
        public void AddItem(clsItem clsNewItem)
        {
            //Add new item to database
            db.ExecuteNonQuery(sql.AddItem(clsNewItem));
        }
        /// <summary>
        /// edit either existing or new item 
        /// </summary>
        /// <param name="clsOldItem"></param>
        /// <param name="clsNewItem"></param>
        public void EditItem(clsItem clsOldItem, clsItem clsNewItem)
        {
            //Edit item in database
            db.ExecuteNonQuery(sql.EditItem(clsOldItem, clsNewItem));
        }
        /// <summary>
        /// delte selected item
        /// </summary>
        /// <param name="clsItemToDelete"></param>
        public void DeleteItem(clsItem clsItemToDelete)
        {
            //Delete item from database
            db.ExecuteNonQuery(sql.DeleteItem(clsItemToDelete));
        }
        /// <summary>
        /// check to see if item is on an invoice or not
        /// </summary>
        /// <param name="clsItemToCheck"></param>
        /// <returns></returns>
        public bool IsItemOnInvoice(clsItem clsItemToCheck)
        {
            //Check if item is on any invoice
            int iRowCount = 0;
            db.ExecuteSQLStatement(sql.GetInvoicesForItem(clsItemToCheck), ref iRowCount);
            return iRowCount > 0;
        }
    }
}
