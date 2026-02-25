using System.Data;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace ArchivosJson
{
    public partial class Form1 : Form
    {
        private DataTable _dataTable;
        private string _currentFilePath = "";

        public Form1()
        {
            InitializeComponent();
            _dataTable = new DataTable();
            // No asignamos el DataSource aquí para que la tabla empiece vacía
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            _dataTable = new DataTable();
            _dataTable.Columns.Add("Columna1"); // Agregamos una columna por defecto
            _currentFilePath = "";
            dataGridView1.DataSource = _dataTable;
            MessageBox.Show("Nuevo archivo JSON creado en memoria. Agregue información y guarde los cambios.");
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Archivos JSON (*.json)|*.json|Todos los archivos (*.*)|*.*";
                openFileDialog.Title = "Abrir archivo JSON";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    _currentFilePath = openFileDialog.FileName;
                    try
                    {
                        string jsonString = File.ReadAllText(_currentFilePath);
                        JsonNode node = JsonNode.Parse(jsonString);

                        _dataTable = new DataTable();

                        if (node is JsonArray jsonArray)
                        {
                            if (jsonArray.Count > 0)
                            {
                                // Obtener todas las claves únicas para crear las columnas
                                var columns = new HashSet<string>();
                                foreach (var item in jsonArray)
                                {
                                    if (item is JsonObject obj)
                                    {
                                        foreach (var prop in obj)
                                        {
                                            columns.Add(prop.Key);
                                        }
                                    }
                                }

                                foreach (var col in columns)
                                {
                                    _dataTable.Columns.Add(col);
                                }

                                // Agregar las filas con los datos
                                foreach (var item in jsonArray)
                                {
                                    if (item is JsonObject obj)
                                    {
                                        DataRow row = _dataTable.NewRow();
                                        foreach (var prop in obj)
                                        {
                                            row[prop.Key] = prop.Value?.ToString() ?? "";
                                        }
                                        _dataTable.Rows.Add(row);
                                    }
                                }
                            }
                        }
                        else if (node is JsonObject jsonObj)
                        {
                            // Si es un solo objeto, lo mostramos como una sola fila
                            foreach (var prop in jsonObj)
                            {
                                _dataTable.Columns.Add(prop.Key);
                            }
                            DataRow row = _dataTable.NewRow();
                            foreach (var prop in jsonObj)
                            {
                                row[prop.Key] = prop.Value?.ToString() ?? "";
                            }
                            _dataTable.Rows.Add(row);
                        }

                        dataGridView1.DataSource = _dataTable;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al leer el archivo JSON: {ex.Message}");
                    }
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_dataTable == null || dataGridView1.DataSource == null) return;

            if (string.IsNullOrEmpty(_currentFilePath))
            {
                using (SaveFileDialog saveFileDialog = new SaveFileDialog())
                {
                    saveFileDialog.Filter = "Archivos JSON (*.json)|*.json|Todos los archivos (*.*)|*.*";
                    saveFileDialog.Title = "Guardar archivo JSON";
                    saveFileDialog.FileName = "data.json";

                    if (saveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        _currentFilePath = saveFileDialog.FileName;
                    }
                    else
                    {
                        return;
                    }
                }
            }

            try
            {
                var jsonArray = new JsonArray();
                foreach (DataRow row in _dataTable.Rows)
                {
                    var jsonObj = new JsonObject();
                    foreach (DataColumn col in _dataTable.Columns)
                    {
                        jsonObj[col.ColumnName] = row[col]?.ToString() ?? "";
                    }
                    jsonArray.Add(jsonObj);
                }

                var options = new JsonSerializerOptions { WriteIndented = true };
                string jsonString = jsonArray.ToJsonString(options);
                File.WriteAllText(_currentFilePath, jsonString);
                MessageBox.Show("Cambios guardados exitosamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el archivo JSON: {ex.Message}");
            }
        }

        private void btnAddColumn_Click(object sender, EventArgs e)
        {
            if (_dataTable == null || dataGridView1.DataSource == null)
            {
                MessageBox.Show("Por favor, cree un nuevo archivo o abra uno existente primero.");
                return;
            }

            string newColName = $"Columna{_dataTable.Columns.Count + 1}";
            _dataTable.Columns.Add(newColName);
        }

        private void btnRenameColumn_Click(object sender, EventArgs e)
        {
            if (_dataTable == null || dataGridView1.DataSource == null) return;

            if (dataGridView1.CurrentCell != null)
            {
                int colIndex = dataGridView1.CurrentCell.ColumnIndex;
                string oldName = _dataTable.Columns[colIndex].ColumnName;

                string newName = PromptForInput("Ingrese el nuevo nombre para la columna:", "Renombrar Columna", oldName);

                if (!string.IsNullOrWhiteSpace(newName) && newName != oldName)
                {
                    if (_dataTable.Columns.Contains(newName))
                    {
                        MessageBox.Show("Ya existe una columna con ese nombre.");
                    }
                    else
                    {
                        _dataTable.Columns[colIndex].ColumnName = newName;
                    }
                }
            }
            else
            {
                MessageBox.Show("Seleccione una celda en la columna que desea renombrar.");
            }
        }

        private string PromptForInput(string text, string caption, string defaultValue)
        {
            Form prompt = new Form()
            {
                Width = 400,
                Height = 150,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = caption,
                StartPosition = FormStartPosition.CenterScreen
            };
            Label textLabel = new Label() { Left = 20, Top = 20, Width = 340, Text = text };
            TextBox textBox = new TextBox() { Left = 20, Top = 50, Width = 340, Text = defaultValue };
            Button confirmation = new Button() { Text = "Aceptar", Left = 260, Width = 100, Top = 80, DialogResult = DialogResult.OK };
            prompt.Controls.Add(textLabel);
            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);
            prompt.AcceptButton = confirmation;

            return prompt.ShowDialog() == DialogResult.OK ? textBox.Text : "";
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null && !dataGridView1.CurrentRow.IsNewRow)
            {
                dataGridView1.Rows.RemoveAt(dataGridView1.CurrentRow.Index);
            }
            else
            {
                MessageBox.Show("Seleccione una fila para eliminar.");
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (_dataTable == null || dataGridView1.DataSource == null) return;

            string searchTerm = txtSearch.Text.ToLower();

            // Limpiar resaltado anterior
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    cell.Style.BackColor = System.Drawing.Color.White;
                }
            }

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return;
            }

            bool found = false;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;

                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null && cell.Value.ToString().ToLower().Contains(searchTerm))
                    {
                        cell.Style.BackColor = System.Drawing.Color.Yellow;
                        found = true;
                    }
                }
            }

            if (!found)
            {
                MessageBox.Show("No se encontraron coincidencias.");
            }
        }
    }
}
