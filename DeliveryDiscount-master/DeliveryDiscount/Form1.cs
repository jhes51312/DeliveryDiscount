namespace DeliveryDiscount
{
    public partial class Form1 : Form
    {
        private List<Product> _products;
        public Form1()
        {
            InitializeComponent();
            _products = new List<Product>();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(totalBox.Text))
            {
                MessageBox.Show("沒有輸入折扣後總價");
                return;
            }

            if (totalBox.Text != "" && !int.TryParse(totalBox.Text, out int price3) && price3 > 0)
            {
                MessageBox.Show("折扣總價必須是正整數");
                return;
            }

            if (_products.Count == 0)
            {
                MessageBox.Show("沒有加入任何產品");
                return;
            }

            List <decimal> prices = new List<decimal>();
            List<Product> results = new List<Product>();
            var totalPrice = 0m;
            int i = 0;

            foreach (var product in _products)
            {
                var itemPrice = product.Price * product.Number;
                totalPrice += itemPrice;
                prices.Add(itemPrice);
            }

            foreach (var p in prices)
            {
                var result = (p / totalPrice) * Convert.ToDecimal(totalBox.Text);
                var prods = new Product();
                prods.Name = _products[i].Name;
                prods.Number = _products[i].Number;
                prods.ResultPrice = result / prods.Number;
                results.Add(prods);
                i++;
            }
            DisplayResultsInRichTextBox2(results);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // 檢查價格輸入框是否有值，並確保是整數
            if (string.IsNullOrWhiteSpace(priceBox.Text))
            {
                MessageBox.Show("沒有輸入價格");
                return;
            }

            if (priceBox.Text != "" && !int.TryParse(priceBox.Text, out int price1) && price1 > 0)
            {
                MessageBox.Show("價格必須是正整數");
                return;
            }

            if (numberBox.Text != "" && !int.TryParse(numberBox.Text, out int price2) && price2 > 0)
            {
                MessageBox.Show("數量必須是正整數");
                return;
            }

            Product product = new Product();

            if (nameBox.Text == "")
                product.Name = "食物" + (_products.Count + 1);
            else
                product.Name = nameBox.Text;

            if (numberBox.Text == "")
                product.Number = 1;
            else
                product.Number = Convert.ToInt32(numberBox.Text);

            product.Price = Convert.ToDecimal(priceBox.Text);

            _products.Add(product);
            DisplayProductsInRichTextBox();

            nameBox.Text = "";
            numberBox.Text = "";
            priceBox.Text = "";
        }

        private void DisplayProductsInRichTextBox()
        {
            // 清空 RichTextBox
            richTextBox1.Clear();

            // 逐個將產品資訊添加到 RichTextBox
            foreach (var product in _products)
            {
                richTextBox1.AppendText(product.ToString() + Environment.NewLine);
            }
        }


        private void DisplayResultsInRichTextBox2(List<Product> results)
        {
            richTextBox2.Clear();

            // 逐個將產品資訊添加到 RichTextBox
            foreach (var result in results)
            {
                string unitTotal = "";
                if (result.Number > 1)
                    unitTotal = "，共" + (result.ResultPrice * result.Number).ToString("0.0") + "元";

                richTextBox2.AppendText(result.Name + "，" + result.Number + 
                    "個，" + result.ResultPrice.ToString("0.0") + "元" + unitTotal + Environment.NewLine);
            }
        }
    }
}
