namespace LibraryProgram
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Reviews
    {
        public int id { get; set; }

        public int? userId { get; set; }

        public int? bookId { get; set; }

        public int? rating { get; set; }

        [StringLength(50)]
        public string comment { get; set; }

        [Column(TypeName = "date")]
        public DateTime? reviewDate { get; set; }

        public virtual Books Books { get; set; }

        public virtual Users Users { get; set; }
    }
}
