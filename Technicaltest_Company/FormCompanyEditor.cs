using System;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace Technicaltest_Company
{
    public class FormCompanyEditor : Form
    {
        private Empresa current;
        private TextBox txtNombre, txtCodigo, txtDireccion, txtTelefono, txtCiudad, txtDepartamento, txtPais;
        private Label lblTitle;
        private Button btnSave, btnCancel;

        public FormCompanyEditor(Empresa empresa)
        {
            current = empresa ?? new Empresa();
            InitializeComponents();

            if (empresa != null && empresa.EmpresaID != 0)
            {
                lblTitle.Text = "Editando Empresa";
                txtNombre.Text = current.Nombre;
                txtCodigo.Text = current.Codigo.ToString();
                txtDireccion.Text = current.Direccion;
                txtTelefono.Text = current.Telefono;
                txtCiudad.Text = current.Ciudad;
                txtDepartamento.Text = current.Departamento;
                txtPais.Text = current.Pais;
            }
            else
            {
                lblTitle.Text = "Creando nueva Empresa";
            }
        }

        private void InitializeComponents()
        {
            Width = 600; Height = 450;
            StartPosition = FormStartPosition.CenterParent;

            lblTitle = new Label { Left = 10, Top = 10, Width = 560, Height = 24 };
            Controls.Add(lblTitle);

            int y = 44;
            void AddField(string label, out TextBox tb)
            {
                var lbl = new Label { Left = 10, Top = y + 3, Width = 120, Text = label };
                tb = new TextBox { Left = 140, Top = y, Width = 420 };
                Controls.Add(lbl); Controls.Add(tb);
                y += 36;
            }

            AddField("Nombre *", out txtNombre);
            AddField("Código *", out txtCodigo);
            AddField("Dirección", out txtDireccion);
            AddField("Teléfono", out txtTelefono);
            AddField("Ciudad", out txtCiudad);
            AddField("Departamento", out txtDepartamento);
            AddField("País", out txtPais);

            btnSave = new Button { Text = "Guardar", Left = 340, Top = y + 10, Width = 100 };
            btnSave.Click += BtnSave_Click;
            btnCancel = new Button { Text = "Cancelar", Left = 460, Top = y + 10, Width = 100 };
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            Controls.Add(btnSave); Controls.Add(btnCancel);
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre es obligatorio."); return;
            }
            if (!int.TryParse(txtCodigo.Text, out int codigo))
            {
                MessageBox.Show("El código debe ser número."); return;
            }

            current.Nombre = txtNombre.Text.Trim();
            current.Codigo = codigo;
            current.Direccion = txtDireccion.Text.Trim();
            current.Telefono = txtTelefono.Text.Trim();
            current.Ciudad = txtCiudad.Text.Trim();
            current.Departamento = txtDepartamento.Text.Trim();
            current.Pais = txtPais.Text.Trim();

            using var db = new CompanyContext();
            if (current.EmpresaID == 0)
                db.Empresas.Add(current);
            else
                db.Entry(current).State = EntityState.Modified;

            db.SaveChanges();
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
