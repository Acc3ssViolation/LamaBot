using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace LamaBot.Database
{
    public class DbQuote
    {
        public ulong GuildId { get; set; }
        public int Id { get; set; }
        public ulong UserId { get; set; }
        public required string UserName { get; set; }
        public ulong ChannelId { get; set; }
        public required string ChannelName { get; set; }
        public required string Content { get; set; }
        public ulong MessageId { get; set; }
        public DateTime TimestampUtc { get; set; }

        public ICollection<DbQuoteRequest> Requests { get; set; } = new List<DbQuoteRequest>();

        public static void OnModelCreating(ModelBuilder modelBuilder)
        {
            var entityBuilder = modelBuilder.Entity<DbQuote>();
            entityBuilder.HasKey(_ => new { _.GuildId, _.Id });
            entityBuilder.HasIndex(_ => _.UserName);
        }
    }
}
