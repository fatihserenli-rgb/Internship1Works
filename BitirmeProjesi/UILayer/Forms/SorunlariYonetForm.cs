using DataAccessLayer.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Teknoroma.Business.Concrete;

namespace UILayer.Forms
{
    public partial class SorunlariYonetForm : Form
    {
        public SorunlariYonetForm()
        {
            InitializeComponent();
        }

        private SupportTicketManager _ticketService = new SupportTicketManager();
        private UserManager _userService = new UserManager();

        private int _selectedTicketId = 0;
        private void SorunlariYonetForm_Load(object sender, EventArgs e)
        {
            cmbStatusFilter.Items.AddRange(new string[] { "Tümü", "Açık", "İşlemde", "Çözüldü", "İptal Edildi" });
            cmbStatusFilter.SelectedIndex = 1;

            cmbUpdateStatus.Items.AddRange(new string[] { "Açık", "İşlemde", "Çözüldü", "İptal Edildi" });

            dgvTickets.CellFormatting += DgvTickets_CellFormatting;

            LoadTickets();
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            LoadTickets();
        }

        private void LoadTickets()
        {
            try
            {
                var allTickets = _ticketService.GetAllTickets();

                string selectedStatus = cmbStatusFilter.SelectedItem.ToString();
                if (selectedStatus != "Tümü")
                {
                    allTickets = allTickets.Where(t => t.Status == selectedStatus).ToList();
                }

                if (chkOnlyAppIssues.Checked)
                {
                    allTickets = allTickets.Where(t => t.IsAppIssue == true).ToList();
                }

                var allUsers = _userService.GetAllUsers();

                var gridData = (from t in allTickets
                                join u in allUsers on t.ReportedByUserId equals u.Id
                                orderby t.CreatedDate descending
                                select new
                                {
                                    Id = t.Id,
                                    Tarih = t.CreatedDate.ToString("dd.MM.yyyy HH:mm"),
                                    Bildiren = $"{u.FirstName} {u.LastName}",
                                    Konu = t.Title,
                                    Tip = t.IsAppIssue ? "Yazılım" : "Donanım/Diğer",
                                    Durum = t.Status
                                }).ToList();

                dgvTickets.DataSource = gridData;

                if (dgvTickets.Columns["Id"] != null) dgvTickets.Columns["Id"].Visible = false;

                dgvTickets.ReadOnly = true;
                dgvTickets.AllowUserToAddRows = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Talepler listelenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvTickets_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvTickets.Columns[e.ColumnIndex].Name == "Durum")
            {
                string durum = e.Value?.ToString();

                if (durum == "Açık")
                {
                    dgvTickets.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.MistyRose;
                }
                else if (durum == "İşlemde")
                {
                    dgvTickets.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightYellow;
                }
                else if (durum == "Çözüldü")
                {
                    dgvTickets.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightGreen;
                }
            }
        }

        private void dgvTickets_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                _selectedTicketId = Convert.ToInt32(dgvTickets.Rows[e.RowIndex].Cells["Id"].Value);

                SupportTicket selectedTicket = _ticketService.GetTicketById(_selectedTicketId);

                if (selectedTicket != null)
                {
                    txtReportedBy.Text = dgvTickets.Rows[e.RowIndex].Cells["Bildiren"].Value.ToString();
                    txtTicketTitle.Text = selectedTicket.Title;
                    txtTicketDescription.Text = selectedTicket.Description;

                    cmbUpdateStatus.SelectedItem = selectedTicket.Status;
                }
            }
        }

        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (_selectedTicketId == 0)
            {
                MessageBox.Show("Lütfen işlem yapmak için listeden bir talep seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SupportTicket ticketToUpdate = _ticketService.GetTicketById(_selectedTicketId);

                if (ticketToUpdate != null)
                {
                    string yeniDurum = cmbUpdateStatus.SelectedItem.ToString();
                    ticketToUpdate.Status = yeniDurum;

                    _ticketService.UpdateTicket(ticketToUpdate);

                    MessageBox.Show($"Destek talebinin durumu '{yeniDurum}' olarak güncellendi.", "İşlem Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtReportedBy.Clear();
                    txtTicketTitle.Clear();
                    txtTicketDescription.Clear();
                    _selectedTicketId = 0;

                    LoadTickets();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Durum güncellenirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
