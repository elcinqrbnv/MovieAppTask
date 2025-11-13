using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieAppTask.Models
{
    public abstract class Media
    {
        private string _title;
        private int _year;

        public string Title
        {
            get => _title;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Başlıq boş ola bilməz.");
                _title = value;
            }
        }
        public int Year
        {
            get => _year;
            set
            {
                if (value < 0)
                    throw new ArgumentException("İl mənfi ola bilməz.");
                _year = value;
            }
        }
        public abstract void DisplayInfo();
    }
}
