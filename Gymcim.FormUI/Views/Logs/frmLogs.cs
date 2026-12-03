using Gymcim.Business.Concrete;
using Gymcim.Entities.Concrete;
using Gymcim.FormUI.Utilities;
using Pendo.Desktop;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Gymcim.FormUI.Views.Logs
{
    public partial class frmLogs : MetroFramework.Forms.MetroForm
    {
        List<Log> logs;
        // Debounce for the event_logs_filtered Track Event on message search: it fires once typing stops
        private readonly Timer searchTrackTimer = new Timer { Interval = 1000 };
        private int pendingSearchQueryLength;
        private int pendingSearchResultsCount;

        public frmLogs()
        {
            InitializeComponent();
            searchTrackTimer.Tick += searchTrackTimer_Tick;
            FormClosed += frmLogs_FormClosed;
        }
        private void LoadLogEvents()
        {
            cbxEvents.Items.Clear();
            cbxEvents.Items.Add("Tümü");
            LogManager.GetEvents().ForEach(e => cbxEvents.Items.Add(e));
        }

        private void LoadLogs(List<Log> newLogs)
        {
            logs = newLogs;
            tbxCounter.Text = "Satır: " + logs.Count;
            lvLogs.Items.Clear();

            foreach (Log log in logs) {

                ListViewItem item = new ListViewItem(Convert.ToString(log.LogID));
                item.SubItems.Add(log.LogMessage);
                item.SubItems.Add(log.LogDate.ToString());
                item.SubItems.Add(log.LogEvent);
                lvLogs.Items.Add(item);
            }
            lvLogs.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
            
        }

        private void frmLogs_Load(object sender, EventArgs e)
        {
            LoadLogs(LogManager.GetAll(Session.currentUser));
            LoadLogEvents();
        }

        private void tbxSearch_TextChanged(object sender, EventArgs e)
        {
            LoadLogs(LogManager.SearchByMessage(tbxSearch.Text.Trim(), Session.currentUser));

            // Restart the debounce so the search is tracked once per finished query, not per keystroke
            searchTrackTimer.Stop();
            pendingSearchQueryLength = tbxSearch.Text.Trim().Length;
            pendingSearchResultsCount = logs.Count;
            if (pendingSearchQueryLength > 0)
                searchTrackTimer.Start();
        }

        private void searchTrackTimer_Tick(object sender, EventArgs e)
        {
            searchTrackTimer.Stop();
            TrackLogSearch();
        }

        // Track Event: finished log message search, with the query length and number of matches
        private void TrackLogSearch()
        {
            PendoSdk.Track("event_logs_filtered", new Dictionary<string, object>
            {
                { "filter_type", "message_search" },
                { "query_length", pendingSearchQueryLength },
                { "results_count", pendingSearchResultsCount }
            });
        }

        private void frmLogs_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Send a search that finished right before the form closed
            if (searchTrackTimer.Enabled)
            {
                searchTrackTimer.Stop();
                TrackLogSearch();
            }
            searchTrackTimer.Dispose();
        }

        private void tbxHome_Click(object sender, EventArgs e)
        {
            NavigationTool.Open(this, new frmHome());
        }

        private void cbxEvents_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbxEvents.Text != "Tümü")
            {
                LoadLogs(LogManager.GetByEvent(cbxEvents.Text, Session.currentUser));

                // Track Event: log list filtered by the picked event type
                PendoSdk.Track("event_logs_filtered", new Dictionary<string, object>
                {
                    { "filter_type", "event_type" },
                    { "log_event", cbxEvents.Text },
                    { "results_count", logs.Count }
                });
            }
            else
            {
                LoadLogs(LogManager.GetAll(Session.currentUser));
            }

        }
    }
}
