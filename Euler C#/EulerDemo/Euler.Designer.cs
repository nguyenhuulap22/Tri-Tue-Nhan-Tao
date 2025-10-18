namespace EulerDemo
{
    partial class Euler
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblVertex = new System.Windows.Forms.Label();
            this.txtVertex = new System.Windows.Forms.TextBox();
            this.btnAddVertex = new System.Windows.Forms.Button();
            this.btnRemoveVertex = new System.Windows.Forms.Button();
            this.lstVertices = new System.Windows.Forms.ListBox();
            this.lblEdge = new System.Windows.Forms.Label();
            this.txtEdge = new System.Windows.Forms.TextBox();
            this.btnAddEdge = new System.Windows.Forms.Button();
            this.btnRemoveEdge = new System.Windows.Forms.Button();
            this.lstEdges = new System.Windows.Forms.ListBox();
            this.btnEuler = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.chkIsDirected = new System.Windows.Forms.CheckBox();
            this.btnReset = new System.Windows.Forms.Button();
            this.grpInput = new System.Windows.Forms.GroupBox();
            this.grpInput.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblVertex
            // 
            this.lblVertex.AutoSize = true;
            this.lblVertex.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVertex.Location = new System.Drawing.Point(22, 102);
            this.lblVertex.Name = "lblVertex";
            this.lblVertex.Size = new System.Drawing.Size(77, 17);
            this.lblVertex.TabIndex = 0;
            this.lblVertex.Text = "Nhập đỉnh:";
            // 
            // txtVertex
            // 
            this.txtVertex.Location = new System.Drawing.Point(107, 98);
            this.txtVertex.Name = "txtVertex";
            this.txtVertex.Size = new System.Drawing.Size(100, 22);
            this.txtVertex.TabIndex = 1;
            // 
            // btnAddVertex
            // 
            this.btnAddVertex.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnAddVertex.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddVertex.Location = new System.Drawing.Point(233, 95);
            this.btnAddVertex.Name = "btnAddVertex";
            this.btnAddVertex.Size = new System.Drawing.Size(90, 29);
            this.btnAddVertex.TabIndex = 2;
            this.btnAddVertex.Text = "Thêm đỉnh";
            this.btnAddVertex.UseVisualStyleBackColor = false;
            this.btnAddVertex.Click += new System.EventHandler(this.btnAddVertex_Click);
            // 
            // btnRemoveVertex
            // 
            this.btnRemoveVertex.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnRemoveVertex.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoveVertex.Location = new System.Drawing.Point(370, 94);
            this.btnRemoveVertex.Name = "btnRemoveVertex";
            this.btnRemoveVertex.Size = new System.Drawing.Size(81, 30);
            this.btnRemoveVertex.TabIndex = 3;
            this.btnRemoveVertex.Text = "Xóa đỉnh";
            this.btnRemoveVertex.UseVisualStyleBackColor = false;
            this.btnRemoveVertex.Click += new System.EventHandler(this.btnRemoveVertex_Click);
            // 
            // lstVertices
            // 
            this.lstVertices.BackColor = System.Drawing.SystemColors.Control;
            this.lstVertices.ForeColor = System.Drawing.SystemColors.WindowText;
            this.lstVertices.FormattingEnabled = true;
            this.lstVertices.ItemHeight = 16;
            this.lstVertices.Location = new System.Drawing.Point(25, 142);
            this.lstVertices.Name = "lstVertices";
            this.lstVertices.Size = new System.Drawing.Size(443, 116);
            this.lstVertices.TabIndex = 4;
            // 
            // lblEdge
            // 
            this.lblEdge.AutoSize = true;
            this.lblEdge.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEdge.Location = new System.Drawing.Point(25, 296);
            this.lblEdge.Name = "lblEdge";
            this.lblEdge.Size = new System.Drawing.Size(82, 17);
            this.lblEdge.TabIndex = 5;
            this.lblEdge.Text = "Nhập cạnh:";
            // 
            // txtEdge
            // 
            this.txtEdge.Location = new System.Drawing.Point(104, 235);
            this.txtEdge.Name = "txtEdge";
            this.txtEdge.Size = new System.Drawing.Size(91, 27);
            this.txtEdge.TabIndex = 6;
            // 
            // btnAddEdge
            // 
            this.btnAddEdge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.btnAddEdge.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddEdge.Location = new System.Drawing.Point(233, 294);
            this.btnAddEdge.Name = "btnAddEdge";
            this.btnAddEdge.Size = new System.Drawing.Size(90, 30);
            this.btnAddEdge.TabIndex = 7;
            this.btnAddEdge.Text = "Thêm cạnh";
            this.btnAddEdge.UseVisualStyleBackColor = false;
            this.btnAddEdge.Click += new System.EventHandler(this.btnAddEdge_Click);
            // 
            // btnRemoveEdge
            // 
            this.btnRemoveEdge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.btnRemoveEdge.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoveEdge.Location = new System.Drawing.Point(370, 294);
            this.btnRemoveEdge.Name = "btnRemoveEdge";
            this.btnRemoveEdge.Size = new System.Drawing.Size(81, 29);
            this.btnRemoveEdge.TabIndex = 8;
            this.btnRemoveEdge.Text = "Xóa cạnh";
            this.btnRemoveEdge.UseVisualStyleBackColor = false;
            this.btnRemoveEdge.Click += new System.EventHandler(this.btnRemoveEdge_Click);
            // 
            // lstEdges
            // 
            this.lstEdges.BackColor = System.Drawing.SystemColors.Control;
            this.lstEdges.FormattingEnabled = true;
            this.lstEdges.ItemHeight = 16;
            this.lstEdges.Location = new System.Drawing.Point(28, 337);
            this.lstEdges.Name = "lstEdges";
            this.lstEdges.Size = new System.Drawing.Size(440, 116);
            this.lstEdges.TabIndex = 9;
            // 
            // btnEuler
            // 
            this.btnEuler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnEuler.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEuler.Location = new System.Drawing.Point(561, 127);
            this.btnEuler.Name = "btnEuler";
            this.btnEuler.Size = new System.Drawing.Size(96, 29);
            this.btnEuler.TabIndex = 10;
            this.btnEuler.Text = "Tìm Euler";
            this.btnEuler.UseVisualStyleBackColor = false;
            this.btnEuler.Click += new System.EventHandler(this.btnEuler_Click);
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResult.Location = new System.Drawing.Point(562, 178);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(62, 17);
            this.lblResult.TabIndex = 11;
            this.lblResult.Text = "Kết quả:";
            this.lblResult.Click += new System.EventHandler(this.lblResult_Click);
            // 
            // txtResult
            // 
            this.txtResult.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtResult.Location = new System.Drawing.Point(565, 198);
            this.txtResult.Multiline = true;
            this.txtResult.Name = "txtResult";
            this.txtResult.ReadOnly = true;
            this.txtResult.Size = new System.Drawing.Size(250, 136);
            this.txtResult.TabIndex = 12;
            // 
            // chkIsDirected
            // 
            this.chkIsDirected.AutoSize = true;
            this.chkIsDirected.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkIsDirected.Location = new System.Drawing.Point(22, 19);
            this.chkIsDirected.Name = "chkIsDirected";
            this.chkIsDirected.Size = new System.Drawing.Size(136, 21);
            this.chkIsDirected.TabIndex = 13;
            this.chkIsDirected.Text = "Đồ thị có hướng";
            this.chkIsDirected.UseVisualStyleBackColor = true;
            // 
            // btnReset
            // 
            this.btnReset.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnReset.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReset.Location = new System.Drawing.Point(292, 21);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(159, 27);
            this.btnReset.TabIndex = 14;
            this.btnReset.Text = "Tạo Mới / Xoá sạch";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // grpInput
            // 
            this.grpInput.Controls.Add(this.txtEdge);
            this.grpInput.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpInput.Location = new System.Drawing.Point(12, 59);
            this.grpInput.Name = "grpInput";
            this.grpInput.Size = new System.Drawing.Size(530, 403);
            this.grpInput.TabIndex = 15;
            this.grpInput.TabStop = false;
            this.grpInput.Text = "Nhập đồ thị";
            // 
            // Euler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Azure;
            this.ClientSize = new System.Drawing.Size(827, 474);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.chkIsDirected);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnEuler);
            this.Controls.Add(this.lstEdges);
            this.Controls.Add(this.btnRemoveEdge);
            this.Controls.Add(this.btnAddEdge);
            this.Controls.Add(this.lblEdge);
            this.Controls.Add(this.lstVertices);
            this.Controls.Add(this.btnRemoveVertex);
            this.Controls.Add(this.btnAddVertex);
            this.Controls.Add(this.txtVertex);
            this.Controls.Add(this.lblVertex);
            this.Controls.Add(this.grpInput);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Name = "Euler";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Euler";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpInput.ResumeLayout(false);
            this.grpInput.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblVertex;
        private System.Windows.Forms.TextBox txtVertex;
        private System.Windows.Forms.Button btnAddVertex;
        private System.Windows.Forms.Button btnRemoveVertex;
        private System.Windows.Forms.ListBox lstVertices;
        private System.Windows.Forms.Label lblEdge;
        private System.Windows.Forms.TextBox txtEdge;
        private System.Windows.Forms.Button btnAddEdge;
        private System.Windows.Forms.Button btnRemoveEdge;
        private System.Windows.Forms.ListBox lstEdges;
        private System.Windows.Forms.Button btnEuler;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.CheckBox chkIsDirected;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.GroupBox grpInput;
    }
}

