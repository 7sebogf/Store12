using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Store1
{
    public class Product
    {
        public int Id { get; set; }                    // id_товара
        public string Name { get; set; }                // название_товара
        public string Description { get; set; }         // описание
        public int? CategoryId { get; set; }            // id_категории
        public decimal CurrentPrice { get; set; }       // текущая_цена
        public decimal? OldPrice { get; set; }          // старая_цена
        public int? Discount { get; set; }              // процент_скидки
        public string Article { get; set; }             // артикул
        public string Unit { get; set; }                 // единица_измерения
        public int? Weight { get; set; }                 // вес_грамм
        public string ImagePath { get; set; }            // путь_к_изображению
        public DateTime? AddedDate { get; set; }         // дата_добавления
        public string Status { get; set; }               // статус_товара
        public int? MinStock { get; set; }                // минимальный_остаток

        // Вычисляемое поле для отображения цены со скидкой
        public string DisplayPrice
        {
            get
            {
                if (Discount > 0)
                    return $"{CurrentPrice:C} (скидка {Discount}%)";
                return CurrentPrice.ToString("C");
            }
        }

        // Полный путь к изображению
        public string FullImagePath
        {
            get
            {
                if (string.IsNullOrEmpty(ImagePath))
                    return null;
                return System.IO.Path.Combine(Application.StartupPath, ImagePath);
            }
        }
    }

}
