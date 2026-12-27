using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wpf.Ui.Controls;

namespace 旅遊景點規劃.Model.Dto
{
    public class EditSavedListNameRequest
    {
        public string Name { get; set; }
        public Guid Id { get; set; }
        public SymbolRegular Icon { get; set; }
    }
}
