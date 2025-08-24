using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace OrmondBeachSurf
{
    public partial class FormOrmondBeachSurf : Form
    {
        // Declare WebView2 control
        private WebView2 webView2;

        // Declare button control for Stream Cam
        private Button btnStreamCam;

        // Declare button control for Clear Feed
        private Button btnClearFeed;

        // Declare panel for container of WebView2
        private Panel panelContainer;

        // Declare label for status
        private Label lblStatus;

        // Boolean to track if WebView2 is initialized
        private bool isStreamActive = false;


        public FormOrmondBeachSurf()
        {
            InitializeComponent();
            CreateUiControls();
            InitializeWebView2Async(); // lblStatus now exists
        }

        private void CreateUiControls()
        {
            // Panel to host WebView2
            panelContainer = new Panel
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Location = new Point(10, 70),
                Size = new Size(ClientSize.Width - 20, ClientSize.Height - 80),
                BackColor = Color.Black
            };
            Controls.Add(panelContainer);

            // Status label
            lblStatus = new Label
            {
                AutoSize = true,
                Location = new Point(10, 10),
                Text = "Initializing..."
            };
            Controls.Add(lblStatus);

            // Stream button
            btnStreamCam = new Button
            {
                Text = "Stream Cam",
                Location = new Point(10, 35),
                Size = new Size(120, 28)
            };
            btnStreamCam.Click += btnStreamCam_Click;
            Controls.Add(btnStreamCam);

            // Clear button
            btnClearFeed = new Button
            {
                Text = "Clear Feed",
                Location = new Point(140, 35),
                Size = new Size(120, 28),
                Enabled = false
            };
            btnClearFeed.Click += btnClearFeed_Click;
            Controls.Add(btnClearFeed);

            Resize += FormOrmondBeachSurf_Resize;
        }

        // Parameterless initialization method
        private async void InitializeWebView2Async()
        {
            try
            {
                if (webView2 == null)
                {
                    webView2 = new WebView2 { Dock = DockStyle.Fill, Visible = false };
                    panelContainer.Controls.Add(webView2);
                }

                // Set autoplay policy for media
                Environment.SetEnvironmentVariable(
                    "WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS",
                    "--autoplay-policy=no-user-gesture-required");

                // Ensure CoreWEebView2 is initialized
                await webView2.EnsureCoreWebView2Async(null);

                // Set up event handlers
                webView2.CoreWebView2.NavigationStarting += OnNavigationStarting;
                webView2.CoreWebView2.NavigationCompleted += OnNavigationCompleted;
                webView2.CoreWebView2.PermissionRequested += OnPermissionRequested;
                webView2.CoreWebView2.DocumentTitleChanged += OnDocumentTitleChanged;

                // Configure WebView2 settings
                var settings = webView2.CoreWebView2.Settings;
                settings.IsScriptEnabled = true;
                settings.IsWebMessageEnabled = false;
                settings.IsStatusBarEnabled = false;
                settings.AreDefaultScriptDialogsEnabled = true;
                settings.IsZoomControlEnabled = true;

                lblStatus.Text = "Ready. Click 'Stream Cam'.";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing WebView2: {ex.Message}", "Initialization Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "WebView2 initialization failed.";
            }

        }

        private void btnStreamCam_Click(object sender, EventArgs e)
        {
            if (webView2 == null || webView2.CoreWebView2 == null)
            {
                MessageBox.Show("WebView2 is not initiated. Please restart the application.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;

            }
            try
            {
                // Show WebView2 and navigate to the camera stream URL

                webView2.Visible = true;
                isStreamActive = true;


                // Navigate to the camera stream URL
                string cameraURL = "https://www.maverickormond.com/ormond-beach-camera/";
                webView2.CoreWebView2.Navigate(cameraURL);

                // Update lblStatus
                lblStatus.Text = "Loading camera stream...";
                btnStreamCam.Enabled = false;
                btnClearFeed.Enabled = true;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading camera stream: {ex.Message}", "Navigation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // lblStatus update
                lblStatus.Text = "Failed to load camera stream.";

            }


        }

        private void btnClearFeed_Click(object sender, EventArgs e)
        {
            if (webView2 == null || webView2.CoreWebView2 == null)
            {
                return;

            }

            try

            {
                // Stop the stream and hide WebView2
                isStreamActive = false;
                webView2.CoreWebView2.Stop();

                // Navigate to blank page to stop any media playback
                webView2.CoreWebView2.NavigateToString("<html><body></body></html>");
                // Hide WebView2
                webView2.Visible = false;

                // Update lblStatus
                lblStatus.Text = "Feed cleared. Click 'Stream Cam' to start again.";
                btnStreamCam.Enabled = true;
                btnClearFeed.Enabled = false;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error clearing feed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // lblStatus update
                lblStatus.Text = "Failed to clear feed.";
            }

        }

        private void OnNavigationStarting(object sender, CoreWebView2NavigationStartingEventArgs e)
        {
            if (isStreamActive)
            {
                lblStatus.Text = "Loading camera stream...";

                // Inject CSS to optimize video display
                webView2.CoreWebView2.ExecuteScriptAsync(@"
                    document.body.style.margin = '0';
                    document.body.style.padding = '0';
                    document.body.style.overflow = 'hidden';

                    // Try to find and optimize video elements
                    var videos = document.getElementsByTagName('video');  
                    for(var i = 0; i < videos.length; i++) {
                        videos[i].style.width = '100%';
                        videos[i].style.height = 'auto';
                    }
                ");
            }
        }

        private void OnPermissionRequested(object sender, CoreWebView2PermissionRequestedEventArgs e)
        {
            // Automatically allow permissions for camera and microphone
            if (e.PermissionKind == CoreWebView2PermissionKind.Camera || e.PermissionKind == CoreWebView2PermissionKind.Microphone)
            {
                e.State = CoreWebView2PermissionState.Allow;
            }
            else
            {
                e.State = CoreWebView2PermissionState.Deny;
            }
        }

        private void OnDocumentTitleChanged(object sender, object e)
        {
            if (isStreamActive && webView2.CoreWebView2 != null)
            {
                string title = webView2.CoreWebView2.DocumentTitle;
                if (!string.IsNullOrEmpty(title))
                {
                    this.Text = $"Live Camera Stream - {title}";
                }

            }
        }

        private void FormOrmondBeachSurf_Resize(object sender, EventArgs e)
        {
            // Adjust the size of WebView2 to fit the panel container
            if (webView2 != null && panelContainer != null)
            {
                webView2.Width = panelContainer.ClientSize.Width;
                webView2.Height = panelContainer.ClientSize.Height;
            }
        }

        private void FormOrmondBeachSurf_Load(object sender, EventArgs e)
        {
            // Initialization already done in constructor; keep handler for designer.
        }

        // Add this method to handle the NavigationCompleted event for WebView2
        private void OnNavigationCompleted(object sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            if (isStreamActive)
            {
                if (e.IsSuccess)
                {
                    lblStatus.Text = "Camera stream loaded.";
                }
                else
                {
                    lblStatus.Text = "Failed to load camera stream. Check your internet connection.";
                    MessageBox.Show("Failed to load the camera stream. Please check your internet connection.", "Navigation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnStreamCam.Enabled = true;
                    btnClearFeed.Enabled = false;
                    webView2.Visible = false;
                    isStreamActive = false;
                }
            }
        }
    }
}
