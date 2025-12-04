using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tasks.Communication.Responses
{
    public class ResponseAllTaskJson
    {
        public List<ResponseRegisterTaskJson> Tasks { get; set; } = new List<ResponseRegisterTaskJson>();
    }
}
