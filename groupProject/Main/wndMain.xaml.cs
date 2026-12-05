using groupProject.Main;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using groupProject.Common;

namespace groupProject
{
    /// <summary>
    /// The main application window.
    /// </summary>
    public partial class wndMain : Window
    {

        /// <summary>
        /// Provides access to the main application logic.
        /// </summary>
        private readonly clsMainLogic logic = new clsMainLogic();

        /// <summary>
        /// Stores the current invoice.
        /// </summary>
        private clsInvoice? currentInvoice;

        /// <summary>
        /// Initializes a new instance of the <see cref="wndMain"/> class.
        /// </summary>
        /// <remarks>Initializes the window components and loads the available items.</remarks>
        public wndMain()
        {
            try
            {
                InitializeComponent();
                LoadItems();
                SetEditing(false);
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod()!.DeclaringType!.Name, MethodInfo.GetCurrentMethod()!.Name, ex.Message);
            }
        }


        /// <summary>
        /// Displays an error message.
        /// </summary>
        /// <param name="clsName">The class name.</param>
        /// <param name="methodName">The method name.</param>
        /// <param name="message">The error message.</param>
        private void HandleError(string clsName, string methodName, string message)
        {
            try
            {

                MessageBox.Show(clsName + "." + methodName + " -> " + message);
            }
            catch (Exception ex)
            {
                System.IO.File.AppendAllText("log.txt", Environment.NewLine + "HandleError Exception: " + ex.Message);
            }
        }

        /// <summary>
        /// Loads all items into the item selection control.
        /// </summary>
        private void LoadItems()
        {
            try
            {
                cbItems.ItemsSource = logic.GetAllItems();
            }
            catch (Exception ex)
            {
                throw new Exception(MethodInfo.GetCurrentMethod()!.DeclaringType!.Name + "." + MethodInfo.GetCurrentMethod()!.Name + " -> " + ex.Message);
            }
        }

        /// <summary>
        /// Enables or disables invoice editing controls based on the specified state.
        /// </summary>
        /// <remarks>The Edit button is enabled only when editing is disabled and an invoice is
        /// selected.</remarks>
        /// <param name="bEditing">true to enable editing controls; false to disable them.</param>
        private void SetEditing(bool bEditing)
        {
            try
            {
                // Enable or disable controls based on the editing state
                dpInvoiceDate.IsEnabled = bEditing;
                cbItems.IsEnabled = bEditing;
                btnAddItem.IsEnabled = bEditing;
                btnDeleteItem.IsEnabled = bEditing;
                btnSave.IsEnabled = bEditing;
                btnEdit.IsEnabled = !bEditing && currentInvoice != null; // Disable Edit button when editing
                mnuEdit.IsEnabled = !bEditing; // Disable Edit menu when editing

            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod()!.DeclaringType!.Name, MethodInfo.GetCurrentMethod()!.Name, ex.Message);
            }
        }

        /// <summary>
        /// Displays the current invoice details, line items, and total in the user interface.
        /// </summary>
        private void DisplayInvoice()
        {
            try
            {
                // Display the current invoice details in the UI controls
                if (currentInvoice == null)
                {
                    return;
                }

                lblInvoiceNumber.Content = currentInvoice.InvoiceNum?.ToString() ?? "TBD";
                dpInvoiceDate.SelectedDate = currentInvoice.InvoiceDate;
                cbItems.SelectedItem = null; // Clear the selected item
                dgLineItems.ItemsSource = currentInvoice.LineItems;
                UpdateTotal();
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod()!.DeclaringType!.Name, MethodInfo.GetCurrentMethod()!.Name, ex.Message);
            }
        }

        /// <summary>
        /// Updates the displayed invoice total.
        /// </summary>
        private void UpdateTotal()
        {
            try
            {
                txtTotal.Text = currentInvoice == null ? "" : logic.GetTotal(currentInvoice).ToString("C");
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod()!.DeclaringType!.Name, MethodInfo.GetCurrentMethod()!.Name, ex.Message);
            }
        }

        /// <summary>
        /// Opens the Items window so the user can update the item definitions table.
        /// </summary>
        private void mnuEdit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Items.wndItems itemsWindow = new Items.wndItems();

                Hide();
                itemsWindow.ShowDialog();

                if (itemsWindow.HasItemsBeenChanged)
                {
                    LoadItems();

                    if (currentInvoice?.InvoiceNum != null)
                    {
                        currentInvoice = logic.LoadInvoice(currentInvoice.InvoiceNum.Value);
                        DisplayInvoice();
                    }
                }

            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod()!.DeclaringType!.Name, MethodInfo.GetCurrentMethod()!.Name, ex.Message);
            }
            finally
            {
                Show();
            }
        }

        /// <summary>
        /// Opens the Search window so the user can find an existing invoice.
        /// </summary>
        private void mnuSearch_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                wndSearch searchWindow = new wndSearch();

                Hide();
                searchWindow.ShowDialog();

                if (searchWindow.SelectedInvoiceID != 0)
                {
                    currentInvoice = logic.LoadInvoice(searchWindow.SelectedInvoiceID);
                    DisplayInvoice();
                    SetEditing(false);
                }
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod()!.DeclaringType!.Name, MethodInfo.GetCurrentMethod()!.Name, ex.Message);
            }
            finally
            {
                Show();
            }
        }

        /// <summary>
        /// Resets the invoice form for a new invoice.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event data.</param>
        private void btnNew_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                currentInvoice = new clsInvoice();
                DisplayInvoice();
                SetEditing(true);
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod()!.DeclaringType!.Name, MethodInfo.GetCurrentMethod()!.Name, ex.Message);
            }
        }

        /// <summary>
        /// Enables editing for the current invoice.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event data.</param>
        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (currentInvoice != null)
                {
                    SetEditing(true);
                }

            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod()!.DeclaringType!.Name, MethodInfo.GetCurrentMethod()!.Name, ex.Message);
            }
        }

        /// <summary>
        /// Saves the current invoice after validating its date and line items.
        /// </summary>
        /// <remarks>Displays a message when the invoice date is missing or the invoice contains no line
        /// items. Handles errors that occur during the save operation.</remarks>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event data.</param>
        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (currentInvoice == null)
                {
                    MessageBox.Show("Please create a new invoice first.");
                    return;
                }
                if (dpInvoiceDate.SelectedDate == null)
                {
                    MessageBox.Show("Please select a date for the invoice.");
                    return;
                }
                if (currentInvoice.LineItems.Count == 0)
                {
                    MessageBox.Show("Please add at least one item to the invoice.");
                    return;
                }

                currentInvoice.InvoiceDate = dpInvoiceDate.SelectedDate;
                logic.SaveInvoice(currentInvoice);
                DisplayInvoice();
                SetEditing(false);
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod()!.DeclaringType!.Name, MethodInfo.GetCurrentMethod()!.Name, ex.Message);
            }
        }

        /// <summary>
        /// Adds the selected item to the current invoice and updates the invoice total.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event data.</param>
        private void btnAddItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (currentInvoice == null)
                {
                    MessageBox.Show("Please create a new invoice first.");
                    return;
                }

                if (cbItems.SelectedItem is not clsItem selectedItem)
                {
                    MessageBox.Show("Please select an item to add.");
                    return;
                }
                logic.AddInvoiceItem(currentInvoice, selectedItem);
                UpdateTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while adding the item: " + ex.Message);
            }
        }

        /// <summary>
        /// Deletes the selected invoice line item and updates the invoice total.
        /// </summary>
        /// <remarks>Displays a message if no invoice line item is selected.</remarks>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event data.</param>
        private void btnDeleteItem_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (currentInvoice == null || dgLineItems.SelectedItem is not clsItem selectedItem)
                {
                    MessageBox.Show("Please select a line item to delete.");
                    return;
                }

                logic.RemoveInvoiceItem(currentInvoice, selectedItem);
                UpdateTotal();
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod()!.DeclaringType!.Name, MethodInfo.GetCurrentMethod()!.Name, ex.Message);
            }
        }

        /// <summary>
        /// Updates the cost display when the selected item changes.
        /// </summary>
        /// <param name="sender">The source of the selection change event.</param>
        /// <param name="e">The event data for the selection change.</param>
        private void cbItems_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            try
            {
                if (cbItems.SelectedItem is clsItem selectedItem)
                {
                    txtCost.Text = selectedItem.Cost.ToString("C");
                }
                else
                {
                    txtCost.Clear();
                }
            }
            catch (Exception ex)
            {
                HandleError(MethodInfo.GetCurrentMethod()!.DeclaringType!.Name, MethodInfo.GetCurrentMethod()!.Name, ex.Message);
            }
        }
    }
}
