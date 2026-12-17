using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace netcore6Project.Models
{
    public class LanguageModel
    {
        public string Language { get; set; }
        public string Name { get; set; }
        public string Descr { get; set; }
        public int Priority { get; set; }
        public bool IsActive { get; set; }
        public string IsActiveI { get; set; }
        public List<LanguageModel> languageModel { get; set; }
    }
}