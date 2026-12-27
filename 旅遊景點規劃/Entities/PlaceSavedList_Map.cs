namespace 旅遊景點規劃.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class PlaceSavedList_Map
    {
        public Guid id { get; set; }

        [Required]
        [StringLength(150)]
        public string plceId { get; set; }

        public Guid savedListId { get; set; }

        public virtual SavedList SavedList { get; set; }
    }
}
