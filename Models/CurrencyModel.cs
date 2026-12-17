using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class CurrencyModel
    {
        public int CurrencyId { get; set; }
        public string Name { get; set; }
        public string Descr { get; set; }
        public decimal RateConvert { get; set; }
        public decimal RateBuyIn { get; set; }
        public decimal RateSellOut { get; set; }
        public int Priority { get; set; }
        public bool IsActive { get; set; }
        public string IsActiveI { get; set; }
        public int LogBy { get; set; } = 1;
        public string CurrencyName { get; set; }
        public string FileName { get; set; }
        public string IMGName { get; set; }
        public string ImageUrl { get; set; }
        public List <CurrencyModel> currencyModel { get; set; }
    }
}