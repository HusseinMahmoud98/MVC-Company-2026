using DataAccess.Models.EmployeeModel;
using DataAccess.Models.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Data.Configurations
{
    public class EmployeeConfigurations : BaseEntityConfiguration<int, Employee>, IEntityTypeConfiguration<Employee>
    {
        public override void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.Property(E => E.Name)
                .HasColumnType("varchar(50)")
                .IsRequired();

            builder.Property(E => E.Address)
                .HasColumnType("varchar(150)");

            builder.Property(E => E.Salary)
                .HasColumnType("decimal(10,2)");

            builder.Property(E => E.Gender)
                .HasConversion(
                (EmpGender) => EmpGender.ToString(),
                (gender) => (Gender)Enum.Parse(typeof(Gender), gender));

            builder.Property(E => E.EmployeeType)
                .HasConversion((EmpType) => EmpType.ToString(),
                (empType) => (EmployeeType)(Enum.Parse(typeof(EmployeeType), empType)));

            base.Configure(builder);

        }
    }
}
