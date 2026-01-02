using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CafConnect
{
    public partial class Checkout : Form
    {
        public Checkout()
        {
            InitializeComponent();
        }

        private void Checkout_Load(object sender, EventArgs e)
        {
            if (dataGridView1 == null)
            {
                MessageBox.Show("dataGridView1 is null - did you add it in the designer?");
                return;
            }

            if (Globals.selectedVendorID == null)
            {
                MessageBox.Show("selectedVendorID is not set!");
                return;
            }
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;

            
            using (SqlConnection con = new SqlConnection(Class1.connectionString))
            {
                con.Open();
                string query = @"
        SELECT PickupSlotID, SlotStartTime, SlotEndTime, MaxOrders, CurrentOrders
        FROM PickupSlot
        WHERE VendorID = @VendorId
        AND CurrentOrders < MaxOrders";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@VendorId", Globals.selectedVendorID);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dataGridView1.DataSource = dt;

                    // Only show Start and End times
                    dataGridView1.Columns["PickupSlotID"].Visible = false;
                    dataGridView1.Columns["MaxOrders"].Visible = false;
                    dataGridView1.Columns["CurrentOrders"].Visible = false;

                    dataGridView1.Columns["SlotStartTime"].HeaderText = "Start Time";
                    dataGridView1.Columns["SlotEndTime"].HeaderText = "End Time";
                }
            }


        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int slotId = (int)dataGridView1.SelectedRows[0].Cells["PickupSlotID"].Value;
                Globals.selectedPickupSlotID = slotId; // store globally or pass to order
                MessageBox.Show("Pickup slot selected successfully!");
            }
            else
            {
                MessageBox.Show("Please select a pickup slot.");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0 &&
      dataGridView1.SelectedRows[0].Cells["PickupSlotID"].Value != DBNull.Value)
            {
                int slotId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["PickupSlotID"].Value);
                Globals.selectedPickupSlotID = slotId;
            }
            else
            {
                MessageBox.Show("Please select a valid pickup slot.");
                return;
            }

            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Please select a payment method.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(Class1.connectionString))
                {
                    con.Open();

                    string query = @"
            INSERT INTO [Order] 
            (CustomerID, VendorID, Subtotal, Status, IsPaid, IsCollected, OrderPaymentMethod, PickupSlotID)
            VALUES
            (@CustomerID, @VendorID, @Subtotal, @Status, @IsPaid, @IsCollected, @PaymentMethod, @PickupSlotID);
            
            SELECT SCOPE_IDENTITY(); -- gets the new OrderID
        ";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@CustomerID", Globals.LoggedInCustomerID); // using 3 for now
                        cmd.Parameters.AddWithValue("@VendorID", Globals.selectedVendorID);
                        cmd.Parameters.AddWithValue("@Subtotal", Globals.subTotal);
                        cmd.Parameters.AddWithValue("@Status", "Order placed");
                        cmd.Parameters.AddWithValue("@IsPaid", false);
                        cmd.Parameters.AddWithValue("@IsCollected", false);
                        cmd.Parameters.AddWithValue("@PaymentMethod", comboBox1.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@PickupSlotID", Globals.selectedPickupSlotID);

                        // Execute and get the newly generated OrderID
                        int newOrderId = Convert.ToInt32(cmd.ExecuteScalar());

                        foreach (Item item in Globals.cart)
                        {
                            string itemQuery = @"
                    INSERT INTO OrderItem (OrderID, MenuItemID, Quantity, UnitPrice, ItemTotal)
                    VALUES (@OrderID, @MenuItemID, @Quantity, @UnitPrice, @ItemTotal)
                ";

                            using (SqlCommand itemCmd = new SqlCommand(itemQuery, con))
                            {
                                itemCmd.Parameters.AddWithValue("@OrderID", newOrderId);
                                itemCmd.Parameters.AddWithValue("@MenuItemID", item.MenuItemID);
                                itemCmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                                itemCmd.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);
                                itemCmd.Parameters.AddWithValue("@ItemTotal", item.UnitPrice * item.Quantity);

                                itemCmd.ExecuteNonQuery();
                            }
                        }
                        // --- Update PickupSlot CurrentOrders ---
                        string updateSlotQuery = @"
                         UPDATE PickupSlot
                         SET CurrentOrders = CurrentOrders + 1
                          WHERE PickupSlotID = @SlotID
                           ";

                        using (SqlCommand updateCmd = new SqlCommand(updateSlotQuery, con))
                        {
                            updateCmd.Parameters.AddWithValue("@SlotID", Globals.selectedPickupSlotID);
                            updateCmd.ExecuteNonQuery();
                        }

                        MessageBox.Show($"Order placed successfully! Order ID: {newOrderId}");
                    }
                }

                // Optionally, clear the cart after placing order
                Globals.cart.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error placing order: " + ex.Message + "\n" + ex.StackTrace);
            }






        }//btnclick place order

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Cart cartForm = new Cart(new ItemSelection(new VendorSelection())); // pass the current ItemSelection
            
            cartForm.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Hide();
            new ItemSelection(new VendorSelection()).Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Globals.cart.Clear();
            Globals.subTotal = 0.0;

            this.Hide();
            (new HomePage()).Show();
        }
    }
}
