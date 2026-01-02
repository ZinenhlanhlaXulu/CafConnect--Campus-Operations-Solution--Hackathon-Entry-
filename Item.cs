using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CafConnect
{
    public class Item
    {
        private String name;
        private int menuItemID;
        private int quantity;
       // private double itemTotal; calculatable
        private double unitPrice;

        public Item(String name,int menuItemID, int quantity, double unitPrice)
        {
            this.name = name;               

            this.menuItemID = menuItemID;
            this.quantity = quantity;
           // this.itemTotal = itemTotal;
            this.unitPrice = unitPrice;
        }//constructor

        public int MenuItemID
        {
            get { return menuItemID; }
            set { menuItemID = value; }
        }
        public int Quantity
        {
            get { return quantity; }
            set { quantity = value; }
        }
        
        public double UnitPrice
        {
            get { return unitPrice; }
            set { unitPrice = value; }
        }
        public String Name
        {
            get { return name; }
            set { name = value; }
        }









    }//item class
}
