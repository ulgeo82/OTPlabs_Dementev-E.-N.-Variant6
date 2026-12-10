namespace ProjectWorkTimeAccounting.Forms
{
    partial class FormChartReport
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
            labelDate = new Label();
            dateTimePickerDate = new DateTimePicker();
            labelFilePath = new Label();
            textBoxFilePath = new TextBox();
            buttonSelectFilePath = new Button();
            buttonBuild = new Button();
            SuspendLayout();
            labelDate.AutoSize = true;
            labelDate.Location = new Point(12, 15);
            labelDate.Text = "Дата:";
            labelDate.Name = "labelDate";
            labelDate.TabIndex = 0;
            dateTimePickerDate.Location = new Point(170, 12);
            dateTimePickerDate.Size = new Size(318, 27);
            dateTimePickerDate.Name = "dateTimePickerDate";
            dateTimePickerDate.TabIndex = 1;
            labelFilePath.AutoSize = true;
            labelFilePath.Location = new Point(12, 57);
            labelFilePath.Text = "Путь к файлу:";
            labelFilePath.Name = "labelFilePath";
            labelFilePath.TabIndex = 2;
            textBoxFilePath.Location = new Point(170, 54);
            textBoxFilePath.ReadOnly = true;
            textBoxFilePath.Size = new Size(270, 27);
            textBoxFilePath.Name = "textBoxFilePath";
            textBoxFilePath.TabIndex = 3;
            buttonSelectFilePath.Location = new Point(446, 53);
            buttonSelectFilePath.Size = new Size(42, 29);
            buttonSelectFilePath.Text = "...";
            buttonSelectFilePath.UseVisualStyleBackColor = true;
            buttonSelectFilePath.Click += ButtonSelectFilePath_Click;
            buttonSelectFilePath.Name = "buttonSelectFilePath";
            buttonSelectFilePath.TabIndex = 4;
            buttonBuild.Location = new Point(170, 102);
            buttonBuild.Size = new Size(200, 34);
            buttonBuild.Text = "Сформировать";
            buttonBuild.UseVisualStyleBackColor = true;
            buttonBuild.Click += ButtonBuild_Click;
            buttonBuild.Name = "buttonBuild";
            buttonBuild.TabIndex = 5;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 152);
            Controls.Add(buttonBuild);
            Controls.Add(buttonSelectFilePath);
            Controls.Add(textBoxFilePath);
            Controls.Add(labelFilePath);
            Controls.Add(dateTimePickerDate);
            Controls.Add(labelDate);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormChartReport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Диаграмма часов по проектам в PDF";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelDate;
        private DateTimePicker dateTimePickerDate;
        private Label labelFilePath;
        private TextBox textBoxFilePath;
        private Button buttonSelectFilePath;
        private Button buttonBuild;
    }
}
