namespace ProjectWorkTimeAccounting.Forms
{
    partial class FormDocumentReport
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
            labelEntities = new Label();
            checkBoxQualifications = new CheckBox();
            checkBoxEmployees = new CheckBox();
            checkBoxProjects = new CheckBox();
            labelFilePath = new Label();
            textBoxFilePath = new TextBox();
            buttonSelectFilePath = new Button();
            buttonBuild = new Button();
            SuspendLayout();
            labelEntities.AutoSize = true;
            labelEntities.Location = new Point(12, 15);
            labelEntities.Text = "Справочники:";
            labelEntities.Name = "labelEntities";
            labelEntities.TabIndex = 0;
            checkBoxQualifications.AutoSize = true;
            checkBoxQualifications.Location = new Point(170, 12);
            checkBoxQualifications.Text = "Квалификации";
            checkBoxQualifications.UseVisualStyleBackColor = true;
            checkBoxQualifications.Name = "checkBoxQualifications";
            checkBoxQualifications.TabIndex = 1;
            checkBoxEmployees.AutoSize = true;
            checkBoxEmployees.Location = new Point(170, 42);
            checkBoxEmployees.Text = "Специалисты";
            checkBoxEmployees.UseVisualStyleBackColor = true;
            checkBoxEmployees.Name = "checkBoxEmployees";
            checkBoxEmployees.TabIndex = 2;
            checkBoxProjects.AutoSize = true;
            checkBoxProjects.Location = new Point(170, 72);
            checkBoxProjects.Text = "Проекты";
            checkBoxProjects.UseVisualStyleBackColor = true;
            checkBoxProjects.Name = "checkBoxProjects";
            checkBoxProjects.TabIndex = 3;
            labelFilePath.AutoSize = true;
            labelFilePath.Location = new Point(12, 115);
            labelFilePath.Text = "Путь к файлу:";
            labelFilePath.Name = "labelFilePath";
            labelFilePath.TabIndex = 4;
            textBoxFilePath.Location = new Point(170, 112);
            textBoxFilePath.ReadOnly = true;
            textBoxFilePath.Size = new Size(270, 27);
            textBoxFilePath.Name = "textBoxFilePath";
            textBoxFilePath.TabIndex = 5;
            buttonSelectFilePath.Location = new Point(446, 111);
            buttonSelectFilePath.Size = new Size(42, 29);
            buttonSelectFilePath.Text = "...";
            buttonSelectFilePath.UseVisualStyleBackColor = true;
            buttonSelectFilePath.Click += ButtonSelectFilePath_Click;
            buttonSelectFilePath.Name = "buttonSelectFilePath";
            buttonSelectFilePath.TabIndex = 6;
            buttonBuild.Location = new Point(170, 160);
            buttonBuild.Size = new Size(200, 34);
            buttonBuild.Text = "Сформировать";
            buttonBuild.UseVisualStyleBackColor = true;
            buttonBuild.Click += ButtonBuild_Click;
            buttonBuild.Name = "buttonBuild";
            buttonBuild.TabIndex = 7;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 210);
            Controls.Add(buttonBuild);
            Controls.Add(buttonSelectFilePath);
            Controls.Add(textBoxFilePath);
            Controls.Add(labelFilePath);
            Controls.Add(checkBoxProjects);
            Controls.Add(checkBoxEmployees);
            Controls.Add(checkBoxQualifications);
            Controls.Add(labelEntities);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormDocumentReport";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Выгрузка справочников в Word";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelEntities;
        private CheckBox checkBoxQualifications;
        private CheckBox checkBoxEmployees;
        private CheckBox checkBoxProjects;
        private Label labelFilePath;
        private TextBox textBoxFilePath;
        private Button buttonSelectFilePath;
        private Button buttonBuild;
    }
}
