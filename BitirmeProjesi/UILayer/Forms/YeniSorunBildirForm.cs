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
using DataAccessLayer.Entity;

namespace UILayer.Forms
{
    public partial class YeniSorunBildirForm : Form
    {

        private SupportTicketManager _ticketService = new SupportTicketManager();
        private User _currentUser;
        public YeniSorunBildirForm(User user)
        {
            InitializeComponent();
            _currentUser = user;
        }

        private void YeniSorunBildirForm_Load(object sender, EventArgs e)
        {
            this.Text = $"Destek Talebi Oluştur - Aktif Personel: {_currentUser.FirstName} {_currentUser.LastName}";

            LoadMyTickets();
        }

        private void LoadMyTickets()
        {
            try
            {
                var myTickets = _ticketService.GetTicketsByUserId(_currentUser.Id);

                var listData = myTickets.Select(t => new
                {
                    Id = t.Id,
                    Tarih = t.CreatedDate.ToString("dd.MM.yyyy HH:mm"),
                    Konu = t.Title,
                    HataTipi = t.IsAppIssue ? "Yazılım / Program Hatası" : "Donanım / Genel Sorun",
                    Durum = t.Status
                }).ToList();

                dgvMyTickets.DataSource = listData;

                // ID'yi gizleyelim
                if (dgvMyTickets.Columns["Id"] != null)
                {
                    dgvMyTickets.Columns["Id"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Talepleriniz yüklenirken bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSubmitTicket_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                MessageBox.Show("Lütfen konuyu ve sorunun detaylarını kısaca açıklayınız.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                SupportTicket newTicket = new SupportTicket
                {
                    ReportedByUserId = _currentUser.Id,
                    Title = txtTitle.Text.Trim(),
                    Description = txtDescription.Text.Trim(),
                    IsAppIssue = chkIsAppIssue.Checked,
                    Status = "Açık",
                    CreatedDate = DateTime.Now
                };

                _ticketService.AddTicket(newTicket);

                MessageBox.Show("Destek talebiniz başarıyla oluşturuldu ve ilgili birime iletildi.", "İşlem Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtTitle.Clear();
                txtDescription.Clear();
                chkIsAppIssue.Checked = false;
                LoadMyTickets();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Talep oluşturulurken bir hata meydana geldi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
