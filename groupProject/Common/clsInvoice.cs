using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using groupProject.Common;

namespace groupProject.Common
{
    /// <summary>
    /// Represents an invoice with a number, date, and collection of items.
    /// </summary>
    internal class clsInvoice
    {
        /// <summary>
        /// Gets or sets the invoice number.
        /// </summary>
        public int? InvoiceNum { get; set; }
        /// <summary>
        /// Gets or sets the invoice date.
        /// </summary>
        public DateTime? InvoiceDate { get; set; }
        /// <summary>
        /// Gets or sets the collection of items.
        /// </summary>
        public ObservableCollection<clsItem> LineItems { get; set; } = new ObservableCollection<clsItem>();
    }
}
