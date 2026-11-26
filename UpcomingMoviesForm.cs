using System;
using System.Data;
using System.Drawing;
using System.IO; 
using System.Windows.Forms;
using Microsoft.Data.SqlClient;


namespace client
{
    // Form to display upcoming movies
    // Panel that will hold all movie cards; vertical layout with automatic scrolling.
    public sealed class UpcomingMoviesForm : Form
    {   
        private readonly FlowLayoutPanel listPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(12)
        };

        // Top title label for the form.
        private readonly Label titleLabel = new Label
        {
            Text = "Upcoming Movies",
            Dock = DockStyle.Top,
            Height = 44,
            Font = new Font("Segoe UI", 16, FontStyle.Bold),
            Padding = new Padding(12, 8, 0, 0)
        };

        public readonly string ConnectionString; // Database connection string
        public string AttachmentBaseFolder { get; private set; } // Base folder where attachments/images are stored

        // Constructor
        public UpcomingMoviesForm(string connectionString)
        {
            this.ConnectionString = connectionString;

            AttachmentBaseFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "admin");

            Text = "Upcoming Movies";
            Width = 1080;
            Height = 920;
            StartPosition = FormStartPosition.CenterScreen;

            Controls.Add(listPanel);
            Controls.Add(titleLabel);

            // Lambda to load movies when the form is shown
            Shown += async (_, _) => await LoadMoviesAsync();
        }

        private async Task LoadMoviesAsync()
        {
            listPanel.Controls.Clear(); // Clear the panel to reload data

            DataTable dt;
            try
            {
                dt = await Task.Run(() => FetchNews()); //Avoid UI freeze by running DB fetch in a separate thread
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load movies.\n\n" + ex.Message);
                return;
            }

            if (dt.Rows.Count == 0)
            {
                listPanel.Controls.Add(new Label
                {
                    Text = "No upcoming movies found.",
                    AutoSize = true
                });
                return;
            }

            foreach (DataRow row in dt.Rows) // Build and add a card for each movie
            {
                listPanel.Controls.Add(BuildCard(row));
            }
        }


        private DataTable FetchNews()
        {
            const string sql = @"
SELECT name, cast, news_date, description, attachment
FROM tbl_news
ORDER BY news_date DESC;";

            // Create and execute SQL command and connection
            using SqlConnection con = new SqlConnection(ConnectionString);
            using SqlCommand cmd = new SqlCommand(sql, con);
            using SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();
            con.Open();
            da.Fill(dt);
            return dt;
        }

        private Control BuildCard(DataRow n) // Build a card UI for a single movie
        {
            var card = new Panel // Card panel
            {
                Width = listPanel.ClientSize.Width - 30,
                Height = 200,
                BackColor = Color.White,
                Padding = new Padding(12),
                Margin = new Padding(0, 0, 0, 12)
            };

            var container = new Panel // Container for image and details
            {
                Dock = DockStyle.Fill,
                AutoSize = false
            };

            var pic = new PictureBox // Movie image
            {
                Width = 120,
                Height = 180,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Black,
                Margin = new Padding(0, 0, 16, 0),
                Location = new Point(0, 0)
            };

            // Retrieve image from attachment if it exists
            string attachment = n["attachment"]?.ToString() ?? "";
            string imgPath = Path.Combine(AttachmentBaseFolder, Path.GetFileName(attachment));

            if (attachment.Length > 0 && File.Exists(imgPath))
            {
                // GDI+ needs the stream open for the image's whole lifetime,
                // so copy it into a standalone Bitmap before the file is closed.
                using FileStream fs = new FileStream(imgPath, FileMode.Open, FileAccess.Read);
                using Image original = Image.FromStream(fs);
                pic.Image = new Bitmap(original);
            }

            var right = new Panel
            {
                Location = new Point(pic.Right + 16, 0),
                Width = card.Width - pic.Width - 50,
                Height = 180,
                AutoScroll = false
            };

            right.Controls.Add(new TextBox // Movie description
            {
                Text = n["description"]?.ToString(),
                Multiline = true,
                ReadOnly = true,
                BorderStyle = BorderStyle.None,
                Dock = DockStyle.Fill
            });

            right.Controls.Add(new Label // Release date label
            {
                Text = "Release Date: " + (n["news_date"] is DateTime d ? d.ToShortDateString() : "TBA"),
                Dock = DockStyle.Top
            });

            right.Controls.Add(new Label // Cast label
            {
                Text = "Cast: " + n["cast"],
                Dock = DockStyle.Top
            });

            right.Controls.Add(new Label // Movie name label
            {
                Text = n["name"]?.ToString(),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Dock = DockStyle.Top
            });

            // Final composition
            container.Controls.Add(pic);
            container.Controls.Add(right);
            card.Controls.Add(container);

            return card;
        }

    }
}
