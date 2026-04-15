namespace ProcesadorPika.Formas
{
    partial class UnirFolder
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UnirFolder));
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lblFolderOrigen = new System.Windows.Forms.Label();
            this.CmbDestino = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.CmbPOsicion = new System.Windows.Forms.ComboBox();
            this.ChkRremovePatch = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Image = ((System.Drawing.Image)(resources.GetObject("btnCancel.Image")));
            this.btnCancel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCancel.Location = new System.Drawing.Point(12, 195);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(113, 49);
            this.btnCancel.TabIndex = 17;
            this.btnCancel.Text = "Cancelar";
            this.btnCancel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnOK
            // 
            this.btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOK.Image = ((System.Drawing.Image)(resources.GetObject("btnOK.Image")));
            this.btnOK.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnOK.Location = new System.Drawing.Point(257, 195);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(113, 49);
            this.btnOK.TabIndex = 16;
            this.btnOK.Text = "Aceptar";
            this.btnOK.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(34, 17);
            this.label1.TabIndex = 18;
            this.label1.Text = "Unir";
            // 
            // lblFolderOrigen
            // 
            this.lblFolderOrigen.AutoSize = true;
            this.lblFolderOrigen.Location = new System.Drawing.Point(52, 24);
            this.lblFolderOrigen.Name = "lblFolderOrigen";
            this.lblFolderOrigen.Size = new System.Drawing.Size(20, 17);
            this.lblFolderOrigen.TabIndex = 19;
            this.lblFolderOrigen.Text = "...";
            // 
            // CmbDestino
            // 
            this.CmbDestino.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbDestino.FormattingEnabled = true;
            this.CmbDestino.Location = new System.Drawing.Point(55, 64);
            this.CmbDestino.Name = "CmbDestino";
            this.CmbDestino.Size = new System.Drawing.Size(315, 24);
            this.CmbDestino.TabIndex = 20;
            this.CmbDestino.SelectedIndexChanged += new System.EventHandler(this.CmbDestino_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 64);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(33, 17);
            this.label2.TabIndex = 21;
            this.label2.Text = "Con";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(9, 108);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(20, 17);
            this.label3.TabIndex = 23;
            this.label3.Text = "Al";
            // 
            // CmbPOsicion
            // 
            this.CmbPOsicion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbPOsicion.FormattingEnabled = true;
            this.CmbPOsicion.Items.AddRange(new object[] {
            "Inicio",
            "Final"});
            this.CmbPOsicion.Location = new System.Drawing.Point(55, 105);
            this.CmbPOsicion.Name = "CmbPOsicion";
            this.CmbPOsicion.Size = new System.Drawing.Size(315, 24);
            this.CmbPOsicion.TabIndex = 22;
            this.CmbPOsicion.SelectedIndexChanged += new System.EventHandler(this.CmbPOsicion_SelectedIndexChanged);
            // 
            // ChkRremovePatch
            // 
            this.ChkRremovePatch.AutoSize = true;
            this.ChkRremovePatch.Location = new System.Drawing.Point(55, 146);
            this.ChkRremovePatch.Name = "ChkRremovePatch";
            this.ChkRremovePatch.Size = new System.Drawing.Size(127, 21);
            this.ChkRremovePatch.TabIndex = 24;
            this.ChkRremovePatch.Text = "Remover Patch";
            this.ChkRremovePatch.UseVisualStyleBackColor = true;
            this.ChkRremovePatch.CheckedChanged += new System.EventHandler(this.ChkRremovePatch_CheckedChanged);
            // 
            // UnirFolder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(382, 256);
            this.Controls.Add(this.ChkRremovePatch);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.CmbPOsicion);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.CmbDestino);
            this.Controls.Add(this.lblFolderOrigen);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOK);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "UnirFolder";
            this.Text = "Unir Folders";
            this.Load += new System.EventHandler(this.UnirFolder_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblFolderOrigen;
        private System.Windows.Forms.ComboBox CmbDestino;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox CmbPOsicion;
        private System.Windows.Forms.CheckBox ChkRremovePatch;
    }
}