using DataAccessLayer.Entity;
using DataAccessLayer.Repositories;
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
    public partial class PersonelYonetimiForm : Form
    {
        public PersonelYonetimiForm()
        {
            InitializeComponent();
        }

        private UserManager _userService = new UserManager();
        private Repository<Role> _roleService = new Repository<Role>();

        private int _selectedUserId = 0;
        private void PersonelYonetimiForm_Load(object sender, EventArgs e)
        {
            groupBox2.Visible = false;

            LoadRolesToComboBoxes();
            LoadUsers();
        }

        private void LoadRolesToComboBoxes()
        {
            var roles = _roleService.GetAll();

            cmbRole.DataSource = roles.ToList();
            cmbRole.DisplayMember = "RoleName";
            cmbRole.ValueMember = "Id";

            cmbSelectedRole.DataSource = roles.ToList();
            cmbSelectedRole.DisplayMember = "RoleName";
            cmbSelectedRole.ValueMember = "Id";
        }

        private void LoadUsers()
        {
            Repository<User> userrep = new Repository<User>();

            var users = userrep.GetAll();
            var roles = _roleService.GetAll();

            var listData = (from u in users
                            join r in roles on u.RoleId equals r.Id
                            select new
                            {
                                Id = u.Id,
                                Ad = u.FirstName,
                                Soyad = u.LastName,
                                KullaniciAdi = u.Username,
                                Sifre = u.PasswordHash,
                                Rol = r.RoleName,
                                RolId = u.RoleId,
                                Durum = u.IsActive ? "Aktif" : "Pasif",
                                IsActive = u.IsActive
                            }).ToList();

            dgvUsers.DataSource = listData;

            if (dgvUsers.Columns["Id"] != null) dgvUsers.Columns["Id"].Visible = false;
            if (dgvUsers.Columns["Sifre"] != null) dgvUsers.Columns["Sifre"].Visible = false;
            if (dgvUsers.Columns["RolId"] != null) dgvUsers.Columns["RolId"].Visible = false;
            if (dgvUsers.Columns["IsActive"] != null) dgvUsers.Columns["IsActive"].Visible = false;

            dgvUsers.ReadOnly = true;
            dgvUsers.AllowUserToAddRows = false;
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtUserName.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Lütfen Ad, Kullanıcı Adı ve Şifre alanlarını doldurunuz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                User newUser = new User
                {
                    FirstName = txtFirstName.Text.Trim(),
                    LastName = txtLastName.Text.Trim(),
                    Username = txtUserName.Text.Trim(),
                    PasswordHash = txtPassword.Text,
                    RoleId = Convert.ToInt32(cmbRole.SelectedValue),
                    IsActive = true
                };

                _userService.AddUser(newUser);

                MessageBox.Show("Yeni personel sisteme eklendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtFirstName.Clear();
                txtLastName.Clear();
                txtUserName.Clear();
                txtPassword.Clear();
                LoadUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme sırasında hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null) return;

            _selectedUserId = Convert.ToInt32(dgvUsers.CurrentRow.Cells["Id"].Value);

            txtSelectedFirstName.Text = dgvUsers.CurrentRow.Cells["Ad"].Value.ToString();
            txtSelectedLastName.Text = dgvUsers.CurrentRow.Cells["Soyad"].Value?.ToString();
            txtSelectedUserName.Text = dgvUsers.CurrentRow.Cells["KullaniciAdi"].Value.ToString();
            txtSelectedPassword.Text = dgvUsers.CurrentRow.Cells["Sifre"].Value.ToString();

            cmbSelectedRole.SelectedValue = Convert.ToInt32(dgvUsers.CurrentRow.Cells["RolId"].Value);
            chkIsActive.Checked = Convert.ToBoolean(dgvUsers.CurrentRow.Cells["IsActive"].Value);

            groupBox2.Visible = true;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectedUserId == 0) return;

            try
            {
                User userToUpdate = _userService.GetUserById(_selectedUserId);

                if (userToUpdate != null)
                {
                    userToUpdate.FirstName = txtSelectedFirstName.Text.Trim();
                    userToUpdate.LastName = txtSelectedLastName.Text.Trim();
                    userToUpdate.Username = txtSelectedUserName.Text.Trim();
                    userToUpdate.PasswordHash = txtSelectedPassword.Text;
                    userToUpdate.RoleId = Convert.ToInt32(cmbSelectedRole.SelectedValue);
                    userToUpdate.IsActive = chkIsActive.Checked;

                    _userService.UpdateUser(userToUpdate);

                    MessageBox.Show("Personel bilgileri başarıyla güncellendi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    groupBox2.Visible = false;
                    _selectedUserId = 0;
                    LoadUsers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Güncelleme hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            groupBox2.Visible = false;
            _selectedUserId = 0;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null) return;

            _selectedUserId = Convert.ToInt32(dgvUsers.CurrentRow.Cells["Id"].Value);
            string adSoyad = $"{dgvUsers.CurrentRow.Cells["Ad"].Value} {dgvUsers.CurrentRow.Cells["Soyad"].Value}";

            DialogResult dialog = MessageBox.Show($"'{adSoyad}' isimli personeli sistemden kalıcı olarak silmek yerine PASİFE ALMAK (Sisteme girişini engellemek) istiyor musunuz?\n\nBu işlem, geçmiş satış raporlarının bozulmaması için güvenli yöntemdir.",
                                                  "Güvenli Silme (Pasife Alma) Onayı",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);

            if (dialog == DialogResult.Yes)
            {
                try
                {
                    User userToSoftDelete = _userService.GetUserById(_selectedUserId);
                    userToSoftDelete.IsActive = false;

                    _userService.UpdateUser(userToSoftDelete);

                    MessageBox.Show("Personel başarıyla pasife alındı ve yetkileri donduruldu.", "İşlem Tamam", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    if (groupBox2.Visible)
                    {
                        groupBox2.Visible = false;
                    }

                    _selectedUserId = 0;
                    LoadUsers();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("İşlem sırasında hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
