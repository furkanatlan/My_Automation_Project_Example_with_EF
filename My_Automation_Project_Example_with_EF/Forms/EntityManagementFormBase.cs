using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace My_Automation_Project_Example_with_EF.Forms
{
    public abstract class EntityManagementFormBase : Form
    {
        private readonly TableLayoutPanel _inputTable;
        private readonly Label _lblInfo;
        protected readonly Dictionary<string, TextBox> InputBoxes;
        protected readonly DataGridView DataGrid;

        protected EntityManagementFormBase(string title)
        {
            InputBoxes = new Dictionary<string, TextBox>();

            Text = title;
            StartPosition = FormStartPosition.CenterScreen;
            Width = 1180;
            Height = 760;

            var mainPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                Padding = new Padding(14)
            };

            mainPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var headerLabel = new Label
            {
                Dock = DockStyle.Fill,
                Text = title,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                AutoSize = true,
                Padding = new Padding(0, 0, 0, 10)
            };

            _inputTable = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 4,
                Padding = new Padding(0, 0, 0, 10)
            };

            _inputTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            _inputTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            _inputTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            _inputTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));

            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                Padding = new Padding(0, 0, 0, 10)
            };

            var btnAdd = CreateActionButton("Ekle");
            btnAdd.Click += (sender, args) => ExecuteAction(AddEntity);
            var btnUpdate = CreateActionButton("Guncelle");
            btnUpdate.Click += (sender, args) => ExecuteAction(UpdateEntity);
            var btnDelete = CreateActionButton("Sil");
            btnDelete.Click += (sender, args) => ExecuteAction(DeleteEntity);
            var btnList = CreateActionButton("Listele");
            btnList.Click += (sender, args) => ExecuteAction(ListEntities);
            var btnBackToMain = CreateActionButton("Ana Forma Don");
            btnBackToMain.Click += (sender, args) => Close();

            buttonPanel.Controls.Add(btnAdd);
            buttonPanel.Controls.Add(btnUpdate);
            buttonPanel.Controls.Add(btnDelete);
            buttonPanel.Controls.Add(btnList);
            buttonPanel.Controls.Add(btnBackToMain);

            _lblInfo = new Label
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ForeColor = Color.DarkSlateBlue,
                Padding = new Padding(0, 0, 0, 10)
            };

            DataGrid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };

            DataGrid.SelectionChanged += DataGrid_SelectionChanged;

            mainPanel.Controls.Add(headerLabel, 0, 0);
            mainPanel.Controls.Add(_inputTable, 0, 1);
            mainPanel.Controls.Add(buttonPanel, 0, 2);
            mainPanel.Controls.Add(_lblInfo, 0, 3);
            mainPanel.Controls.Add(DataGrid, 0, 4);

            Controls.Add(mainPanel);
            BuildFields();
        }

        protected abstract void BuildFields();

        protected abstract void AddEntity();

        protected abstract void UpdateEntity();

        protected abstract void DeleteEntity();

        protected abstract void ListEntities();

        protected virtual bool ShouldPopulateInputsFromCurrentGrid()
        {
            return true;
        }

        protected void AddInputField(string propertyName, string labelText)
        {
            var rowIndex = InputBoxes.Count / 2;
            while (_inputTable.RowStyles.Count <= rowIndex)
            {
                _inputTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }

            if (_inputTable.RowCount <= rowIndex)
            {
                _inputTable.RowCount = rowIndex + 1;
            }

            var startColumn = (InputBoxes.Count % 2) * 2;

            var label = new Label
            {
                Text = labelText,
                Anchor = AnchorStyles.Left,
                AutoSize = true,
                Margin = new Padding(3, 8, 3, 8)
            };

            var textBox = new TextBox
            {
                Name = "txt" + propertyName,
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                Width = 220
            };

            _inputTable.Controls.Add(label, startColumn, rowIndex);
            _inputTable.Controls.Add(textBox, startColumn + 1, rowIndex);
            InputBoxes[propertyName] = textBox;
        }

        protected void BindData(object dataSource)
        {
            DataGrid.DataSource = null;
            DataGrid.DataSource = dataSource;
        }

        protected void ClearInputs()
        {
            foreach (var textBox in InputBoxes.Values)
            {
                textBox.Clear();
            }
        }

        protected int ReadInt(string propertyName)
        {
            if (!int.TryParse(ReadRequiredText(propertyName), out var value))
            {
                throw new InvalidOperationException(propertyName + " icin sayisal bir deger giriniz.");
            }

            return value;
        }

        protected int GetSelectedGridInt(string columnName)
        {
            if (DataGrid.CurrentRow == null || DataGrid.CurrentRow.IsNewRow)
            {
                throw new InvalidOperationException("Lutfen once grid uzerinden bir kayit seciniz.");
            }

            if (!DataGrid.Columns.Contains(columnName))
            {
                throw new InvalidOperationException(columnName + " kolonu grid uzerinde bulunamadi.");
            }

            var value = DataGrid.CurrentRow.Cells[columnName].Value;
            if (value == null || !int.TryParse(value.ToString(), out var result))
            {
                throw new InvalidOperationException(columnName + " degeri okunamadi.");
            }

            return result;
        }

        protected decimal ReadDecimal(string propertyName)
        {
            var rawValue = ReadRequiredText(propertyName);
            if (!decimal.TryParse(rawValue, NumberStyles.Number, CultureInfo.CurrentCulture, out var value) &&
                !decimal.TryParse(rawValue, NumberStyles.Number, CultureInfo.InvariantCulture, out value))
            {
                throw new InvalidOperationException(propertyName + " icin ondalikli bir deger giriniz.");
            }

            return value;
        }

        protected string ReadRequiredText(string propertyName)
        {
            if (!InputBoxes.TryGetValue(propertyName, out var textBox))
            {
                throw new InvalidOperationException(propertyName + " alani bulunamadi.");
            }

            var value = textBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidOperationException(propertyName + " alani bos birakilamaz.");
            }

            return value;
        }

        protected void ShowInfo(string message)
        {
            _lblInfo.Text = message;
        }

        private static Button CreateActionButton(string text)
        {
            return new Button
            {
                Text = text,
                Width = 120,
                Height = 38,
                Margin = new Padding(0, 0, 8, 0)
            };
        }

        private static void ShowErrorMessage(Exception exception)
        {
            MessageBox.Show(exception.Message, "Islem Basarisiz", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ExecuteAction(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex);
            }
        }

        private void DataGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (!ShouldPopulateInputsFromCurrentGrid() || DataGrid.CurrentRow == null || DataGrid.CurrentRow.IsNewRow)
            {
                return;
            }

            foreach (var input in InputBoxes)
            {
                if (!DataGrid.Columns.Contains(input.Key))
                {
                    continue;
                }

                var value = DataGrid.CurrentRow.Cells[input.Key].Value;
                input.Value.Text = value == null ? string.Empty : value.ToString();
            }
        }
    }
}
