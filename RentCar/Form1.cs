namespace RentCar
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            var carsText = "RENT A CAR(S)";
            var cartText = "YOUR CART";
            var buttonAddToCart = "Add to Cart";
            var dateStart = "Pick up Date";
            var dateEnd = "Delivery Date";


            lblCars.Text = carsText;
            lblCart.Text = cartText;
            btnAddToCart.Text = buttonAddToCart;
            lblDayTimeStart.Text = dateStart;
            lblDayTimeEnd.Text = dateEnd;


            string[] cars = new string[] { "Rolls-Royce La Rose Noire Droptail", "Rolls-Royce Boat Tail", "Pagani Zonda HP Barchetta", "Bugatti La Voiture Noire", "Mercedes-Maybach Exelero" };
            foreach (var item in cars)
            {
                lbxCars.Items.Add(item);
            }

            if (lbxCart.Items.Count == 0)
            {
                btnRemoveCar.Enabled = false;
            }
        }

        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            DateTime dayS = pickerDTstart.Value.Date;
            DateTime dayE = pickerDTend.Value.Date;
            decimal toplamFiyat = 0;


            if (lbxCars.SelectedItem != null)
            {
                if (dayE < dayS)
                {
                    btnAddToCart.Enabled = false;
                    MessageBox.Show("The end date cannot be earlier than the start date.");
                    btnAddToCart.Enabled = true;
                }
                else
                {
                    lbxCart.Items.Add(lbxCars.SelectedItem);
                    btnRemoveCar.Enabled = true;

                    var totalP = (dayE - dayS).Days * 300 * lbxCart.Items.Count;
                    toplamFiyat += totalP;

                    string metin = totalP.ToString();
                    lblPrice.Text = metin;
                }

            }
            else
            {
                MessageBox.Show("Select a Car!!!");
            }
        }

        private void btnRemoveCar_Click(object sender, EventArgs e)
        {
            DateTime dayS = pickerDTstart.Value.Date;
            DateTime dayE = pickerDTend.Value.Date;
            decimal toplamFiyat = 0;


            if (lbxCart.SelectedItem != null)
            {
                lbxCart.Items.Remove(lbxCart.SelectedItem);

                var totalP = (dayE - dayS).Days * 300 * lbxCart.Items.Count;
                toplamFiyat += totalP;

                string metin = totalP.ToString();
                lblPrice.Text = metin;
            }
            else
            {
                MessageBox.Show("Select a Car!!!");
            }

            if (lbxCart.Items.Count == 0)
            {
                btnRemoveCar.Enabled = false;
            }
        }
    }
}
