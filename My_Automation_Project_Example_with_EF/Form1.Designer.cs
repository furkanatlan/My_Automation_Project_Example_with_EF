namespace My_Automation_Project_Example_with_EF
{
    partial class Form1
    {
        /// <summary>
        /// Gerekli tasarimci degiskeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Kullanilan tum kaynaklari temizleyin.
        /// </summary>
        /// <param name="disposing">yonetilen kaynaklar dispose edilmeliyse dogru; aksi halde yanlis.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Designer destegi icin gerekli metod.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnCategoryForm = new System.Windows.Forms.Button();
            this.btnProductForm = new System.Windows.Forms.Button();
            this.btnCustomerForm = new System.Windows.Forms.Button();
            this.btnCustomerProductForm = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblTitle.Location = new System.Drawing.Point(149, 37);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(350, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Otomasyon Yonetim Paneli";
            // 
            // btnCategoryForm
            // 
            this.btnCategoryForm.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCategoryForm.Location = new System.Drawing.Point(70, 123);
            this.btnCategoryForm.Name = "btnCategoryForm";
            this.btnCategoryForm.Size = new System.Drawing.Size(240, 52);
            this.btnCategoryForm.TabIndex = 1;
            this.btnCategoryForm.Text = "Category Form";
            this.btnCategoryForm.UseVisualStyleBackColor = true;
            this.btnCategoryForm.Click += new System.EventHandler(this.btnCategoryForm_Click);
            // 
            // btnProductForm
            // 
            this.btnProductForm.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnProductForm.Location = new System.Drawing.Point(347, 123);
            this.btnProductForm.Name = "btnProductForm";
            this.btnProductForm.Size = new System.Drawing.Size(240, 52);
            this.btnProductForm.TabIndex = 2;
            this.btnProductForm.Text = "Product Form";
            this.btnProductForm.UseVisualStyleBackColor = true;
            this.btnProductForm.Click += new System.EventHandler(this.btnProductForm_Click);
            // 
            // btnCustomerForm
            // 
            this.btnCustomerForm.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCustomerForm.Location = new System.Drawing.Point(70, 207);
            this.btnCustomerForm.Name = "btnCustomerForm";
            this.btnCustomerForm.Size = new System.Drawing.Size(240, 52);
            this.btnCustomerForm.TabIndex = 3;
            this.btnCustomerForm.Text = "Customer Form";
            this.btnCustomerForm.UseVisualStyleBackColor = true;
            this.btnCustomerForm.Click += new System.EventHandler(this.btnCustomerForm_Click);
            // 
            // btnCustomerProductForm
            // 
            this.btnCustomerProductForm.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCustomerProductForm.Location = new System.Drawing.Point(347, 207);
            this.btnCustomerProductForm.Name = "btnCustomerProductForm";
            this.btnCustomerProductForm.Size = new System.Drawing.Size(240, 52);
            this.btnCustomerProductForm.TabIndex = 4;
            this.btnCustomerProductForm.Text = "CustomerProduct Form";
            this.btnCustomerProductForm.UseVisualStyleBackColor = true;
            this.btnCustomerProductForm.Click += new System.EventHandler(this.btnCustomerProductForm_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(660, 334);
            this.Controls.Add(this.btnCustomerProductForm);
            this.Controls.Add(this.btnCustomerForm);
            this.Controls.Add(this.btnProductForm);
            this.Controls.Add(this.btnCategoryForm);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ana Form";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnCategoryForm;
        private System.Windows.Forms.Button btnProductForm;
        private System.Windows.Forms.Button btnCustomerForm;
        private System.Windows.Forms.Button btnCustomerProductForm;
    }
}
