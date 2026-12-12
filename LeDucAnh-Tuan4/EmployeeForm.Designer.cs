namespace MyWinFormsApp;

partial class EmployeeForm
{
    private Label codeLabel = null!;
    private Label nameLabel = null!;
    private Label salaryLabel = null!;
    private TextBox codeTextBox = null!;
    private TextBox nameTextBox = null!;
    private TextBox salaryTextBox = null!;
    private Button confirmButton = null!;
    private Button cancelButton = null!;

    private void InitializeComponent()
    {
        codeLabel = new Label();
        nameLabel = new Label();
        salaryLabel = new Label();
        codeTextBox = new TextBox();
        nameTextBox = new TextBox();
        salaryTextBox = new TextBox();
        confirmButton = new Button();
        cancelButton = new Button();
        SuspendLayout();

        codeLabel.AutoSize = true;
        codeLabel.Location = new Point(12, 16);
        codeLabel.Name = "codeLabel";
        codeLabel.TabIndex = 0;
        codeLabel.Text = "MSNV:";

        codeTextBox.Location = new Point(108, 12);
        codeTextBox.Name = "codeTextBox";
        codeTextBox.Size = new Size(105, 23);
        codeTextBox.TabIndex = 1;

        nameLabel.AutoSize = true;
        nameLabel.Location = new Point(12, 44);
        nameLabel.Name = "nameLabel";
        nameLabel.TabIndex = 2;
        nameLabel.Text = "Tên nhân viên:";

        nameTextBox.Location = new Point(108, 40);
        nameTextBox.Name = "nameTextBox";
        nameTextBox.Size = new Size(188, 23);
        nameTextBox.TabIndex = 3;

        salaryLabel.AutoSize = true;
        salaryLabel.Location = new Point(12, 72);
        salaryLabel.Name = "salaryLabel";
        salaryLabel.TabIndex = 4;
        salaryLabel.Text = "Lương căn bản:";

        salaryTextBox.Location = new Point(108, 68);
        salaryTextBox.Name = "salaryTextBox";
        salaryTextBox.Size = new Size(105, 23);
        salaryTextBox.TabIndex = 5;

        confirmButton.Location = new Point(46, 101);
        confirmButton.Name = "confirmButton";
        confirmButton.Size = new Size(82, 25);
        confirmButton.TabIndex = 6;
        confirmButton.Text = "Đồng ý";
        confirmButton.UseVisualStyleBackColor = true;
        confirmButton.Click += ConfirmButton_Click;

        cancelButton.DialogResult = DialogResult.Cancel;
        cancelButton.Location = new Point(163, 101);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new Size(82, 25);
        cancelButton.TabIndex = 7;
        cancelButton.Text = "Bỏ qua";
        cancelButton.UseVisualStyleBackColor = true;

        AcceptButton = confirmButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = cancelButton;
        ClientSize = new Size(308, 138);
        Controls.Add(codeLabel);
        Controls.Add(codeTextBox);
        Controls.Add(nameLabel);
        Controls.Add(nameTextBox);
        Controls.Add(salaryLabel);
        Controls.Add(salaryTextBox);
        Controls.Add(confirmButton);
        Controls.Add(cancelButton);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "EmployeeForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Nhân viên";
        ResumeLayout(false);
        PerformLayout();
    }
}
