using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using groupProject.Search;

namespace groupProject
{
    /// <summary>
    /// Initialized the search window
    /// </summary>
    public partial class wndSearch : Window
    {
        private readonly clsSearchLogic searchLogic = new clsSearchLogic();


        /// <summary>
        /// Initializes the window and loads the invoices.
        /// </summary>
        public wndSearch()
        {
            InitializeComponent();

            try
            {
                dgInvoices.ItemsSource = searchLogic.GetAllInvoices().DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Could not load invoices");
            }
        }
        /// <summary>
        /// Gets the identifier of the selected invoice.
        /// </summary>
        public int SelectedInvoiceID { get; private set; }

        /// <summary>
        /// For now closes the window, til I get further in the assignment
        /// </summary>
        private void btnSelect_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dgInvoices.SelectedItem is not System.Data.DataRowView row)
                {
                    MessageBox.Show("Please select an invoice.");
                    return;
                }

                SelectedInvoiceID = Convert.ToInt32(row["InvoiceNum"]);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /// <summary>
        /// Closes the Search Window
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
