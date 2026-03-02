using System.Net.Mail;
using System.Net;
using MailKit.Net.Imap;
using MailKit.Search;
using MimeKit;


namespace cryptioALGO
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbYontem.Items.Add("Zigzag Þifreleme");
            cmbYontem.Items.Add("Rota Þifreleme");
            cmbYontem.Items.Add("Permütasyon Þifreleme");
            cmbYontem.Items.Add("kaydýrmalý Þifreleme");
            cmbYontem.Items.Add("Doðrusal Þifreleme");
            cmbYontem.Items.Add("Yer deðiþtirme þifreleme");
            cmbYontem.Items.Add("Sayý Anahtarlý Þifreleme");

            if (cmbYontem.Items.Count > 0)
                cmbYontem.SelectedIndex = 0;
        }

        private void btnSifrele_Click(object sender, EventArgs e)
        {
            try
            {
                string girdi = txtGirdi.Text;

                // ComboBox'tan seçim yapýlmadýysa hata vermemesi için kontrol
                if (cmbYontem.SelectedItem == null)
                {
                    MessageBox.Show("Lütfen önce bir þifreleme yöntemi seçin.", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string secilenYontem = cmbYontem.SelectedItem.ToString();
                string anahtar = txtAnahtar1.Text;
                string sonuc = "";

                switch (secilenYontem)
                {
                    // --- SENÝN ALGORÝTMALARIN ---
                    case "Zigzag Þifreleme":
                        int ray = Convert.ToInt32(anahtar);
                        sonuc = SifrelemeAlgoritmalari.ZigzagSifrele(girdi, ray);
                        break;

                    case "Rota Þifreleme":
                        int sutun = Convert.ToInt32(anahtar);
                        sonuc = SifrelemeAlgoritmalari.RotaSifrele(girdi, sutun);
                        break;

                    case "Permütasyon Þifreleme":
                        // Permütasyonda anahtar kelime olduðu için dönüþtürmeye gerek yok
                        sonuc = SifrelemeAlgoritmalari.PermutasyonSifrele(girdi, anahtar);
                        break;

                    // --- ARKADAÞININ ALGORÝTMALARI ---
                    case "Kaydýrmalý Þifreleme":
                        int kaydirma = Convert.ToInt32(anahtar);
                        sonuc = SifrelemeAlgoritmalari.KaydirmaliSifrele(girdi, kaydirma);
                        break;

                    case "Doðrusal Þifreleme":
                        // Doðrusal þifreleme 2 anahtar ister: a ve b
                        int a = Convert.ToInt32(anahtar);
                        int b = Convert.ToInt32(txtAnahtar2.Text);
                        sonuc = SifrelemeAlgoritmalari.DogrusalSifrele(girdi, a, b);
                        break;

                    case "Yer Deðiþtirme Þifreleme":
                        // Anahtar 29 harfli karmaþýk bir alfabe olmalýdýr
                        sonuc = SifrelemeAlgoritmalari.YerDegistirmeSifrele(girdi, anahtar);
                        break;

                    case "Sayý Anahtarlý Þifreleme":
                        // Örn: "3,1,4,2" metnini virgüllerden bölüp int dizisine çeviriyoruz
                        int[] sayiAnahtari = anahtar.Split(',').Select(int.Parse).ToArray();
                        sonuc = SifrelemeAlgoritmalari.SayiAnahtarliSifrele(girdi, sayiAnahtari);
                        break;

                    default:
                        MessageBox.Show("Lütfen geçerli bir yöntem seçin.");
                        return;
                }

                // Sonucu ekrana yazdýr
                txtCikti.Text = sonuc;
            }
            catch (FormatException)
            {
                MessageBox.Show("Lütfen seçtiðiniz yönteme uygun bir anahtar girin!\nSayý beklenen yere harf veya yanlýþ formatta (Örn: Sayý Anahtarlý için virgül kullanýlmamasý) giriþ yaptýnýz.", "Anahtar Format Hatasý", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluþtu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEpostaGonder_Click(object sender, EventArgs e)
        {
            string sifreliMetin = txtCikti.Text;
            string aliciMail = txtAliciMail.Text;

            // Kural: E-postada anahtar / yöntem adý vb. olmayacak, sadece þifreli metin olacak.
            if (string.IsNullOrEmpty(sifreliMetin) || string.IsNullOrEmpty(aliciMail))
            {
                MessageBox.Show("Lütfen önce bir metni þifreleyin ve alýcý e-posta adresini girin.", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // BURAYI KENDÝ BÝLGÝLERÝNLE DOLDUR
                string gonderenMail = "********@gmail.com";
                string uygulamaSifresi = "Konyalým yürü";

                SmtpClient client = new SmtpClient("smtp.gmail.com", 587);
                client.EnableSsl = true;
                client.Credentials = new NetworkCredential(gonderenMail, uygulamaSifresi);

                MailMessage mesaj = new MailMessage();
                mesaj.From = new MailAddress(gonderenMail);
                mesaj.To.Add(aliciMail);
                mesaj.Subject = "Kripto Odev - Gizli Mesaj"; // Ýndirirken bu baþlýðý arayacaðýz
                mesaj.Body = sifreliMetin;

                client.Send(mesaj);
                MessageBox.Show("Þifreli metin baþarýyla hedefe gönderildi!", "Baþarýlý", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("E-posta gönderilirken bir hata oluþtu. Ýnternet baðlantýnýzý ve Uygulama Þifrenizi kontrol edin.\nDetay: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCoz_Click(object sender, EventArgs e)
        {
            try
            {
                using (var client = new ImapClient())
                {
                    // BURAYI E-POSTAYI ÝNDÝRECEK KÝÞÝNÝN BÝLGÝLERÝYLE DOLDUR
                    // (Test ederken kendi mailin ve kendi þifreni yazabilirsin)
                    string aliciMail = "kendi_gmail_adresin@gmail.com";
                    string uygulamaSifresi = "16_haneli_uygulama_sifren";

                    // Gmail IMAP sunucusuna baðlan
                    client.Connect("imap.gmail.com", 993, true);
                    client.Authenticate(aliciMail, uygulamaSifresi);

                    // Gelen kutusunu salt okunur (ReadOnly) aç
                    client.Inbox.Open(MailKit.FolderAccess.ReadOnly);

                    // Baþlýðý "Kripto Odev - Gizli Mesaj" olan mailleri ara
                    var query = SearchQuery.SubjectContains("Kripto Odev - Gizli Mesaj");
                    var uids = client.Inbox.Search(query);

                    if (uids.Count > 0)
                    {
                        // Bulunan maillerden EN SONUNCUSUNU al
                        var sonMail = client.Inbox.GetMessage(uids[uids.Count - 1]);

                        // Mailin sadece gövdesindeki (Body) metni al ve Girdi kutusuna yazdýr
                        txtGirdi.Text = sonMail.TextBody.Trim();

                        MessageBox.Show("E-posta baþarýyla indirildi. Þimdi anahtarý girip metni çözebilirsiniz.", "Baþarýlý", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Gelen kutusunda þifreli bir mesaj bulunamadý.", "Uyarý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }

                    client.Disconnect(true);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("E-posta indirilirken bir hata oluþtu. MailKit paketinin kurulu olduðundan emin olun.\nDetay: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
