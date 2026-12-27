namespace 旅遊景點規劃.Entities
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SavedList")]
    public partial class SavedList
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public SavedList()
        {
            PlaceSavedList_Map = new HashSet<PlaceSavedList_Map>();
        }

        public Guid id { get; set; }

        [StringLength(50)]
        public string name { get; set; }

        [StringLength(50)]
        public string icon { get; set; }

        public DateTime createTime { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<PlaceSavedList_Map> PlaceSavedList_Map { get; set; }
    }
}
