using System;
using System.Windows.Forms;
using LibraryDrivers;

namespace DriverApp
{
    public partial class MainForm : Form
    {
        private DriverManager manager = new DriverManager();
        public MainForm()
        {
            InitializeComponent();
            dgvDrivers.AutoGenerateColumns = true;
            // dgvDrivers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // dgvDrivers.MultiSelect = false;
            // dgvDrivers.ReadOnly = true;
            // dgvDrivers.AllowUserToAddRows = false;
        }
        private void RefreshDrivers()
        {
            dgvDrivers.DataSource = null;
            dgvDrivers.DataSource = manager.GetAllDrivers();

            dgvDrivers.Columns["Id"].Visible = false;
            dgvDrivers.Columns["Fio"].HeaderText = "ФИО водителя";
            dgvDrivers.Columns["Phone"].HeaderText = "Номер телефона";
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvDrivers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите водителя!");
                return;
            }

            Driver driver = (Driver)dgvDrivers.SelectedRows[0].DataBoundItem;
            bool result = manager.RemoveDriver(driver.Id);

            if (result)
            {
                RefreshDrivers();
                MessageBox.Show("Водитель удалён!");
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                manager.AddDriver(txtFio.Text, txtPhone.Text);
                RefreshDrivers();

                txtFio.Clear();
                txtPhone.Clear();

                MessageBox.Show("Водитель добавлен!");
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            // проверка выбран ли водитель
            if (dgvDrivers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите водителя для изменения!");
                return;
            }
            Driver driver = (Driver)dgvDrivers.SelectedRows[0].DataBoundItem;

            try
            {
                // получение выбранного водителя
                bool result = manager.UpdateDriver( driver.Id, txtFio.Text, txtPhone.Text);

                if (result)
                {
                    RefreshDrivers();

                    txtFio.Clear();
                    txtPhone.Clear();

                    MessageBox.Show("Данные водителя изменены!");
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
