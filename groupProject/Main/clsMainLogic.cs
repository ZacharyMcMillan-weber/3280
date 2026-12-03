using System.Data;
using System.Reflection;
using groupProject.Common;

namespace groupProject.Main
{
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
        public List<clsItems> GetAllItems()
        {
            try
            {
                List<clsItems> lstItems = new List<clsItems>();
                int iRowCount = 0;
                DataSet ds = db.ExecuteSQLStatement(sql.SelectAllItems(), ref iRowCount);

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
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod()!.DeclaringType!.Name + "." + MethodInfo.GetCurrentMethod()!.Name + " -> " + ex.Message);
            }
        }
    }
}
