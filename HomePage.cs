using System;
using System.Drawing;
using System.Windows.Forms;

namespace CafConnect
{
    public partial class HomePage : Form
    {
        private bool menuAct = false;
        private FlowLayoutPanel naviPanel;

        public HomePage()
        {
            InitializeComponent(); // required by Designer
            CreateUI();            // your custom UI code
        }

        private void HomePage_Load(object sender, EventArgs e)
        {
            // optional: code to run when form loads
        }
        private void CreateUI()
        {
            // Main container
            var targetPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                RowCount = 3,
                ColumnCount = 1,
            };
            targetPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 15)); // header
            targetPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 75)); // content
            targetPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 10)); // bottom

            // Header
            var header = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                BackColor = Color.White
            };
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));

            // Logo
            var logo = new Label
            {
                Text = "LOGO HERE",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                AutoSize = true,
                Dock = DockStyle.Left,
                Padding = new Padding(10, 5, 0, 0),
            };

            // Navigation
            string[] navItems = { "ABOUT", "SERVICES", "CONTACT", "HOME" };
            naviPanel = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                Dock = DockStyle.Right,
                AutoSize = true,
                Padding = new Padding(0, 5, 0, 0),
            };

            foreach (var item in navItems)
            {
                var navItem = new Label
                {
                    Text = item,
                    Font = new Font("Segoe UI", 10),
                    Cursor = Cursors.Hand,
                    Padding = new Padding(5, 5, 5, 5),
                    ForeColor = Color.Black,
                    AutoSize = true
                };

                navItem.MouseEnter += (s, e) => { if (menuAct) navItem.ForeColor = Color.Aquamarine; };
                navItem.MouseLeave += (s, e) => { if (menuAct) navItem.ForeColor = Color.Black; };

                naviPanel.Controls.Add(navItem);
            }

            // Dashboard button
            var dashBoard = new Button
            {
                Text = "≡",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Size = new Size(50, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.Black,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            dashBoard.FlatAppearance.BorderSize = 0;
            dashBoard.Click += (s, e) => menuAct = !menuAct;

            header.Controls.Add(logo, 0, 0);
            header.Controls.Add(naviPanel, 1, 0);
            header.Controls.Add(dashBoard, 2, 0);

            // Content panel
            var contPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                BackColor = Color.WhiteSmoke,
            };
            contPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 30));
            contPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            contPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 20));

            // Welcome title
            var welcomeTitle = new Label
            {
                Text = "Welcome to\nCafconnect",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(0, 70, 130),
                BorderStyle = BorderStyle.FixedSingle,
                Padding = new Padding(5)
            };

            // Subtext
            var subText = new Label
            {
                Text = "A Web based cafeteria app designed for university students. Innovation and convenience " +
                       "brought into hectic lives of students, by making lunch ordering quick and effortless.",
                Font = new Font("Segoe UI", 9),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(70, 70, 70),
                Padding = new Padding(5)
            };

            // Learn/Order button
            var LOButton = new Button
            {
                Text = "LEARN MORE\nORDER NOW",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Size = new Size(180, 50),
                BackColor = Color.WhiteSmoke,
                FlatStyle = FlatStyle.Flat,
                Anchor = AnchorStyles.None
            };
            LOButton.FlatAppearance.BorderSize = 0;

            contPanel.Controls.Add(welcomeTitle, 0, 0);
            contPanel.Controls.Add(subText, 0, 1);
            contPanel.Controls.Add(LOButton, 0, 2);

            // Bottom panel
            var bottomPan = new Panel
            {
                Dock = DockStyle.Fill
            };
            var LSDropDown = new ComboBox
            {
                Width = 160,
                Dock = DockStyle.Right,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            LSDropDown.Items.AddRange(new string[]
            {
         "SIGN-UP AS CUSTOMER", "SIGN-UP AS VENDOR",
        "LOGIN AS CUSTOMER", "LOGIN AS ADMIN", "LOGIN AS VENDOR"
            });
            LSDropDown.SelectedIndex = 0;
            LSDropDown.SelectedIndexChanged += LSDropDown_SelectedIndexChanged;





            bottomPan.Controls.Add(LSDropDown);

            // Assemble main layout
            targetPanel.Controls.Add(header, 0, 0);
            targetPanel.Controls.Add(contPanel, 0, 1);
            targetPanel.Controls.Add(bottomPan, 0, 2);

            Controls.Add(targetPanel);
        }//create ui

        private void LSDropDown_SelectedIndexChanged(object sender, EventArgs e)
        {
            var combo = sender as ComboBox;
            string choice = combo.SelectedItem.ToString();

            switch (choice)
            {
                case "SIGN-UP AS CUSTOMER":
                    var signUpForm = new frmCustomerSignUp();
                    signUpForm.Show();
                    this.Hide(); // hide HomePage if you want
                    break;

                case "LOGIN AS CUSTOMER":
                    var loginForm = new frmCustomerLogin();
                    loginForm.Show();
                    this.Hide();
                    break;

                case "SIGN-UP AS VENDOR":
                    //var vendorSignUp = new VendorSignUp();
                   // vendorSignUp.Show();
                    this.Hide();
                    break;

                case "LOGIN AS VENDOR":
                    //var vendorLogin = new VendorLogin();
                    //vendorLogin.Show();
                    this.Hide();
                    break;

                case "LOGIN AS ADMIN":
                    //var adminLogin = new AdminLogin();
                   // adminLogin.Show();
                    this.Hide();
                    break;

                default:
                    // do nothing if "SIGN UP / LOGIN" is selected
                    break;
            }
        }


    }
}
