using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Mail;

namespace gestion_projet.PL
{
    public partial class FRM_Envoi_sms : Form
    {
        public FRM_Envoi_sms()
        {
            InitializeComponent();
        }

       

        private void GunaButton1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void BtnSend_Click_1(object sender, EventArgs e)
        {
            try
            {
                MailMessage mail = new MailMessage();
                SmtpClient smtp = new SmtpClient("smtp.gmail.com");
                mail.From = new MailAddress("djongwangpaklam@gmail.com");
                if(txtTitle.Text == "Entrer le titre de votre message"  && txtBody.Text == "Entrer l'objet de votre message")
                {
                    txtTitle.Text = "";
                    txtBody.Text = "";
                }
                mail.To.Add(txtTo.Text);
                mail.Subject = txtTitle.Text;
                mail.Body = txtBody.Text;
                

                System.Net.Mail.Attachment attachment;
                attachment = new System.Net.Mail.Attachment(lblLocation.Text);
                mail.Attachments.Add(attachment);

                smtp.Port = 587;
                smtp.Credentials = new System.Net.NetworkCredential("djongwangpaklam@gmail.com", "uuwttqwtxsicsoht");
                smtp.EnableSsl = true;
                smtp.Send(mail);
                MessageBox.Show("Message envoye avec succes", "Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,"Envoi",MessageBoxButtons.OK,MessageBoxIcon.Information);
            }
        }

        private void TxtTitle_Enter(object sender, EventArgs e)
        {
            if(txtTitle.Text == "Entrer le titre de votre message")
            {
                txtTitle.Text = "";
            }
        }

        private void TxtTitle_Leave(object sender, EventArgs e)
        {
            if(txtTitle.Text == "")
            {
                txtTitle.Text = "Entrer le titre de votre message";
                txtTitle.ForeColor = Color.Silver;
            }
        }

        private void TxtBody_Enter(object sender, EventArgs e)
        {
            if(txtBody.Text == "Entrer l'objet de votre message")
            {
                txtBody.Text = "";
            }
        }

        private void TxtBody_Leave(object sender, EventArgs e)
        {
            if(txtBody.Text == "")
            {
                txtBody.Text = "Entrer l'objet de votre message";
                txtBody.ForeColor = Color.Silver;
            }
        }

        private void LinkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.ShowDialog();
            lblLocation.Text = openFileDialog1.FileName;
        }
    }
}
