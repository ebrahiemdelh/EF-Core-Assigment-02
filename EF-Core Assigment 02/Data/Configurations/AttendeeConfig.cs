using EF_Core_Assigment_02.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EF_Core_Assigment_02.Data.Configurations
{

    public class AttendeeConfig : IEntityTypeConfiguration<Attendee>
    {
        public void Configure(EntityTypeBuilder<Attendee> builder)
        {
            builder.Property(a => a.FullName)
                   .IsRequired()
                   .HasMaxLength(150);

            builder.Property(a => a.Email)
                   .IsRequired();

            builder.OwnsOne(a => a.Address, address =>
            {
                address.Property(a => a.Street).IsRequired();
                address.Property(a => a.City).IsRequired();
                address.Property(a => a.Country).IsRequired();
                address.Property(a => a.PostalCode).IsRequired();
            });
        }
    }
}
