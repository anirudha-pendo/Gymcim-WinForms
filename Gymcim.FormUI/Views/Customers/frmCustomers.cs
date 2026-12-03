using Gymcim.Business.Abstract;
using Gymcim.Business.DependencyResolvers.Ninject;
using Gymcim.Business.Utilities;
using Gymcim.Entities.Concrete;
using Gymcim.FormUI.Utilities;
using Pendo.Desktop;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Gymcim.FormUI.Views.Customers
{
    public partial class frmCustomers : MetroFramework.Forms.MetroForm
    {
        ICustomerService customerService;
        List<Customer> customers;
        // Debounce for the customer_search_performed Track Event: it fires once typing stops
        private readonly Timer searchTrackTimer = new Timer { Interval = 1000 };
        private int pendingSearchQueryLength;
        private int pendingSearchResultsCount;
        public frmCustomers()
        {
            InitializeComponent();
            customerService = InstanceFactory.GetInstance<ICustomerService>();
            BlockUnauthorizedViews();
            searchTrackTimer.Tick += searchTrackTimer_Tick;
            FormClosed += frmCustomers_FormClosed;
        }
        private void BlockUnauthorizedViews()
        {
            btnAdd.Enabled = PermissionHelper.CheckPermission(Session.currentUser, PermissionHelper.addCustomer);
            dgvCustomers.Columns["Edit"].Visible = PermissionHelper.CheckPermission(Session.currentUser, PermissionHelper.editCustomer);
            dgvCustomers.Columns["Delete"].Visible = PermissionHelper.CheckPermission(Session.currentUser, PermissionHelper.editCustomer);
        }
        public void LoadCustomers(List<Customer> newList)
        {
            customers = newList;
            tbxCounter.Text = "Satır: " + customers.Count;
            dgvCustomers.Rows.Clear();
            
            foreach (var c in customers)
            {
                var index = dgvCustomers.Rows.Add();
                dgvCustomers.Rows[index].Cells["CustomerID"].Value = c.CustomerID;
                dgvCustomers.Rows[index].Cells["CustomerName"].Value = c.CustomerName;
                dgvCustomers.Rows[index].Cells["CustomerSurname"].Value = c.CustomerSurname;
                dgvCustomers.Rows[index].Cells["CustomerGsm"].Value = c.CustomerGsm;
                dgvCustomers.Rows[index].Cells["DaysLeft"].Value = c.DaysLeft;
                dgvCustomers.Rows[index].Cells["Duration"].Value = c.Duration;
                dgvCustomers.Rows[index].Cells["StarterDate"].Value = c.StarterDate.ToShortDateString();
                dgvCustomers.Rows[index].Cells["EndDate"].Value = c.EndDate.ToShortDateString();
            }
        }

        private void frmCustomers_Load(object sender, EventArgs e)
        {
            LoadCustomers(customerService.GetAll(Session.currentUser));
        }

        private void tbxSearch_TextChanged(object sender, EventArgs e)
        {
            LoadCustomers(customerService.SearchByName(tbxSearch.Text.Trim()));

            // Restart the debounce so the search is tracked once per finished query, not per keystroke
            searchTrackTimer.Stop();
            pendingSearchQueryLength = tbxSearch.Text.Trim().Length;
            pendingSearchResultsCount = customers.Count;
            if (pendingSearchQueryLength > 0)
                searchTrackTimer.Start();
        }

        private void searchTrackTimer_Tick(object sender, EventArgs e)
        {
            searchTrackTimer.Stop();
            TrackCustomerSearch();
        }

        // Track Event: finished customer search, with the query length and number of matches
        private void TrackCustomerSearch()
        {
            PendoSdk.Track("customer_search_performed", new Dictionary<string, object>
            {
                { "query_length", pendingSearchQueryLength },
                { "results_count", pendingSearchResultsCount }
            });
        }

        private void frmCustomers_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Send a search that finished right before the form closed
            if (searchTrackTimer.Enabled)
            {
                searchTrackTimer.Stop();
                TrackCustomerSearch();
            }
            searchTrackTimer.Dispose();
        }

        private void tbxHome_Click(object sender, EventArgs e)
        {
            NavigationTool.Open(this, new frmHome());
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            NavigationTool.OpenNewTab(new frmAddCustomer());
            LoadCustomers(customerService.GetAll(Session.currentUser));
        }

        private void dgvCustomers_CellClick(object sender, System.Windows.Forms.DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvCustomers.Columns["Show"].Index && e.RowIndex != -1)
            {
                NavigationTool.OpenNewTab(new frmCustomerDetail(customers[e.RowIndex]));
            }
            else if (e.ColumnIndex == dgvCustomers.Columns["Edit"].Index && e.RowIndex != -1)
            {
                NavigationTool.OpenNewTab(new frmEditCustomer(customers[e.RowIndex]));
                LoadCustomers(customerService.GetAll(Session.currentUser));
            }
            else if (e.ColumnIndex == dgvCustomers.Columns["Delete"].Index && e.RowIndex != -1)
            {
                Customer customer = customers[e.RowIndex];

                DialogResult dialogResult = MessageBox.Show(customer.CustomerName + " " + customer.CustomerSurname +
                    " adlı müşteriyi silmek istediğinizden emin misiniz?", "Müşteri Sil", MessageBoxButtons.YesNo);

                if (dialogResult == DialogResult.Yes)
                {
                    try
                    {
                        customerService.Delete(customer, Session.currentUser);
                        customers.Remove(customer);
                        LoadCustomers(customers);

                        // Track Event: customer removed after the confirmation was accepted
                        PendoSdk.Track("customer_deleted", new Dictionary<string, object>
                        {
                            { "success", true },
                            { "customer_id", customer.CustomerID },
                            { "days_left", customer.DaysLeft },
                            { "duration", customer.Duration },
                            { "remaining_customer_count", customers.Count }
                        });
                        MessageBox.Show("Müşteri başarıyla silindi!", "Başarılı!");
                    } catch (Exception ex)
                    {
                        // Track Event: customer delete blocked by dependencies or permissions
                        PendoSdk.Track("customer_deleted", new Dictionary<string, object>
                        {
                            { "success", false },
                            { "customer_id", customer.CustomerID },
                            { "error_type", ex.GetType().Name }
                        });
                        MessageBox.Show("Bağımlılıkları kontrol edin\n" + ex.Message, "Hata!");
                    
                    }
                }
            }
        }
    }
}