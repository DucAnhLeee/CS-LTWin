#nullable enable

namespace MyWinFormsApp;

partial class Form1
{
    private System.ComponentModel.IContainer? components;
    private BindingSource employeeSource = null!;
    private DataGridView employeeGrid = null!;
    private DataGridViewTextBoxColumn codeColumn = null!;
    private DataGridViewTextBoxColumn nameColumn = null!;
    private DataGridViewTextBoxColumn salaryColumn = null!;
    private Button addButton = null!;
    private Button editButton = null!;
    private Button deleteButton = null!;
    private Button closeButton = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        employeeSource = new BindingSource(components);
        employeeGrid = new DataGridView();
        codeColumn = new DataGridViewTextBoxColumn();
        nameColumn = new DataGridViewTextBoxColumn();
        salaryColumn = new DataGridViewTextBoxColumn();
        addButton = new Button();
        editButton = new Button();
        deleteButton = new Button();
        closeButton = new Button();
        ((System.ComponentModel.ISupportInitialize)employeeSource).BeginInit();
        ((System.ComponentModel.ISupportInitialize)employeeGrid).BeginInit();
        SuspendLayout();

        employeeGrid.AllowUserToAddRows = false;
        employeeGrid.AllowUserToDeleteRows = false;
        employeeGrid.AllowUserToResizeRows = false;
        employeeGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        employeeGrid.AutoGenerateColumns = false;
        employeeGrid.BackgroundColor = SystemColors.Window;
        employeeGrid.CellBorderStyle = DataGridViewCellBorderStyle.None;
        employeeGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        employeeGrid.Columns.AddRange(codeColumn, nameColumn, salaryColumn);
        employeeGrid.DataSource = employeeSource;
        employeeGrid.Location = new Point(12, 12);
        employeeGrid.MultiSelect = false;
        employeeGrid.Name = "employeeGrid";
        employeeGrid.ReadOnly = true;
        employeeGrid.RowHeadersVisible = false;
        employeeGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        employeeGrid.Size = new Size(326, 236);
        employeeGrid.TabIndex = 0;
        employeeGrid.CurrentCellChanged += EmployeeGrid_CurrentCellChanged;

        codeColumn.DataPropertyName = nameof(Employee.Code);
        codeColumn.HeaderText = "MSNV";
        codeColumn.Name = "codeColumn";
        codeColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        codeColumn.Width = 56;

        nameColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        nameColumn.DataPropertyName = nameof(Employee.Name);
        nameColumn.HeaderText = "Tên NV";
        nameColumn.MinimumWidth = 100;
        nameColumn.Name = "nameColumn";
        nameColumn.SortMode = DataGridViewColumnSortMode.NotSortable;

        salaryColumn.DataPropertyName = nameof(Employee.BaseSalary);
        salaryColumn.DefaultCellStyle.Format = "0";
        salaryColumn.HeaderText = "Lương CB";
        salaryColumn.Name = "salaryColumn";
        salaryColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        salaryColumn.Width = 110;

        addButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        addButton.Location = new Point(346, 12);
        addButton.Name = "addButton";
        addButton.Size = new Size(74, 24);
        addButton.TabIndex = 1;
        addButton.Text = "Thêm";
        addButton.UseVisualStyleBackColor = true;
        addButton.Click += AddButton_Click;

        editButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        editButton.Enabled = false;
        editButton.Location = new Point(346, 40);
        editButton.Name = "editButton";
        editButton.Size = new Size(74, 24);
        editButton.TabIndex = 2;
        editButton.Text = "Sửa";
        editButton.UseVisualStyleBackColor = true;
        editButton.Click += EditButton_Click;

        deleteButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        deleteButton.Enabled = false;
        deleteButton.Location = new Point(346, 68);
        deleteButton.Name = "deleteButton";
        deleteButton.Size = new Size(74, 24);
        deleteButton.TabIndex = 3;
        deleteButton.Text = "Xóa";
        deleteButton.UseVisualStyleBackColor = true;
        deleteButton.Click += DeleteButton_Click;

        closeButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        closeButton.Location = new Point(346, 96);
        closeButton.Name = "closeButton";
        closeButton.Size = new Size(74, 24);
        closeButton.TabIndex = 4;
        closeButton.Text = "Đóng";
        closeButton.UseVisualStyleBackColor = true;
        closeButton.Click += CloseButton_Click;

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(432, 260);
        Controls.Add(employeeGrid);
        Controls.Add(addButton);
        Controls.Add(editButton);
        Controls.Add(deleteButton);
        Controls.Add(closeButton);
        MinimumSize = new Size(400, 206);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "List View";
        ((System.ComponentModel.ISupportInitialize)employeeSource).EndInit();
        ((System.ComponentModel.ISupportInitialize)employeeGrid).EndInit();
        ResumeLayout(false);
    }
}
