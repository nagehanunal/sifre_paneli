using System;

namespace sifre_paneli
{
    partial class Form1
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
        private void chkGoster_CheckedChanged(object sender, EventArgs e)
        {
            // Şifreyi göster/gizle mantığı
            txtSifre.PasswordChar = chkGoster.Checked ? '\0' : '*';
        }
        #region Windows Form Designer üretilen kod

        private void InitializeComponent()
        {
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.lblBilgi = new System.Windows.Forms.Label();
            this.chkGoster = new System.Windows.Forms.CheckBox();
            this.btnGiris = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtSifre
            // 
            this.txtSifre.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtSifre.Location = new System.Drawing.Point(40, 80);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.PasswordChar = '*';
            this.txtSifre.Size = new System.Drawing.Size(220, 34);
            this.txtSifre.TabIndex = 0;
            // 
            // lblBilgi
            // 
            this.lblBilgi.AutoSize = true;
            this.lblBilgi.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblBilgi.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblBilgi.Location = new System.Drawing.Point(36, 45);
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Size = new System.Drawing.Size(125, 23);
            this.lblBilgi.TabIndex = 1;
            this.lblBilgi.Text = "Şifrenizi Girin:";
            // 
            // chkGoster
            // 
            this.chkGoster.AutoSize = true;
            this.chkGoster.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkGoster.Location = new System.Drawing.Point(40, 130);
            this.chkGoster.Name = "chkGoster";
            this.chkGoster.Size = new System.Drawing.Size(105, 20);
            this.chkGoster.TabIndex = 2;
            this.chkGoster.Text = "Şifreyi Göster";
            this.chkGoster.UseVisualStyleBackColor = true;
            this.chkGoster.CheckedChanged += new System.EventHandler(this.chkGoster_CheckedChanged);
            // 
            // btnGiris
            // 
            this.btnGiris.BackColor = System.Drawing.Color.SkyBlue;
            this.btnGiris.FlatAppearance.BorderSize = 0;
            this.btnGiris.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGiris.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGiris.Location = new System.Drawing.Point(40, 170);
            this.btnGiris.Name = "btnGiris";
            this.btnGiris.Size = new System.Drawing.Size(220, 40);
            this.btnGiris.TabIndex = 3;
            this.btnGiris.Text = "Sisteme Gir";
            this.btnGiris.UseVisualStyleBackColor = false;
            this.btnGiris.Click += new System.EventHandler(this.btnGiris_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(300, 260);
            this.Controls.Add(this.btnGiris);
            this.Controls.Add(this.chkGoster);
            this.Controls.Add(this.lblBilgi);
            this.Controls.Add(this.txtSifre);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Giriş Paneli";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        // Kontrollerin tanımları sınıf düzeyinde olmalı
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.Label lblBilgi;
        private System.Windows.Forms.CheckBox chkGoster;
        private System.Windows.Forms.Button btnGiris;
    }
    }