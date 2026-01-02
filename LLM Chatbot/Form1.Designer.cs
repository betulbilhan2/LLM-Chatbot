namespace LLM_Chatbot
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.rtbChatGecmisi = new System.Windows.Forms.RichTextBox();
            this.txtMesaj = new System.Windows.Forms.TextBox();
            this.btnGonder = new DevExpress.XtraEditors.SimpleButton();
            this.SuspendLayout();
            // 
            // rtbChatGecmisi
            // 
            this.rtbChatGecmisi.Location = new System.Drawing.Point(166, 147);
            this.rtbChatGecmisi.Name = "rtbChatGecmisi";
            this.rtbChatGecmisi.ReadOnly = true;
            this.rtbChatGecmisi.Size = new System.Drawing.Size(289, 158);
            this.rtbChatGecmisi.TabIndex = 0;
            this.rtbChatGecmisi.Text = "";
            // 
            // txtMesaj
            // 
            this.txtMesaj.Location = new System.Drawing.Point(192, 91);
            this.txtMesaj.Name = "txtMesaj";
            this.txtMesaj.Size = new System.Drawing.Size(228, 22);
            this.txtMesaj.TabIndex = 1;
            // 
            // btnGonder
            // 
            this.btnGonder.Location = new System.Drawing.Point(287, 362);
            this.btnGonder.Name = "btnGonder";
            this.btnGonder.Size = new System.Drawing.Size(94, 29);
            this.btnGonder.TabIndex = 2;
            this.btnGonder.Text = "Gönder";
            this.btnGonder.Click += new System.EventHandler(this.btnGonder_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnGonder);
            this.Controls.Add(this.txtMesaj);
            this.Controls.Add(this.rtbChatGecmisi);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RichTextBox rtbChatGecmisi;
        private System.Windows.Forms.TextBox txtMesaj;
        private DevExpress.XtraEditors.SimpleButton btnGonder;
    }
}

