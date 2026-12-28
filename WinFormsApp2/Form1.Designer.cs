namespace WinFormsApp2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtTotal = new TextBox();
            btnCreate = new Button();
            txtSize = new TextBox();
            btnGroup = new Button();
            lstResult = new ListBox();
            lblSummary = new Label();
            btnClear = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(152, 32);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(100, 23);
            txtTotal.TabIndex = 0;
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(81, 110);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(75, 23);
            btnCreate.TabIndex = 1;
            btnCreate.Text = "產生座號";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // txtSize
            // 
            txtSize.Location = new Point(152, 70);
            txtSize.Name = "txtSize";
            txtSize.Size = new Size(100, 23);
            txtSize.TabIndex = 2;
            // 
            // btnGroup
            // 
            btnGroup.Location = new Point(162, 110);
            btnGroup.Name = "btnGroup";
            btnGroup.Size = new Size(75, 23);
            btnGroup.TabIndex = 3;
            btnGroup.Text = "隨機分組";
            btnGroup.UseVisualStyleBackColor = true;
            btnGroup.Click += btnGroup_Click;
            // 
            // lstResult
            // 
            lstResult.FormattingEnabled = true;
            lstResult.Location = new Point(268, 32);
            lstResult.Name = "lstResult";
            lstResult.Size = new Size(183, 184);
            lstResult.TabIndex = 4;
            // 
            // lblSummary
            // 
            lblSummary.AutoSize = true;
            lblSummary.Location = new Point(152, 201);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(105, 15);
            lblSummary.TabIndex = 5;
            lblSummary.Text = "共 0 組、剩餘 0 人";
            // 
            // btnClear
            // 
            btnClear.Location = new Point(122, 139);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 23);
            btnClear.TabIndex = 6;
            btnClear.Text = "清除";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += button3_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(81, 32);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 7;
            label1.Text = "全班人數";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(81, 70);
            label2.Name = "label2";
            label2.Size = new Size(55, 15);
            label2.TabIndex = 8;
            label2.Text = "每組人數";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(625, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnClear);
            Controls.Add(lblSummary);
            Controls.Add(lstResult);
            Controls.Add(btnGroup);
            Controls.Add(txtSize);
            Controls.Add(btnCreate);
            Controls.Add(txtTotal);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtTotal;
        private Button btnCreate;
        private TextBox txtSize;
        private Button btnGroup;
        private ListBox lstResult;
        private Label lblSummary;
        private Button btnClear;
        private Label label1;
        private Label label2;
    }
}
