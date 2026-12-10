namespace ProjectWorkTimeAccounting.Forms
{
    partial class FormTableReport
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            labelEmployee = new Label();
            comboBoxEmployee = new ComboBox();
            labelDateBegin = new Label();
            dateTimePickerDateBegin = new DateTimePicker();
            labelDateEnd = new Label();
            dateTimePickerDateEnd = new DateTimePicker();
            labelFilePath = new Label();
            textBoxFilePath = new TextBox();
            buttonSelectFilePath = new Button();
            buttonBuild = new Button();
            SuspendLayout();
            labelEmployee.AutoSize = true;
            labelEmployee.Location = new Point(12, 15);
            labelEmployee.Text = "Специалист:";
            labelEmployee.Name = "labelEmployee";
            labelEmployee.TabIndex = 0;
            comboBoxEmployee.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxEmployee.FormattingEnabled = true;
            comboBoxEmployee.Location = new Point(170, 12);
            comboBoxEmployee.Size = new Size(318, 28);
            comboBoxEmployee.Name = "comboBoxEmployee";
            comboBoxEmployee.TabIndex = 1;
            labelDateBegin.AutoSize = true;
            labelDateBegin.Location = new Point(12, 57);
            labelDateBegin.Text = "Дата начала:";
            labelDateBegin.Name = "labelDateBegin";
            labelDateBegin.TabIndex = 2;
            dateTimePickerDateBegin.Location = new Point(170, 54);
            dateTimePickerDateBegin.Size = new Size(318, 27);
            dateTimePickerDateBegin.Name = "dateTimePickerDateBegin";
            dateTimePickerDateBegin.TabIndex = 3;
            labelDateEnd.AutoSize = true;
            labelDateEnd.Location = new Point(12, 99);
            labelDateEnd.Text = "Дата окончания:";
            labelDateEnd.Name = "labelDateEnd";
            labelDateEnd.TabIndex = 4;
            dateTimePickerDateEnd.Location = new Point(170, 96);
            dateTimePickerDateEnd.Size = new Size(318, 27);
            dateTimePickerDateEnd.Name = "dateTimePickerDateEnd";
            dateTimePickerDateEnd.TabIndex = 5;
            labelFilePath.AutoSize = true;
            labelFilePath.Location = new Point(12, 141);
            labelFilePath.Text = "Путь к файлу:";
            labelFilePath.Name = "labelFilePath";
            labelFilePath.TabIndex = 6;
            textBoxFilePath.Location = new Point(170, 138);
            textBoxFilePath.ReadOnly = true;
            textBoxFilePath.Size = new Size(270, 27);
            textBoxFilePath.Name = "textBoxFilePath";
            textBoxFilePath.TabIndex = 7;
            buttonSelectFilePath.Location = new Point(446, 137);
            buttonSelectFilePath.Size = new Size(42, 29);
            buttonSelectFilePath.Text = "...";
            buttonSelectFilePath.UseVisualStyleBackColor = true;
            buttonSelectFilePath.Click += ButtonSelectFilePath_Click;
            buttonSelectFilePath.Name = "buttonSelectFilePath";
            buttonSelectFilePath.TabIndex = 8;
            buttonBuild.Location = new Point(170, 186);
            buttonBuild.Size = new Size(200, 34);
            buttonBuild.Text = "Сформировать";
            buttonBuild.UseVisualStyleBackColor = true;
            buttonBuild.Click += ButtonBuild_Click;
            buttonBuild.Name = "buttonBuild";
            buttonBuild.TabIndex = 9;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 236);
            Controls.Add(buttonBuild);
            Controls.Add(buttonSelectFilePath);
            Controls.Add(textBoxFilePath);
            Controls.Add(labelFilePath);
            Controls.Add(dateTimePickerDateEnd);
            Controls.Add(labelDateEnd);
            Controls.Add(dateTimePickerDateBegin);
            Controls.Add(labelDateBegin);
            Controls.Add(comboBoxEmployee);
            Controls.Add(labelEmployee);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormTableReport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Отчет по специалисту в Excel";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelEmployee;
        private ComboBox comboBoxEmployee;
        private Label labelDateBegin;
        private DateTimePicker dateTimePickerDateBegin;
        private Label labelDateEnd;
        private DateTimePicker dateTimePickerDateEnd;
        private Label labelFilePath;
        private TextBox textBoxFilePath;
        private Button buttonSelectFilePath;
        private Button buttonBuild;
    }
}
