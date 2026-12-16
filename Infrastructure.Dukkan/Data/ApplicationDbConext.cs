using Domain.Dukkan.Models.OrderModule;
using Domain.Dukkan.Models.PaymentModule;
using Domain.Dukkan.Models.ProductModule;
using Domain.Dukkan.Models.Users;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Dukkan.Data
{
    public class ApplicationDbConext : DbContext
    {
        public ApplicationDbConext(DbContextOptions<ApplicationDbConext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbConext).Assembly);
        }

        public DbSet<Category> categories { get; set; }
        public DbSet<Product> products { get; set; }
        public DbSet<Order> orders { get; set; }
        public DbSet<OrderItems> orderItems { get; set; }

        public DbSet<Payment> payments { get; set; }

        public DbSet<Customer> customers { get; set; }

    }
}
