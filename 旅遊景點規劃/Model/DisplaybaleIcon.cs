using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wpf.Ui.Controls;

namespace 旅遊景點規劃.Model
{
    public struct DisplayableIcon
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Code { get; set; }

        public string Symbol { get; set; }

        public SymbolRegular Icon { get; set; }

        public override string ToString() => Name;
    }
}
