using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace CafConnect
{
    public partial class VendorSelection : Form
    {
        // --- SQL Server connection string ---
        private string connectionString = "Data Source=DESKTOP-JRFIUQ3\\"
            + "SQLEXPRESS;Initial Catalog=CafConnectDB;Integrated "
            + "Security=True;Encrypt=false";

        // --- FlowLayoutPanel to hold all vendor cards ---
        private FlowLayoutPanel flowLayoutPanel1 = new FlowLayoutPanel();

        public VendorSelection()
        {
            this.BackColor = Color.LightCyan;
            InitializeComponent();

            // --- Greeting label ---
            Label lblGreeting = new Label();
            lblGreeting.Text = "Hello!";  // Later, replace with the logged-in username
            lblGreeting.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblGreeting.ForeColor = Color.LightGreen;
            lblGreeting.AutoSize = true;
            lblGreeting.Location = new Point(20, 10);
            this.Controls.Add(lblGreeting);

            // --- Caption label ---
            Label lblCaption = new Label();
            lblCaption.Text = "Choose your favorite vendor for the day";
            lblCaption.Font = new Font("Segoe UI", 16, FontStyle.Regular);
            lblCaption.ForeColor = Color.DarkSlateGray;
            lblCaption.AutoSize = true;
            lblCaption.Location = new Point(20, 55);
            this.Controls.Add(lblCaption);

            // --- Initialize FlowLayoutPanel ---
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Dock = DockStyle.Bottom;
            flowLayoutPanel1.Height = this.ClientSize.Height - 150;
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;  // Cards stack vertically
            flowLayoutPanel1.WrapContents = false;  // Prevent wrapping
            flowLayoutPanel1.AutoScroll = true;  // Add scroll bar if needed
            flowLayoutPanel1.Padding = new Padding(20, 120, 20, 20);
            flowLayoutPanel1.BackColor = Color.LightCyan;
            this.Controls.Add(flowLayoutPanel1);

            // --- Back button ---
            Button btnBack = new Button();
            btnBack.Text = "Back to Home";
            btnBack.BackColor = Color.Khaki;
            btnBack.ForeColor = Color.Black;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnBack.Size = new Size(120, 35);
            btnBack.Location = new Point(20, 90); // position under caption
            btnBack.Click += (s, e) =>
            {
                HomePage home = new HomePage();
                home.Show();
                this.Hide();
            };
            this.Controls.Add(btnBack);

            // Attach Load event
            this.Load += VendorSelection_Load;
        }

        private void VendorSelection_Load(object sender, EventArgs e)
        {
            LoadVendors();
        }

        private void LoadVendors()
        {
            flowLayoutPanel1.Controls.Clear();

            string query = "SELECT VendorID, ShopName, ShopDescription FROM Vendor";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable vendorTable = new DataTable();
                adapter.Fill(vendorTable);

                foreach (DataRow row in vendorTable.Rows)
                {
                    // --- Create card panel ---
                    Panel card = new Panel();
                    card.Width = 450;
                    card.Height = 150;
                    card.Margin = new Padding(10);
                    card.BackColor = Color.WhiteSmoke;
                    card.Padding = new Padding(0);
                    card.Cursor = Cursors.Hand;
                    card.Region = new Region(RoundRect(card.ClientRectangle, 15));

                    // --- Header panel ---
                    Panel header = new Panel();
                    header.BackColor = Color.LightGreen;
                    header.Height = 35;
                    header.Dock = DockStyle.Top;
                    header.Region = new Region(RoundRect(new Rectangle(0, 0, card.Width, header.Height), 15, true));
                    card.Controls.Add(header);

                    // --- Shop name label ---
                    Label lblName = new Label();
                    lblName.Text = row["ShopName"].ToString();
                    lblName.Font = new Font("Segoe UI Semibold", 12, FontStyle.Bold);
                    lblName.ForeColor = Color.White;
                    lblName.AutoSize = true;
                    lblName.Location = new Point(10, 7);
                    header.Controls.Add(lblName);

                    // --- Placeholder for image ---
                    Panel pbPlaceholder = new Panel();
                    pbPlaceholder.Width = 80;
                    pbPlaceholder.Height = 80;
                    pbPlaceholder.Location = new Point(10, 50);
                    pbPlaceholder.BackColor = Color.Gray;
                    pbPlaceholder.BorderStyle = BorderStyle.FixedSingle;
                    card.Controls.Add(pbPlaceholder);

                    // --- Shop description label ---
                    Label lblDesc = new Label();
                    lblDesc.Text = row["ShopDescription"].ToString();
                    lblDesc.Font = new Font("Segoe UI", 10, FontStyle.Regular);
                    lblDesc.ForeColor = Color.DarkGreen;
                    lblDesc.Location = new Point(100, 50);
                    lblDesc.MaximumSize = new Size(330, 0);
                    lblDesc.AutoSize = true;
                    card.Controls.Add(lblDesc);

                    // --- "View Menu" button ---
                    Button btnView = new Button();
                    btnView.Text = "View Menu";
                    btnView.BackColor = Color.LightGreen;
                    btnView.ForeColor = Color.White;
                    btnView.FlatStyle = FlatStyle.Flat;
                    btnView.FlatAppearance.BorderSize = 0;
                    btnView.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    btnView.Size = new Size(100, 30);
                    btnView.Location = new Point(100, 110);
                    btnView.Click += new EventHandler(BtnView_Click);
                    btnView.Tag = row["VendorID"];

                    card.Controls.Add(btnView);

                    // --- Add card to FlowLayoutPanel ---
                    flowLayoutPanel1.Controls.Add(card);
                }
            }
            
        }
        private void BtnView_Click(object sender,EventArgs e)
        {
            Globals.selectedVendorID = (int)((Button)sender).Tag;
           // MessageBox.Show(Globals.selectedVendorID.ToString());
            ItemSelection frm = new ItemSelection(this);
            frm.Show();
            this.Hide();
        }
       

        private GraphicsPath RoundRect(Rectangle rect, int radius, bool topOnly = false)
        {
            GraphicsPath path = new GraphicsPath();
            if (topOnly)
            {
                path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90);
                path.AddArc(rect.Right - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90);
                path.AddLine(rect.Right, rect.Bottom, rect.X, rect.Bottom);
                path.CloseFigure();
            }
            else
            {
                path.AddArc(rect.X, rect.Y, radius * 2, radius * 2, 180, 90);
                path.AddArc(rect.Right - radius * 2, rect.Y, radius * 2, radius * 2, 270, 90);
                path.AddArc(rect.Right - radius * 2, rect.Bottom - radius * 2, radius * 2, radius * 2, 0, 90);
                path.AddArc(rect.X, rect.Bottom - radius * 2, radius * 2, radius * 2, 90, 90);
                path.CloseFigure();
            }
            return path;
        }
    }
}
