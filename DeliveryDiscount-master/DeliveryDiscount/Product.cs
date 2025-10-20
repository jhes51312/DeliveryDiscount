using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DeliveryDiscount
{
    public class Product
    {
        public string Name { get; set; }     // 品名
        public decimal Price { get; set; }    // 價格

        public int Number {  get; set; }

        public decimal ResultPrice { get; set; }

        // 可以覆寫 ToString 方法來方便顯示
        public override string ToString()
        {
            return $"品名: {Name}, 數量: {Number}份, 價格: {Price:C}元";
        }
    }
}
