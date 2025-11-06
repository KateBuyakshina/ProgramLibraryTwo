namespace LibraryProgram
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class EventParticipants
    {
        public int id { get; set; }

        public int? eventId { get; set; }

        public int? userId { get; set; }

        public virtual Events Events { get; set; }

        public virtual Users Users { get; set; }
    }
}
