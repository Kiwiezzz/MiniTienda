using MiniTienda.Controllers;
using MiniTienda.Enums;
using MiniTienda.Models;
using MiniTienda.Utilities;
using System;
using System.Windows.Forms;

namespace MiniTienda.Components
{
    public partial class ConfiguracionUC : UserControl
    {
        readonly SessionState session = SessionState.Instance;
        readonly CompanyManager companyManager = CompanyManager.Instance;
        Company companyAux;

        public ConfiguracionUC()
        {
            InitializeComponent();
            txt_Address.Enabled = false;
            txt_Name.Enabled = false;
            txt_Rif.Enabled = false;

            btn_Edit1.BringToFront();
            btn_Edit2.BringToFront();
            btn_Edit3.BringToFront();

            companyAux = companyManager.GetCompany();
            RefreshFields();

            companyManager.OnCompanyChanged += RefreshFields;
            Disposed += (_, _) => companyManager.OnCompanyChanged -= RefreshFields;

            bool isAdmin = session.CurrentUser?.Role == UserRole.admin;
            btn_Edit1.Visible = isAdmin;
            btn_Save1.Visible = isAdmin;
            btn_Edit2.Visible = isAdmin;
            btn_Save2.Visible = isAdmin;
            btn_Edit3.Visible = isAdmin;
            btn_Save3.Visible = isAdmin;
        }

        private void RefreshFields()
        {
            if (IsDisposed || Disposing) return;
            var current = companyManager.GetCompany();
            companyAux = new Company(current.Name, current.Rif, current.Address);
            txt_Name.Text = companyAux.Name;
            txt_Rif.Text = companyAux.Rif;
            txt_Address.Text = companyAux.Address;
        }

        private void btn_Edit1_Click(object? sender, EventArgs e)
        {
            if (session.CurrentUser?.Role == UserRole.admin)
            {
                txt_Name.Enabled = true;
                btn_Save1.BringToFront();
                txt_Name.Focus();
            }
        }

        private void btn_Save1_Click(object? sender, EventArgs e)
        {
            string name = txt_Name.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("El nombre de la empresa no puede estar vacío.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            companyAux.Name = name;
            companyManager.EditCompany(new Company(companyAux.Name, companyAux.Rif, companyAux.Address));
            txt_Name.Enabled = false;
            btn_Edit1.BringToFront();
        }

        private void btn_Edit2_Click(object? sender, EventArgs e)
        {
            if (session.CurrentUser?.Role == UserRole.admin)
            {
                txt_Rif.Enabled = true;
                btn_Save2.BringToFront();
                txt_Rif.Focus();
            }
        }

        private void btn_Save2_Click(object? sender, EventArgs e)
        {
            string rif = txt_Rif.Text.Trim().ToUpperInvariant();
            if (!TextBoxVerify.IsValidCedulaOrRif(rif))
            {
                MessageBox.Show("Ingrese un RIF válido (ej. J123456789).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            companyAux.Rif = rif;
            companyManager.EditCompany(new Company(companyAux.Name, companyAux.Rif, companyAux.Address));
            txt_Rif.Enabled = false;
            btn_Edit2.BringToFront();
        }

        private void btn_Edit3_Click(object? sender, EventArgs e)
        {
            if (session.CurrentUser?.Role == UserRole.admin)
            {
                txt_Address.Enabled = true;
                btn_Save3.BringToFront();
                txt_Address.Focus();
            }
        }

        private void btn_Save3_Click(object? sender, EventArgs e)
        {
            string address = txt_Address.Text.Trim();
            if (string.IsNullOrWhiteSpace(address))
            {
                MessageBox.Show("La dirección de la empresa no puede estar vacía.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            companyAux.Address = address;
            companyManager.EditCompany(new Company(companyAux.Name, companyAux.Rif, companyAux.Address));
            txt_Address.Enabled = false;
            btn_Edit3.BringToFront();
        }
    }
}
