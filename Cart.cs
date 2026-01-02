using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CafConnect
{
    public partial class Cart : Form
    {
        private ItemSelection _itemSelection;
        public Cart(ItemSelection itemSelection)
        {
            InitializeComponent();
            //Test data
            //Globals.cart.Add(new Item("berger",1,2,90.0));
            //Globals.cart.Add(new Item("fried",6, 5, 10.0)); 
            _itemSelection = itemSelection;
        }

        private void Cart_Load(object sender, EventArgs e)
        {
            Label subTotalLabel = new Label();
            FlowLayoutPanel flowPanel = new FlowLayoutPanel();
            flowPanel.Location = new Point(20, 20);  //pos on the form
            flowPanel.Size = new Size(385, 300);         //width,height
            flowPanel.AutoScroll = true;       //scrollbars
            flowPanel.WrapContents = true;     //controls wrap over to the next line
            flowPanel.FlowDirection = FlowDirection.LeftToRight;
            flowPanel.BackColor = Color.White;

            this.Controls.Add(flowPanel);
            foreach (Item item in Globals.cart)
            {
                Globals.subTotal+= item.UnitPrice * item.Quantity;

                // Create a panel for this item
                Panel itemPanel = new Panel();
                itemPanel.Size = new Size(365, 50);
                itemPanel.BorderStyle = BorderStyle.FixedSingle;

                // Label for item name
                Label nameLabel = new Label();
                nameLabel.Text = item.Name;
                nameLabel.Location = new Point(10, 15);
                nameLabel.AutoSize = true;

                //label for price
                Label priceLabel = new Label();
                priceLabel.Text = "R" + item.UnitPrice.ToString("F2");
                priceLabel.Location = new Point(150, 15);
                priceLabel.AutoSize = true;


                // Label for quantity
                Label qtyLabel = new Label();
                qtyLabel.Text = item.Quantity.ToString();
                qtyLabel.Location = new Point(200, 15);
                qtyLabel.AutoSize = true;

                // Plus button
                Button plusBtn = new Button();
                plusBtn.Text = "+";
                plusBtn.Size = new Size(30, 30);
                plusBtn.Location = new Point(240, 10);
                plusBtn.Click += (s, eArgs) =>
                {
                    Globals.subTotal += item.UnitPrice; // Update subtotal
                    subTotalLabel.Text = "Subtotal: R" + Globals.subTotal.ToString("F2");
                    item.Quantity+=1;
                    qtyLabel.Text = item.Quantity.ToString();
                    
                };

                // Minus button
                Button minusBtn = new Button();
                minusBtn.Text = "-";
                minusBtn.Size = new Size(30, 30);
                minusBtn.Location = new Point(280, 10);
                minusBtn.Click += (s, eArgs) =>
                {
                    if (item.Quantity > 0)
                    {
                        Globals.subTotal -= item.UnitPrice; // Update subtotal
                        subTotalLabel.Text = "Subtotal: R" + Globals.subTotal.ToString("F2");
                        item.Quantity-=1;
                        qtyLabel.Text = item.Quantity.ToString();
                    }
                };

                Button removeBtn = new Button();
                removeBtn.Text = "X";
                removeBtn.Size = new Size(30, 30);
                removeBtn.Location = new Point(320, 10);
                removeBtn.Click += (s, eArgs) =>
                {
                    Globals.subTotal -= item.UnitPrice * item.Quantity; // Update subtotal
                    subTotalLabel.Text = "Subtotal: R" + Globals.subTotal.ToString("F2");
                    // Remove item from cart list
                    Globals.cart.Remove(item);

                    // Remove panel from flowPanel
                    flowPanel.Controls.Remove(itemPanel);
                };
                // Add controls to item panel
                itemPanel.Controls.Add(nameLabel);
                itemPanel.Controls.Add(qtyLabel);
                itemPanel.Controls.Add(plusBtn);
                itemPanel.Controls.Add(minusBtn);
                itemPanel.Controls.Add(removeBtn);
                itemPanel.Controls.Add(priceLabel);



                // Add item panel to flowPanel
                flowPanel.Controls.Add(itemPanel);

               

            }
            //total
            
            subTotalLabel.Text = "Subtotal: R" + Globals.subTotal.ToString("F2");
            subTotalLabel.Location = new Point(20, 330);
            subTotalLabel.AutoSize = true;
            this.Controls.Add(subTotalLabel);

            //navigation buttons
            Button checkoutBtn = new Button();
            checkoutBtn.Text = "Checkout";
            checkoutBtn.Location = new Point(250, 380);
            checkoutBtn.Size = new Size(100, 30);
            checkoutBtn.Click += (s, eArgs) =>
            {
                // Logic for checkout
                this.Hide();
                Checkout cfrm = new Checkout();
                cfrm.Show();
            };



            Button backBtn = new Button();
            backBtn.Text = "Go back to item selection";
            backBtn.Size = new Size(200, 30);
            backBtn.Location = new Point(20, 380);
            backBtn.Click += (s, eArgs) =>
            {
                //Logic to go back to item selection
                this.Hide(); // hide cart form
                             
                _itemSelection.Show();
            };

            this.Controls.Add(checkoutBtn);
            this.Controls.Add(backBtn);
        }
    }
}
