namespace PlcLedControl
{
    public partial class Form1 : Form
    {
        private const string VarsayilanIp = "192.168.4.61";

        private bool ledAcik = false;

        public Form1()
        {
            InitializeComponent();
            textBoxIp.Text = VarsayilanIp;
        }

        private async void buttonLed_Click(object sender, EventArgs e)
        {
            string host = textBoxIp.Text.Trim();
            if (host.Length == 0)
            {
                MessageBox.Show("Lütfen PLC'nin IP adresini girin.");
                return;
            }

            bool yeniDurum = !ledAcik;
            string json = PlcClient.BuildLedCommand(yeniDurum);

            buttonLed.Enabled = false;
            labelDurum.Text = "Gönderiliyor...";
            try
            {
                await PlcClient.SendAsync(host, (int)numericPort.Value, json, PlcClient.DefaultTimeout);
                ledAcik = yeniDurum;
            }
            catch (Exception ex)
            {
                MessageBox.Show("PLC'ye bağlanılamadı: " + ex.Message, "Bağlantı hatası",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                buttonLed.Enabled = true;
                DurumuGoster();
            }
        }

        // Etiket gönderilmiş son durumu, buton ise bir sonraki komutu gösterir.
        private void DurumuGoster()
        {
            labelDurum.Text = "LED durumu: " + (ledAcik ? "AÇIK" : "KAPALI");
            buttonLed.Text = ledAcik ? "LED Kapat" : "LED Aç";
        }
    }
}
