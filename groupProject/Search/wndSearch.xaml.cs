using groupProject.Search;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace groupProject
{
    /// <summary>
    /// Initialized the search window
    /// </summary>
    public partial class wndSearch : Window
    {
        /// <summary>
        /// Loads invoices and applies the search filters
        /// </summary>
        private readonly clsSearchLogic searchLogic = new clsSearchLogic();

        /// <summary>
        /// Pauses filtering while the dropdown selections are being cleared.
        /// </summary>
        private bool clearingFilters;

        /// <summary>
        /// Gets the invoice number selected for the Main Window.
        /// </summary>
        public int SelectedInvoiceNumber { get; private set; }

        /// <summary>
        /// Initializes the window and loads the invoices
        /// </summary>
        public wndSearch()
        {
            try
            {
                InitializeComponent();

                dgInvoices.ItemsSource = searchLogic.GetAllInvoices().DefaultView;
                cboInvoiceNumber.ItemsSource = searchLogic.GetInvoiceNumbers().DefaultView;
                cboInvoiceDate.ItemsSource = searchLogic.GetInvoiceDates().DefaultView;
                cboTotalCost.ItemsSource = searchLogic.GetInvoiceTotals().DefaultView;

                cboInvoiceNumber.SelectionChanged += Filters_Changed;
                cboInvoiceDate.SelectionChanged += Filters_Changed;
                cboTotalCost.SelectionChanged += Filters_Changed;
                btnClear.Click += btnClear_Click;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message, "Could not load invoice search");
            }
        }

        /// <summary>
        /// Updates the grid using all of the currently selected filters
        /// </summary>
        private void Filters_Changed(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (clearingFilters)
                {
                    return;
                }

                int? invoiceNumber = null;
                DateTime? invoiceDate = null;
                decimal? totalCost = null;

                if (cboInvoiceNumber.SelectedValue != null &&
                    cboInvoiceNumber.SelectedValue != DBNull.Value)
                {
                    invoiceNumber = Convert.ToInt32(cboInvoiceNumber.SelectedValue);
                }

                if (cboInvoiceDate.SelectedValue != null &&
                    cboInvoiceDate.SelectedValue != DBNull.Value)
                {
                    invoiceDate = Convert.ToDateTime(cboInvoiceDate.SelectedValue);
                }

                if (cboTotalCost.SelectedValue != null &&
                    cboTotalCost.SelectedValue != DBNull.Value)
                {
                    totalCost = Convert.ToDecimal(cboTotalCost.SelectedValue);
                }

                dgInvoices.ItemsSource = searchLogic
                    .GetMatchingInvoices(invoiceNumber, invoiceDate, totalCost).DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message, "Could not filter invoices");
            }
        }

        /// <summary>
        /// Clears the filters and restores the invoice list
        /// </summary>
        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                clearingFilters = true;

                cboInvoiceNumber.SelectedIndex = -1;
                cboInvoiceDate.SelectedIndex = -1;
                cboTotalCost.SelectedIndex = -1;

                dgInvoices.ItemsSource = searchLogic.GetAllInvoices().DefaultView;
                dgInvoices.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message, "Could not clear the search");
            }
            finally
            {
                clearingFilters = false;
            }
        }


        /// <summary>
        /// Returns the invoice number selected in the grid
        /// </summary>
        private void btnSelect_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                DataRowView selectedInvoice = dgInvoices.SelectedItem as DataRowView;

                if (selectedInvoice == null)
                {
                    MessageBox.Show("Select an invoice from the list first.", "Search Invoices");
                    return;
                }

                SelectedInvoiceNumber = Convert.ToInt32(selectedInvoice["InvoiceNum"]);
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message, "Could not select the invoice");
            }
        }

        /// <summary>
        /// Closes the Search Window
        /// </summary>
        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.GetBaseException().Message, "Could not close invoice search");
            }
        }
    }
}
