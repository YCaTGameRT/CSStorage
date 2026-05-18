using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication1.Models {
    public readonly struct CategoryInfo {
        public string Name { get; }
        public string Code { get; }

        public CategoryInfo(string name, string code) {
            Name = name;
            Code = code;
        }

        public override string ToString() {
            return $"[{Code}] {Name}";
        }
    }
}
