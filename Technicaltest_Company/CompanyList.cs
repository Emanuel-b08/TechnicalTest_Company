using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Technicaltest_Company
{
    public class FormCompanyList : Form
    {
        private DataGridView dgv;
        private TextBox txtFilter;
        private Button btnAdd, btnEdit, btnDelete;
        private BindingSource bs = new BindingSource();

        public FormCompanyList()
        {
            Text = "Listado de Empresas";
            Width = 1000;
            Height = 600;

            InitializeComponents();
            Load += FormCompanyList_Load;
        }

        private void InitializeComponents()
        {
            var topPanel = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8) };

            txtFilter = new TextBox { Width = 300, PlaceholderText = "Filtrar por nombre..." };
            txtFilter.TextChanged += (s, e) => LoadCompanies(txtFilter.Text.Trim());

            btnAdd = new Button { Text = "Añadir" };
            btnAdd.Click += (s, e) => {
                var editor = new FormCompanyEditor(null);
                if (editor.ShowDialog() == DialogResult.OK) LoadCompanies(txtFilter.Text.Trim());
            };

            btnEdit = new Button { Text = "Editar" };
            btnEdit.Click += (s, e) => EditSelected();

            btnDelete = new Button { Text = "Eliminar" };
            btnDelete.Click += (s, e) => DeleteSelected();

            topPanel.Controls.Add(new Label { Text = "Filtro:", AutoSize = true });
            topPanel.Controls.Add(txtFilter);
            topPanel.Controls.Add(btnAdd);
            topPanel.Controls.Add(btnEdit);
            topPanel.Controls.Add(btnDelete);

            dgv = new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = true };
            dgv.DoubleClick += (s, e) => EditSelected();

            Controls.Add(dgv);
            Controls.Add(topPanel);
        }

        private void FormCompanyList_Load(object sender, EventArgs e) => LoadCompanies();

        private void LoadCompanies(string filter = "")
        {
            using var db = new CompanyContext();
            var query = db.Empresas.AsQueryable();
            if (!string.IsNullOrWhiteSpace(filter))
                query = query.Where(x => x.Nombre.Contains(filter));

            bs.DataSource = query.OrderBy(x => x.Nombre).ToList();
            dgv.DataSource = bs;

            if (dgv.Columns["EmpresaID"] != null) dgv.Columns["EmpresaID"].Visible = false;
            if (dgv.Columns["CreatedAt"] != null) dgv.Columns["CreatedAt"].DefaultCellStyle.Format = "g";
            if (dgv.Columns["UpdatedAt"] != null) dgv.Columns["UpdatedAt"].DefaultCellStyle.Format = "g";
        }

        private void EditSelected()
        {
            if (dgv.SelectedRows.Count != 1)
            {
                MessageBox.Show("Seleccione exactamente una fila.", "Aviso");
                return;
            }

            var empresa = dgv.SelectedRows[0].DataBoundItem as Empresa;
            var editor = new FormCompanyEditor(empresa);
            if (editor.ShowDialog() == DialogResult.OK)
                LoadCompanies(txtFilter.Text.Trim());
        }

        private void DeleteSelected()
        {
            if (dgv.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione al menos una fila.", "Aviso");
                return;
            }

            var confirm = MessageBox.Show($"¿Eliminar {dgv.SelectedRows.Count} empresa(s)?", "Confirmar", MessageBoxButtons.YesNo);
            if (confirm != DialogResult.Yes) return;

            var ids = dgv.SelectedRows.Cast<DataGridViewRow>()
                .Select(r => ((Empresa)r.DataBoundItem).EmpresaID)
                .ToList();

            using var db = new CompanyContext();
            var items = db.Empresas.Where(x => ids.Contains(x.EmpresaID)).ToList();
            db.Empresas.RemoveRange(items);
            db.SaveChanges();

            LoadCompanies(txtFilter.Text.Trim());
        }
    }
}
