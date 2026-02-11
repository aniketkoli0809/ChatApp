
using Microsoft.Web.WebView2.WinForms;
using System;
using System.Windows.Forms;

namespace Main_Fianl_Chatclient
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Attach Load event
            this.Load += Form1_Load;
        }
        private async void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                // Ensure WebView2 is initialized
                await webView21.EnsureCoreWebView2Async(null);

                // Load your ASP.NET Core app
                webView21.Source = new Uri("http://aniketkoli-001-site1.qtempurl.com/login.html");

                //webView21.Source = new Uri("http://localhost:5000/login.html");

            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "WebView2 initialization failed:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
    }
}
