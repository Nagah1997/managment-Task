using Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace _4EPlatform.Domain.Models.BaseEntities
{
    public class BaseEntity<TKey>
    {
        public TKey Id { set; get; }

        public State State { set; get; }
        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
