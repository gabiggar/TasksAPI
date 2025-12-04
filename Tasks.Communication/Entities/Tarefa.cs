using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tasks.Communication.Entities
{
    public class Tarefa
    {
        private string _name;
        private string _description;
        private DateTime _dueDate;
        private string _priority;
        private string _status;
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name
        {
            get => _name;

            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Name is required.");

                if (value.Length > 100)
                {
                    throw new ArgumentException("Name cannot be longer than 100 characters.");
                }
                _name = value;
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (value != null && value.Length > 500)
                {
                    throw new ArgumentException("Description cannot be longer than 500 characters.");
                }
                _description = value;
            }
        }

        public string Priority
        {
            get => _priority;
            set
            {
                var allowed = new[]
                {
                    "high", "medium", "low"
                };

                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Priority is required.");
                }

                if (!allowed.Contains(value))
                {
                    throw new ArgumentException("Priority must be: high, medium, or low.");
                }

                _priority = value;
            }
        }

        public DateTime dueDate

        {
            get => _dueDate;

            set
            {
                if (value <= DateTime.Today)
                {
                    throw new ArgumentException("Due date must be a future date.");
                }
                _dueDate = value;
            }
        }

        public string Status
        {
            get => _status;

            set
            {
                var allowed = new[]
                {
                    "pending", "inProgress", "completed"
                };

                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Status is required.");
                }

                if (!allowed.Contains(value))
                {
                    throw new ArgumentException("Status must be: pending, inProgress, or completed.");
                }
                _status = value;
            }
        }
    }
}
