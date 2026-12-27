using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace 旅遊景點規劃.Model.Dto
{
    public class UpdateSavedListRequest
    {
        public Guid id {  get; set; }
        public string name {  get; set; }
        public string icon { get; set; }

    }
}
