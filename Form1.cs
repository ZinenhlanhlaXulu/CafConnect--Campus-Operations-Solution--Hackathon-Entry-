using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace CafConnect
{
    public partial class ItemSelection : Form
    {
        private VendorSelection _vendorSelection;
        

        public ItemSelection(VendorSelection vendorSelection)
        {
            InitializeComponent();
            _vendorSelection = vendorSelection;
            
            //private field declared in class ->stores incoming vendorSelection object(from constructor)
            //into this class level field so we can use it later anywhere in ItemSelection
        }

        private void ItemSelection_Load(object sender, EventArgs e) 
        {
            //int vendorID = Globals.selectedVendorID;
            //tells us which vendor id to load depending on vendor selected in vendorselection screen
            //int vendorID = Globals.selectedVendorID;

            //creates connection to db -> using ensures it closes automatically
            using (SqlConnection con = new SqlConnection(Class1.connectionString))
            {
                con.Open();//opens db connection

                //preparing a sql query to get selected vendor's name
                SqlCommand cmd = new SqlCommand(
                    "SELECT ShopName FROM Vendor WHERE VendorID = @id", con);

                cmd.Parameters.AddWithValue("@id", Globals.selectedVendorID);
                //replaces @id with whatever vendor id was selected in the previous screen


                welcomeLbl.Text = "Welcome to, " + cmd.ExecuteScalar()?.ToString();
                //displays welcome message
            }

            using (SqlConnection con = new SqlConnection(Class1.connectionString))
            {
                con.Open();
                string query = "SELECT MenuItemID, ItemName, Price ,Description FROM MenuItem WHERE VendorID = @VendorId";
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@VendorId", Globals.selectedVendorID);
                    
                    //looping through all rows returned by our query
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        // Create a panel for each menu item
                        Panel card = new Panel();
                        card.BackColor= Color.White;
                        card.Size = new Size(250, 200); // card size
                        card.BorderStyle = BorderStyle.FixedSingle;
                        card.Margin = new Padding(20);

                        // Add Item Name Label
                        Label nameLbl = new Label();
                        nameLbl.AutoSize = true;
                        nameLbl.Text = reader["ItemName"].ToString();
                        nameLbl.Font = new Font("Arial", 14, FontStyle.Bold);
                        nameLbl.Location = new Point(10, 10);
                        //new Point() is used to specify a position in pixels within a container
                        card.Controls.Add(nameLbl);

                        //Add description label
                        Label descriptionLbl = new Label();
                        descriptionLbl.AutoSize = true;                 
                        descriptionLbl.MaximumSize = new Size(240, 0);   // max width, height=0 means "unlimited"
                        descriptionLbl.Size = new Size(240, 0);        //height grows with text
                        if (reader["Description"] != DBNull.Value)
                        {
                            descriptionLbl.Text = reader["Description"].ToString();
                        }
                        else descriptionLbl.Text = "no description";
                        descriptionLbl.Font = new Font("Arial", 10);
                        descriptionLbl.Location = new Point(10, 40);
                        //new Point() is used to specify a position in pixels within a container
                        descriptionLbl.AutoEllipsis = false; // don't cut off with ...
                        
                        card.Controls.Add(descriptionLbl);

                        // Add Price Label
                        Label priceLbl = new Label();
                        priceLbl.AutoSize = true;
                        priceLbl.Font = new Font("Arial", 15);
                        priceLbl.Text = "R" + reader["Price"].ToString();
                        priceLbl.Location = new Point(10, 120);
                        card.Controls.Add(priceLbl);



                        // Quantity Label
                        Label qtyLbl = new Label();
                        qtyLbl.Text = "0"; // default quantity
                        qtyLbl.Font = new Font("Arial", 10, FontStyle.Bold);
                        qtyLbl.Size = new Size(30, 25);
                        qtyLbl.Location = new Point(50, 150);
                        qtyLbl.TextAlign = ContentAlignment.MiddleCenter;
                        card.Controls.Add(qtyLbl);

                        // Minus Button
                        Button minusBtn = new Button();
                        minusBtn.Text = "-";
                        minusBtn.Size = new Size(30, 25);
                        minusBtn.Location = new Point(10, 150);
                        minusBtn.Click+= (s, args) =>
                        {
                            // Decrease quantity
                            int currentQty = int.Parse(qtyLbl.Text);
                            if (currentQty > 0)
                            {
                                currentQty--;
                                qtyLbl.Text = currentQty.ToString();
                            }
                        };

                        card.Controls.Add(minusBtn);

                        // Plus Button
                        Button plusBtn = new Button();
                        plusBtn.Text = "+";
                        plusBtn.Size = new Size(30, 25);
                        plusBtn.Location = new Point(90, 150);
                        plusBtn.Click += (s, args) =>
                        {
                            // Increase quantity
                            int currentQty = int.Parse(qtyLbl.Text);
                            currentQty++;
                            qtyLbl.Text = currentQty.ToString();
                        };

                        card.Controls.Add(plusBtn);

                        // "Add to Cart" button
                        Button addBtn = new Button();
                        addBtn.Text = "Add to Cart";
                        addBtn.Size = new Size(100, 25);
                        addBtn.Location = new Point(145, 170);
                        string itemName = reader["ItemName"].ToString();
                        double price = double.Parse(reader["Price"].ToString());
                        int menuItemId = (int)reader["MenuItemId"];

                        addBtn.Tag = menuItemId; 

                        addBtn.Click += (s, args) =>
                        {
                            int itemId = (int)addBtn.Tag;
                            int quantity = int.Parse(qtyLbl.Text);
                            if (quantity > 0)
                            {
                                Item newItem = new Item(itemName, itemId, quantity, price);
                                Globals.cart.Add(newItem);
                                MessageBox.Show("Item added to cart!");
                            }
                        };

                        card.Controls.Add(addBtn);

                        
      //tag property lets you attach any extra data to a control without creating a new variable



                        // Add card to FlowLayoutPanel
                        flowLayoutPanel1.Controls.Add(card);
                    }
                }
            }


        }

        private void button1_Click(object sender, EventArgs e)
        {
            




        }//btn1

        private void label1_Click(object sender, EventArgs e)
        {
            


            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Globals.cart.Clear();
            Globals.subTotal = 0.0;

            this.Hide();
            _vendorSelection.Show();
        }

        private void ItemSelection_Shown(object sender, EventArgs e)
        {
            //ItemSelection_Load(sender, e);

        }

        private void button1_Click_1(object sender, EventArgs e)
        {

            Cart cartForm = new Cart(this); // pass the current ItemSelection
            this.Hide();
            cartForm.Show();


        }

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Globals.cart.Clear();
            Globals.subTotal = 0.0;

            this.Hide();
            (new HomePage()).Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
           ( new Checkout()).Show();
        }
    }
}
