namespace LibraryProgram
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Reservations
    {
        public int id { get; set; }

        public int? userId { get; set; }

        public int? bookId { get; set; }

        [Column(TypeName = "date")]
        public DateTime? reservationDate { get; set; }

        [Column(TypeName = "date")]
        public DateTime? expirationDate { get; set; }

        public virtual Books Books { get; set; }

        public virtual Users Users { get; set; }
    }
}
