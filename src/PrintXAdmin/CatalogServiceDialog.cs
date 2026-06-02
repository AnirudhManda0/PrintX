using System;
using System.Drawing;
using System.Windows.Forms;
using PrintXCore;

namespace PrintXAdmin
{
    public sealed class CatalogServiceDialog : Form
    {
        private Label serviceNameLabel;
        private TextBox serviceNameTextBox;
        private Label defaultPriceLabel;
        private NumericUpDown defaultPriceNumericUpDown;
        private Label notesLabel;
        private TextBox notesTextBox;
        private CheckBox isActiveCheckBox;
        private Button okButton;
        private Button cancelButton;
        private TableLayoutPanel layoutPanel;

        private readonly CatalogService _existing;

        public CatalogServiceDialog()
            : this(null)
        {
        }

        public CatalogServiceDialog(CatalogService existing)
        {
            _existing = existing;
            InitializeDialogComponents();

            if (_existing != null)
            {
                Text = "Edit Service";
                serviceNameTextBox.Text = _existing.ServiceName ?? string.Empty;
                defaultPriceNumericUpDown.Value = ClampNumericValue(defaultPriceNumericUpDown, _existing.DefaultPrice);
                notesTextBox.Text = _existing.Notes ?? string.Empty;
                isActiveCheckBox.Checked = _existing.IsActive;
            }
        }

        public CatalogService ResultService { get; private set; }

        private void OkButton_Click(object sender, EventArgs e)
        {
            var name = serviceNameTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show(this, "Please enter a service name.", "PrintX Admin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                serviceNameTextBox.Focus();
                return;
            }

            ResultService = new CatalogService
            {
                Id = _existing != null ? _existing.Id : 0,
                ServiceName = name,
                DefaultPrice = defaultPriceNumericUpDown.Value,
                Notes = notesTextBox.Text.Trim(),
                IsActive = isActiveCheckBox.Checked
            };

            DialogResult = DialogResult.OK;
            Close();
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private static decimal ClampNumericValue(NumericUpDown control, decimal value)
        {
            if (value < control.Minimum) return control.Minimum;
            if (value > control.Maximum) return control.Maximum;
            return value;
        }

        private void InitializeDialogComponents()
        {
            this.serviceNameLabel = new Label();
            this.serviceNameTextBox = new TextBox();
            this.defaultPriceLabel = new Label();
            this.defaultPriceNumericUpDown = new NumericUpDown();
            this.notesLabel = new Label();
            this.notesTextBox = new TextBox();
            this.isActiveCheckBox = new CheckBox();
            this.okButton = new Button();
            this.cancelButton = new Button();
            this.layoutPanel = new TableLayoutPanel();

            ((System.ComponentModel.ISupportInitialize)(this.defaultPriceNumericUpDown)).BeginInit();
            this.layoutPanel.SuspendLayout();
            this.SuspendLayout();

            // layoutPanel
            this.layoutPanel.ColumnCount = 2;
            this.layoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            this.layoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            this.layoutPanel.Controls.Add(this.serviceNameLabel, 0, 0);
            this.layoutPanel.Controls.Add(this.serviceNameTextBox, 1, 0);
            this.layoutPanel.Controls.Add(this.defaultPriceLabel, 0, 1);
            this.layoutPanel.Controls.Add(this.defaultPriceNumericUpDown, 1, 1);
            this.layoutPanel.Controls.Add(this.notesLabel, 0, 2);
            this.layoutPanel.Controls.Add(this.notesTextBox, 1, 2);
            this.layoutPanel.Controls.Add(this.isActiveCheckBox, 1, 3);
            this.layoutPanel.Dock = DockStyle.Top;
            this.layoutPanel.Location = new Point(12, 12);
            this.layoutPanel.Name = "layoutPanel";
            this.layoutPanel.RowCount = 4;
            this.layoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            this.layoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            this.layoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            this.layoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            this.layoutPanel.Size = new Size(360, 140);
            this.layoutPanel.TabIndex = 0;

            // serviceNameLabel
            this.serviceNameLabel.Anchor = AnchorStyles.Left;
            this.serviceNameLabel.AutoSize = true;
            this.serviceNameLabel.Text = "Service Name";

            // serviceNameTextBox
            this.serviceNameTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.serviceNameTextBox.Location = new Point(123, 6);
            this.serviceNameTextBox.Size = new Size(234, 23);
            this.serviceNameTextBox.TabIndex = 1;

            // defaultPriceLabel
            this.defaultPriceLabel.Anchor = AnchorStyles.Left;
            this.defaultPriceLabel.AutoSize = true;
            this.defaultPriceLabel.Text = "Default Price";

            // defaultPriceNumericUpDown
            this.defaultPriceNumericUpDown.Anchor = AnchorStyles.Left;
            this.defaultPriceNumericUpDown.DecimalPlaces = 2;
            this.defaultPriceNumericUpDown.Location = new Point(123, 42);
            this.defaultPriceNumericUpDown.Maximum = new decimal(new int[] { 99999, 0, 0, 131072 });
            this.defaultPriceNumericUpDown.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            this.defaultPriceNumericUpDown.Size = new Size(140, 23);
            this.defaultPriceNumericUpDown.TabIndex = 3;
            this.defaultPriceNumericUpDown.Value = new decimal(new int[] { 0, 0, 0, 0 });

            // notesLabel
            this.notesLabel.Anchor = AnchorStyles.Left;
            this.notesLabel.AutoSize = true;
            this.notesLabel.Text = "Notes";

            // notesTextBox
            this.notesTextBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            this.notesTextBox.Location = new Point(123, 78);
            this.notesTextBox.Size = new Size(234, 23);
            this.notesTextBox.TabIndex = 5;

            // isActiveCheckBox
            this.isActiveCheckBox.Anchor = AnchorStyles.Left;
            this.isActiveCheckBox.AutoSize = true;
            this.isActiveCheckBox.Checked = true;
            this.isActiveCheckBox.CheckState = CheckState.Checked;
            this.isActiveCheckBox.Text = "Active";
            this.isActiveCheckBox.TabIndex = 6;

            // okButton
            this.okButton.Location = new Point(216, 164);
            this.okButton.Name = "okButton";
            this.okButton.Size = new Size(75, 30);
            this.okButton.TabIndex = 7;
            this.okButton.Text = "OK";
            this.okButton.UseVisualStyleBackColor = true;
            this.okButton.Click += new EventHandler(this.OkButton_Click);

            // cancelButton
            this.cancelButton.Location = new Point(297, 164);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new Size(75, 30);
            this.cancelButton.TabIndex = 8;
            this.cancelButton.Text = "Cancel";
            this.cancelButton.UseVisualStyleBackColor = true;
            this.cancelButton.Click += new EventHandler(this.CancelButton_Click);

            // CatalogServiceDialog
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(384, 206);
            this.Controls.Add(this.layoutPanel);
            this.Controls.Add(this.okButton);
            this.Controls.Add(this.cancelButton);
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CatalogServiceDialog";
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Add Service";

            ((System.ComponentModel.ISupportInitialize)(this.defaultPriceNumericUpDown)).EndInit();
            this.layoutPanel.ResumeLayout(false);
            this.layoutPanel.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
