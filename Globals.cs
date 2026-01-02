using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;


namespace CafConnect
{
    public static class Globals
    {
        public static int selectedVendorID { get; set; }
        public static int selectedPickupSlotID { get; set; }
        public static int LoggedInCustomerID { get; set; }

        public static ArrayList cart = new ArrayList();
        public static double subTotal { get; set; }
    }
}
